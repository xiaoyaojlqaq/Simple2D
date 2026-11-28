# 《黑白》· Simple2D

一款 2D 类银河恶魔城横版动作游戏，核心是**近战打击手感**与**几何主题技能系统**。
个人独立开发，程序、关卡搭建与基础像素美术均由本人完成。

- Unity **2021.3 LTS** · URP 2D · Cinemachine · DOTween
- 5 个场景 / 78 个业务脚本 / 30 个预制体 / 约 3400 行 C#（不含插件）
- 5 种敌人 + 1 个 Boss / 6 种道具 / 5 种技能

---

## 演示

<!--
  视频放这里：在 GitHub 网页的编辑器里把这个 README 打开，
  把 mp4 直接拖进编辑框，会得到一条 https://github.com/user-attachments/assets/xxxx 的链接。
  把那条链接单独粘在下面这行（前后要空行），README 里就会渲染成播放器。
  免费账号单个视频上限 10 MB，建议 720p / 20 秒内 / 无声，转成 mp4（H.264）。

  https://github.com/user-attachments/assets/替换成你的链接
-->

> 演示视频待补充。录好之前，可以先放两张 16:9 的战斗截图在仓库根目录，用 `![](截图名.png)` 引进来。

---

## 玩法

横版推进 + 场景探索。玩家在平台间跳跃、闪避，用近战攻击与技能击败敌人，收集道具与技能，最终挑战 Boss。

**操作**

| 按键 | 行为 |
|---|---|
| `A` / `D` | 左右移动 |
| `Space` | 跳跃 |
| 鼠标左键 | 近战攻击（指向 UI 时不触发） |
| 鼠标右键 | 闪避（朝鼠标所在方向冲刺，带无敌帧） |
| `Q` / `E` | 释放技能栏 1 / 2 的技能 |
| `F` | 与门、箱子、机关交互 |
| `B` | 打开 / 关闭背包 |
| `1` – `5` | 使用快捷栏对应格的道具 |
| `Esc` | 暂停菜单（存档 / 重开 / 返回主菜单） |

---

## 技术实现

### 1. 角色控制器：把"手感"拆成可调的数值

`Assets/script/player.cs`

- 移动与跳跃全部在 `FixedUpdate` 里做速度赋值与冲量施加，`Update` 只负责采集输入与闪避判定。**输入采集与物理结算分离**，保证不同帧率下手感一致。
- 属性采用"基准值 + 运行时副本"双份结构：`speed / currSpeed`、`jumpForce / currJumpForce`、`atk / currAtk`。药水加成只改 `curr*`，效果结束还原，不会污染配置值。
- 三种互斥的锁定状态，用布尔位组合成"能不能动"的判断，避免状态机过度设计：
  - `AttackRigidity` —— 攻击后摇僵直
  - `isUseStableTriangleSkill` / `isUseSharptriangleSkill` —— 技能施法中锁定移动跳跃
  - `isDodge` —— 闪避中不响应水平输入
- 闪避通过 `canDodge` + 计时器控制冷却，冷却进度直接驱动 UI 的 `Image.fillAmount`。
- **闪避方向由鼠标位置决定**：每帧把鼠标屏幕坐标转成世界坐标，与角色横坐标比较后确定 `mouseToward` 是左还是右，右键按下时朝这个方向给 `AddForce(Impulse)`。所以闪避是"往你想去的方向闪"，不是"往后闪"。
- **攻击判定排除 UI 点击**：

  ```csharp
  isAttack = Input.GetMouseButton(0) && !EventSystem.current.IsPointerOverGameObject();
  ```

  判断之前先问一句"鼠标是不是压在 UI 上"，否则玩家在背包界面点格子会同步挥出一刀。这是纯鼠标操作的游戏最容易漏掉的一处。

### 2. 敌人 AI：接口 + 字典的状态机，基类只写一次

`Assets/script/enemy/`

