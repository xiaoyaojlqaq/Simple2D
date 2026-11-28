using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instance;
    public bagList bagList1;
    public bagList bagBar;
    public bombInfor bombInfor;
    public objectBaseInfor[] itemCatalog;
    public int bagSize;
    public int bagBarSize;
    public objectBaseInfor nullObjectInfor;
    public Transform bagBarGameObject;
    public Transform BagGameObject;
    public GameObject bagSolt;
    bagList currBagList;
    bagList changeBagList;
    public player player;
    float UseObjectTimer;
    bool canUseObject;
    bool isOpenBag;
    public GameObject PlayerStateCanvas;
    // Start is called before the first frame update
    public Text ObjectTypeAnnotation;
    public Text ObjectDetailAnnotation;
    public Transform annotationTrans;
    public GameObject keyBarGameobject;
    //射线检测物品显示按键
    Ray ray;
    public bool isStatic;


    private void Awake()
    {
        if (isStatic)
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            DontDestroyOnLoad(gameObject);
        }

        instance = this;
    }

    private void OnDestroy()
    {
        PauseManager.saveButton -= SaveInventoryData;
    }
    
    void Start()
    {
        if (player == null)
        {
            player = FindObjectOfType<player>();
        }

        UseObjectTimer = 1.5f;
        ResetBagList();
        LoadInventoryData();
        PauseManager.saveButton += SaveInventoryData;
    }
    private void Update()
    {
        UseObject();
        OpenBag();
    }

    public void ResetBagList()
    {
        bagList1.bag_List.Clear();
        bagBar.bag_List.Clear();

        DetachAndDestroyChildren(BagGameObject);
        DetachAndDestroyChildren(bagBarGameObject);

        for (int i = 1; i <= bagSize; i++)
        {
            Instantiate(bagSolt, BagGameObject);
            bagList1.bag_List.Add(new ObjectDetali(0,  nullObjectInfor));
        }
        for (int i = 1; i <= bagBarSize; i++)
        {
            Instantiate(bagSolt, bagBarGameObject);
            bagBar.bag_List.Add(new ObjectDetali(0, nullObjectInfor));
        }
    }

    void DetachAndDestroyChildren(Transform parent)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Transform child = parent.GetChild(i);
            child.SetParent(null, false);
            Destroy(child.gameObject);
        }
    }


    public bool AddObject(ref ObjectDetali objectInfor)
    {
        if (!AddObjectToBagBar(ref objectInfor))
        {
            if (!AddObjectToBagList(ref objectInfor))
            {
                RefreshBag();
                return false;
            }
        }
        RefreshBag();
        return true;
    }
    //*****************************
    #region
    //优先加到相同物品
    bool AddObjectToBagBar(ref ObjectDetali objectInfor)
    {
        if (!AddObjectToBagBar1(ref objectInfor))
        {
            if(!AddObjectToBagBar2(ref objectInfor))
            {
                return false;
            }
        }
        return true;
    }


     bool AddObjectToBagBar1(ref ObjectDetali objectInfor)
    {
        for (int i = 0; i <= bagBarSize - 1; i++)
        {
            //有相同物品
            if (bagBar.bag_List[i].scriptableObject.name == objectInfor.scriptableObject.name)
            {
                //物品不到上线
                if (bagBar.bag_List[i].number < objectInfor.scriptableObject.maxNumber)
                {
                    if (bagBar.bag_List[i].number + objectInfor.number <= objectInfor.scriptableObject.maxNumber)
                    {
                        bagBar.bag_List[i].number += objectInfor.number;
                        objectInfor.number = 0;
                        return true;
                    }

                    //加后物品到达上限
                    else
                    {
                        objectInfor.number -= objectInfor.scriptableObject.maxNumber;
                        bagBar.bag_List[i].number = objectInfor.scriptableObject.maxNumber;
                        //return AddObjectToBagBar(ref objectInfor);
                        continue;
                        //加后物品不到上限
                    }
                }
            }
        }
        return false;
    }
    //全都没有相同物品 在替换空位
     bool AddObjectToBagBar2(ref ObjectDetali objectInfor)
    {
        for(int i = 0; i <= bagBarSize - 1; i++)
        {
            //有空位
            if (bagBar.bag_List[i].scriptableObject.name == nullObjectInfor.name)
            {
                //判断物品是否超出限制
                //没超限制
                if (objectInfor.number <= objectInfor.scriptableObject.maxNumber)
                {
                    bagBar.bag_List[i] = new ObjectDetali(objectInfor.number,objectInfor.scriptableObject);
                    objectInfor.number = 0;
                    return true;
                }
                //超限制
                else
                {
                    bagBar.bag_List[i] = new ObjectDetali(objectInfor.scriptableObject.maxNumber, objectInfor.scriptableObject);
                    objectInfor.number-= objectInfor.scriptableObject.maxNumber;
                    continue;
                }
            }
        }
        return false;
    }

    //****************************************************************
     bool AddObjectToBagList(ref ObjectDetali objectInfor)
    {
        if (!AddObjectToBagList1(ref objectInfor))
        {
            if (!AddObjectToBagList2(ref objectInfor))
            {
                return false;
            }
        }
        return true;
    }

    bool AddObjectToBagList1(ref ObjectDetali objectInfor)
    {
        for (int i = 0; i <= bagSize - 1; i++)
        {
            //有相同物品
            if (bagList1.bag_List[i].scriptableObject.name == objectInfor.scriptableObject.name)
            {
                if (bagList1.bag_List[i].number < objectInfor.scriptableObject.maxNumber)
                {
                    //加后物品不到上限
                    if (bagList1.bag_List[i].number + objectInfor.number <= objectInfor.scriptableObject.maxNumber)
                    {
                        bagList1.bag_List[i].number += objectInfor.number;
                        objectInfor.number = 0;
                        return true;
                    }

                    //加后物品到达上限
                    else
                    {
                        objectInfor.number -= objectInfor.scriptableObject.maxNumber;
                        bagList1.bag_List[i].number = objectInfor.scriptableObject.maxNumber;
                        continue;
                    }
                }
            }
        }
        return false;
    }

    //全都没有相同物品 在替换空位
    bool AddObjectToBagList2(ref ObjectDetali objectInfor)
    {
        for (int i = 0; i <= bagSize - 1; i++)
        {
            //有空位
            if (bagList1.bag_List[i].scriptableObject.name == nullObjectInfor.name)
            {
                //判断物品是否超出限制
                //没超限制
                if (objectInfor.number <= objectInfor.scriptableObject.maxNumber)
                {
                    bagList1.bag_List[i] = new ObjectDetali(objectInfor.number, objectInfor.scriptableObject);
                    objectInfor.number = 0;
                    return true;
                }
                //超限制
                else
                {
                    bagList1.bag_List[i] = new ObjectDetali(objectInfor.scriptableObject.maxNumber, objectInfor.scriptableObject);
                    objectInfor.number -= objectInfor.scriptableObject.maxNumber;
                    continue;
                }
            }
        }
        return false;
    }
    #endregion

     public void RefreshBag()
    {
        int bagBarCount = Mathf.Min(bagBarSize, bagBar.bag_List.Count, bagBarGameObject.childCount);
        for (int i = 0; i < bagBarCount; i++)
        {
            bagBarGameObject.GetChild(i).GetComponent<Image>().sprite = bagBar.bag_List[i].scriptableObject.IconSprite;
            if (bagBar.bag_List[i].number != 0)
            {
                bagBarGameObject.GetChild(i).GetComponentInChildren<Text>().text = bagBar.bag_List[i].number.ToString();
            }
            else
            {
                bagBarGameObject.GetChild(i).GetComponentInChildren<Text>().text = null;
            }
        }

        int bagCount = Mathf.Min(bagSize, bagList1.bag_List.Count, BagGameObject.childCount);
        for (int i = 0; i < bagCount; i++)
        {
            BagGameObject.GetChild(i).GetComponent<Image>().sprite = bagList1.bag_List[i].scriptableObject.IconSprite;
            if (bagList1.bag_List[i].number != 0)
            {
                BagGameObject.GetChild(i).GetComponentInChildren<Text>().text = bagList1.bag_List[i].number.ToString();
            }
            else
            {
                BagGameObject.GetChild(i).GetComponentInChildren<Text>().text = null;
            }
        }
    }

    public void ExchangeObject(int currIndex,int ChangeIndex,GameObject currBag,GameObject changeBag)
    {
        if (currBag == bagBarGameObject.gameObject)
        {
            currBagList = bagBar;
        }
        else if (currBag == BagGameObject.gameObject)
        {
            currBagList = bagList1;
        }

        if (changeBag == bagBarGameObject.gameObject)
        {
            changeBagList = bagBar;
        }
        else if(changeBag == BagGameObject.gameObject)
        {
            changeBagList = bagList1;
        }
        
        if (currBagList == null || changeBagList == null ||
            currIndex < 0 || currIndex >= currBagList.bag_List.Count ||
            ChangeIndex < 0 || ChangeIndex >= changeBagList.bag_List.Count)
        {
            return;
        }

        ObjectDetali currObjectDetali = currBagList.bag_List[currIndex];
        ObjectDetali changeObjectDetali = changeBagList.bag_List[ChangeIndex];
        currBagList.bag_List[currIndex] = changeObjectDetali;
        changeBagList.bag_List[ChangeIndex] = currObjectDetali;
        RefreshBag();
        
    }

    public void DropObject(int currIndex,GameObject currBag)
    {
        if (currBag == bagBarGameObject.gameObject)
        {
            currBagList = bagBar;
        }
        else if (currBag == BagGameObject.gameObject)
        {
            currBagList = bagList1;
        }
        if (currBagList == null || currIndex < 0 || currIndex >= currBagList.bag_List.Count ||
            currBagList.bag_List[currIndex].number <= 0 || player == null || player.playerTrans == null)
        {
            return;
        }

        string objectName = currBagList.bag_List[currIndex].scriptableObject.name;
        GameObject dropPrefab = Resources.Load<GameObject>("dropObject/" + objectName);
        if (dropPrefab == null)
        {
            Debug.LogWarning("Missing drop object prefab: " + objectName);
            return;
        }

        GameObject dropGameObject = Instantiate(dropPrefab, player.playerTrans.position, Quaternion.identity);
        dropGameObject.GetComponent<Rigidbody2D>().AddForce(player.toward * 450);
        dragTrigger trigger = dropGameObject.GetComponent<dragTrigger>();
        if (trigger != null)
        {
            trigger.objectDetali1.number = currBagList.bag_List[currIndex].number;
        }
        currBagList.bag_List[currIndex] = new ObjectDetali(0, nullObjectInfor);
        RefreshBag();
    }

    public void UseObject()
    {
        if (canUseObject)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                UseObject2(0);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                UseObject2(1);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                UseObject2(2);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                UseObject2(3);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha5))
            {
                UseObject2(4);
            }
        }
        else
        {
            UseObjectTimer -= Time.deltaTime;
            if (UseObjectTimer <= 0)
            {
                canUseObject = true;
            }
        }
    }

    void UseObject2(int Index)
    {
        if (Index < 0 || Index >= bagBar.bag_List.Count)
        {
            return;
        }

        ObjectDetali item = bagBar.bag_List[Index];
        if (item.number > 0 && item.scriptableObject != null &&
            item.scriptableObject.name != nullObjectInfor.name && item.scriptableObject.Use())
        {
            bagBar.bag_List[Index].number -= 1;
            if (bagBar.bag_List[Index].number <= 0)
            {
                bagBar.bag_List[Index] = new ObjectDetali(0, nullObjectInfor);
            }
            canUseObject = false;
            UseObjectTimer = 1.5f;
            RefreshBag();
        }
    }


    void OpenBag()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            isOpenBag = !isOpenBag;
            if (isOpenBag)
            {
                BagGameObject.transform.DOLocalMoveX(-718, 1);
            }
            else
            {
                BagGameObject.transform.DOLocalMoveX(-1833, 1);
            }

        }
    }

    public void ShowAnnotation(string objectType, string objectDetail)
    {
        if (annotationTrans == null || Camera.main == null)
        {
            return;
        }

        annotationTrans.gameObject.SetActive(true);
        annotationTrans.position = (Vector2)(Camera.main.ScreenToWorldPoint(Input.mousePosition));
        ObjectTypeAnnotation.text = objectType;
        ObjectDetailAnnotation.text = objectDetail;
    }

    public void SaveInventoryData()
    {
        InventorySaveData saveData = new InventorySaveData();
        saveData.bagItems = CreateSlotSaveData(bagList1, bagSize);
        saveData.quickItems = CreateSlotSaveData(bagBar, bagBarSize);
        SaveSystem.SaveData("inventoryData", saveData);
    }

    List<ItemStackSaveData> CreateSlotSaveData(bagList container, int slotCount)
    {
        List<ItemStackSaveData> slots = new List<ItemStackSaveData>();
        int count = container != null ? Mathf.Min(slotCount, container.bag_List.Count) : 0;

        for (int i = 0; i < count; i++)
        {
            ObjectDetali item = container.bag_List[i];
            bool isEmpty = item == null || item.number <= 0 ||
                           item.scriptableObject == null ||
                           item.scriptableObject == nullObjectInfor;

            slots.Add(new ItemStackSaveData
            {
                itemId = isEmpty ? string.Empty : item.scriptableObject.name,
                number = isEmpty ? 0 : item.number
            });
        }

        return slots;
    }

    void LoadInventoryData()
    {
        InventorySaveData saveData = SaveSystem.ReadData<InventorySaveData>("inventoryData");
        if (saveData == null)
        {
            return;
        }

        RestoreSlotData(bagList1, bagSize, saveData.bagItems);
        RestoreSlotData(bagBar, bagBarSize, saveData.quickItems);
        RefreshBag();
    }

    void RestoreSlotData(bagList container, int slotCount, List<ItemStackSaveData> savedSlots)
    {
        if (container == null || savedSlots == null)
        {
            return;
        }

        int count = Mathf.Min(slotCount, container.bag_List.Count, savedSlots.Count);
        for (int i = 0; i < count; i++)
        {
            ItemStackSaveData savedSlot = savedSlots[i];
            objectBaseInfor item = savedSlot != null
                ? FindItemById(savedSlot.itemId)
                : nullObjectInfor;

            if (savedSlot != null && !string.IsNullOrEmpty(savedSlot.itemId) && item == null)
            {
                Debug.LogWarning("Saved inventory item was not found: " + savedSlot.itemId);
                item = nullObjectInfor;
            }

            if (item == null || item == nullObjectInfor || savedSlot == null ||
                savedSlot.number <= 0)
            {
                container.bag_List[i] = new ObjectDetali(0, nullObjectInfor);
                continue;
            }

            int number = Mathf.Clamp(savedSlot.number, 1, Mathf.Max(1, item.maxNumber));
            container.bag_List[i] = new ObjectDetali(number, item);
        }
    }

    objectBaseInfor FindItemById(string itemId)
    {
        if (string.IsNullOrEmpty(itemId))
        {
            return nullObjectInfor;
        }

        if (itemCatalog != null)
        {
            foreach (objectBaseInfor item in itemCatalog)
            {
                if (item != null && item.name == itemId)
                {
                    return item;
                }
            }
        }

        foreach (objectBaseInfor item in Resources.FindObjectsOfTypeAll<objectBaseInfor>())
        {
            if (item != null && item.name == itemId)
            {
                return item;
            }
        }

        return null;
    }

}
