using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class skillManager : MonoBehaviour
{
    public static skillManager instance;
    public nullSkill nullSkillInfor;
    public SkillBar skillBarList;
    public Transform skillBarGameObject;
    public float useTime=2;
    float timer;
    public GameObject skillSoltGameObject;
    public GameObject DynamicCircleGameObject;
    public GameObject pentagonPrefab;


    private void Awake()
    {
        instance = this;
        ResolveSkillObjects();
    }
    private void Start()
    {
        ResolveSkillObjects();
        timer = useTime;
        ResetSkillBar();
    }

    private void Update()
    {
        if (timer > 0)
        {
            timer-= Time.deltaTime;
        }
        UseSkill();
    }
    void ResetSkillBar()
    {
        skillBarList.skillList.Clear();
        skillBarList.skillList.Add(nullSkillInfor);
        skillBarList.skillList.Add(nullSkillInfor);
        RefreshSkillBar();
    }

    public bool AddSkill(ref sillInfor sillInfor)
    {
        for (int i = 0; i < 2; i++)
        {
            //有空位
            if (skillBarList.skillList[i].name == nullSkillInfor.name)
            {
                for (int a = 0; a < 2; a++)
                {
                    //you相同
                    if (skillBarList.skillList[a].name == sillInfor.name)
                    {
                        return false;
                    }
                }
                skillBarList.skillList[i] = sillInfor;
                RefreshSkillBar();
                return true;
            }
        }
        RefreshSkillBar();
        return false;

    }
    public void RefreshSkillBar()
    {
        for(int i = 0; i < 2; i++)
        {
            skillBarGameObject.GetChild(i).GetComponent<Image>().sprite = skillBarList.skillList[i].SkillSoltImage;
            skillBarGameObject.GetChild(i).GetComponent<skillSolt>().time = skillBarList.skillList[i].coolTime;
            skillBarGameObject.GetChild(i).GetComponent<skillSolt>().timer = skillBarList.skillList[i].timer;
        }
    }

    public void UseSkill()
    {
        if (timer < 0)
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                UseSkill2(0);
            }
            else if (Input.GetKeyDown(KeyCode.E))
            {
                UseSkill2(1);
            }
        }
    }

    void UseSkill2(int Index)
    {
        ResolveSkillObjects();
        if (skillBarList.skillList[Index] != nullSkillInfor)
        {
            if (skillBarList.skillList[Index].isCanUse)
            {
                skillBarGameObject.GetChild(Index).GetComponent<skillSolt>().time = skillBarList.skillList[Index].coolTime;
                skillBarGameObject.GetChild(Index).GetComponent<skillSolt>().timer = skillBarList.skillList[Index].coolTime;
                skillBarList.skillList[Index].Use();
                timer = useTime;
            }

        }
    }

    public void ResolveSkillObjects()
    {
        if (DynamicCircleGameObject == null)
        {
            DynamicCircleGameObject = FindRuntimeGameObject("DynamicCircleObject");
        }

        if (pentagonPrefab == null)
        {
            pentagonPrefab = FindRuntimeGameObject("RigidPentagonObject");
        }
    }

    GameObject FindRuntimeGameObject(string objectName)
    {
        foreach (GameObject candidate in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            if (candidate.name == objectName && candidate.scene.IsValid())
            {
                return candidate;
            }
        }

        return null;
    }

    public void DrapSkill(int index,float timer)
    {
        if (index < 0 || index >= skillBarList.skillList.Count ||
            player.playerTrans == null)
        {
            RefreshSkillBar();
            return;
        }

        sillInfor sillInfor=skillBarList.skillList[index];
        GameObject dropPrefab = Resources.Load<GameObject>("dropObject/" + sillInfor.name);
        if (dropPrefab == null)
        {
            Debug.LogWarning("Missing skill drop prefab: " + sillInfor.name);
            RefreshSkillBar();
            return;
        }

        GameObject dropSkillObject = Instantiate(dropPrefab, player.playerTrans.position,Quaternion.identity);
        dropSkillObject.GetComponent<Rigidbody2D>().AddForce(player.toward * 450);
        sillInfor.timer = timer;
        skillBarList.skillList[index] = nullSkillInfor;
    }
    public void ExchangeSkill(int index,float timer)
    {
        skillBarList.skillList[index].timer=timer;
        sillInfor sillInfor1 = skillBarList.skillList[0];
        sillInfor sillInfor2=skillBarList.skillList[1];
        skillBarList.skillList[0] = sillInfor2;
        skillBarList.skillList[1] = sillInfor1;
        RefreshSkillBar();
    }
}