```csharp
public interface IState {
    void OnEnter();
    void OnUpdate();
    void OnExit();
}
```

- `enemy` 基类持有 `Dictionary<StateTpye, IState>`，在 `Start` 中注册 `Idle` / `Attack` / `Dead` 三个状态实例，`TranslateState()` 统一执行 `OnExit → 切换 → OnEnter`。
- 状态类持有敌人引用（`new IdleState(this)`），逻辑写在各自文件里，基类不出现任何 `switch` 分支。
- `Attack()` 声明为 `virtual`，被 5 种敌人与 Boss 各自覆写——**新增一种敌人只需要写一个状态类 + 覆写攻击，不用改基类**。
- **悬崖自动跳跃**：在敌人前后各打一条射线，`前方向无碰撞 && 脚下有碰撞` 时施加起跳冲量，让巡逻单位在平台边缘不会掉下去。
- 受击处理：扣血 + `AddForce` 击退 + 相机震动 + `Invoke("ResetIsHurt", 0.5f)` 制造 0.5 秒无敌帧，避免被连续判定打穿。

### 3. 背包：四级插入优先级

`Assets/script/bag/`

容器拆成两个：`bagBar`（快捷栏）与 `bagList1`（背包），每个槽位是 `ObjectDetali { number, scriptableObject }`。

插入流程严格按优先级逐级尝试，任一级成功即返回：

1. `AddObjectToBagBar1` —— 快捷栏里找同类且未满的槽位**合并堆叠**
2. `AddObjectToBagBar2` —— 快捷栏里找空槽位**新建堆叠**
3. `AddObjectToBagList1` —— 背包里合并堆叠
4. `AddObjectToBagList2` —— 背包里新建堆叠

两个关键细节：

- 参数用 `ref ObjectDetali` 传递，每次装填后执行 `objectInfor.number -= maxNumber`，**把没装下的剩余数量回传给调用方**，所以"捡 15 个、堆叠上限 10"会正确地先装 10 再另起一格 5，不会丢数量也不会有结构体拷贝问题。
- 拖拽用 `IBeginDragHandler / IDragHandler / IEndDragHandler` 实现。开始拖拽时把源格的 `Image.raycastTarget` 置为 `false`，并 `Instantiate` 一个空白格占位，避免拖动过程中被自己的射线挡住、槽位索引错位。

物品数据用 `ScriptableObject`（`objectBaseInfor`）定义：`name / maxNumber / IconSprite / description`，并暴露 `virtual bool Use()` 供 6 种道具各自覆写使用效果（攻击、跳跃、移速、中毒、炸弹、回血）。

### 4. 技能：两槽位 + 切换冷却

`Assets/script/skill/`

- 5 种几何主题技能（像素方块 / 动态圆 / 刚性五边形 / 尖锐三角 / 稳定三角），统一继承 `sillInfor`，用 `nullSkill` 空对象占位避免大量 null 判断。
- `AddSkill(ref sillInfor)` 做两件事：**先去重**（已在栏内的技能不再添加），**再找空位**，返回 `bool` 让拾取逻辑决定道具要不要消失。
- 释放有 `useTime = 2` 秒的**全局切换冷却**——按一次技能后 2 秒内按 Q/E 无效，防止连按把两个技能同时甩出去。
- 丢弃技能时按 `Resources/dropObject/{技能名}` 动态实例化掉落物，给它一个 `toward * 450` 的冲量抛出，形成"扔出去还能捡回来"的闭环。
- 交换槽位时把两边**剩余冷却时间**一起交换，不会因为换位置重置冷却。

### 5. 打击感：三件事叠出来的

- **顿帧**：命中/受击瞬间把 `Time.timeScale` 压到 `0.1`（敌人死亡）或 `0.3`（技能命中），几十毫秒后 `Invoke` 还原，制造"卡肉"感。
- **相机震动**：统一走 `cameraShake.instance.Shake(CinemachineImpulseSource, direction, force)`，方向由攻击朝向决定，所以从左边打和从右边打的震感是不一样的。
- **粒子**：受击粒子、死亡粒子、冲刺粒子分开挂，按事件触发，不常驻播放。

### 6. 存档：泛型封装 + 静态事件解耦

`Assets/script/save/SaveSystem.cs`

```csharp
public static void SaveData(string fileName, object data)
public static T ReadData<T>(string fileName) where T : class
public static void DeleteData(string fileName)
```

- 用 `JsonUtility` 序列化，写入 `Application.persistentDataPath`。`playerData` 保存玩家坐标与当前生命值；`inventoryData` 保存背包和快捷栏的物品 ID、数量与槽位顺序。读档时通过物品目录把 ID 还原为对应的 ScriptableObject。
- 临时药水 Buff 不进入存档，避免重新读档后出现没有计时器的永久增益。
- **存档动作通过静态事件广播**：`PauseManager` 里定义 `public static event UnityAction saveButton`，`player` 在 `Start` 里 `+=` 订阅、在 `OnDisable` 里 `-=` 退订。UI 按钮只负责 `saveButton?.Invoke()`，完全不知道有哪些对象需要存。
- 返回主菜单与重开都会先 `DeleteData` 清空 `playerData`、`inventoryData` 与 `sceneData`，避免带着旧进度进入新游戏。

---

## 目录结构

```
Assets/
├─ script/
│  ├─ player.cs                 角色控制（移动/跳跃/闪避/受击）
│  ├─ Atk.cs, playerAtk.cs      攻击判定
│  ├─ bag/                      背包：InventoryManager、bagList、bagSolt、ObjectDetali
│  │  └─ ObjectDedailScript/    6 种道具的 ScriptableObject 定义
│  ├─ enemy/                    敌人：IState + enemy 基类 + 5 种敌人 + boss
│  ├─ skill/                    技能：5 种几何技能 + 技能栏与冷却
│  ├─ save/                     SaveSystem（泛型 JSON 存档）
│  ├─ other/                    场景机关、音效、相机、掉落物等
│  └─ PauseManager.cs           暂停 / 存档 / 重开 / 返回菜单
├─ Scenes/                      startScene、BeginnerScene、Scene1、scene2、Scene3
├─ Prefab/                      玩家、敌人、Boss、道具预制体
├─ animator/                    Animator Controller
├─ audioClip/                   音效与 BGM
└─ URP/                         URP 2D 渲染配置
```

---

## 如何运行

1. Unity Hub 安装 **Unity 2021.3.21f1**（可兼容使用同系列 2021.3 LTS 版本）
2. 打开仓库根目录，等待资源导入完成
3. 打开 `Assets/Scenes/startScene.unity`
4. 进入 Play 模式

场景顺序为：主菜单 `startScene` → 教程关 `BeginnerScene` → 正式关卡 `Scene1` → `scene2` → `Scene3`。

> 首次运行可能需要在 Package Manager 中还原 URP 与 Cinemachine。

---

## 已知限制

- 存档已经会安全处理空文件和读取异常，并包含基础版本号；后续大幅调整字段结构时仍需要补充迁移逻辑。
- 敌人没有寻路系统，巡逻为固定点位往返 + 射线悬崖检测，复杂地形下需要手动摆放巡逻点。
- 音频管理较朴素，音量未做 AudioMixer 分组，只有总音量调节。
- `Assets/script/other/bulletPool.cs` 是早期预留的对象池脚本，当前版本未接入，子弹仍直接 `Instantiate`。

---

## 后续计划

- [ ] 把子弹与特效接入对象池，减少战斗中的 GC 峰值
- [ ] 敌人接入 A* 寻路，替换固定点位巡逻
- [ ] 为大版本存档结构补充显式迁移逻辑
- [ ] 补一套可复用的 UI 动效组件（弹入、淡出、数值滚动）
