using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum dropType
{
    Skill,Object
}
public class dragTrigger : MonoBehaviour
{
    float timer;
    public ObjectDetali objectDetali1;
    public sillInfor skillInfor;
    public dropType dropType;
    public bool isCanPickUp;
        
    /*
        private void OnTriggerStay2D(Collider2D collision)
        {
            if (collision.CompareTag("player") && isCanPickUp)
            {
                InventoryManager.instance.keyBarGameobject.SetActive(true);
                if (Input.GetKeyDown(KeyCode.F))
                {
                    if (dropType == dropType.Object && InventoryManager.instance.AddObject(ref objectDetali1))
                    {
                        InventoryManager.instance.annotationTrans.gameObject.SetActive(false);
                        Destroy(gameObject);
                    }
                    else if (dropType == dropType.Skill && skillManager.instance.AddSkill(ref skillInfor))
                    {
                        InventoryManager.instance.annotationTrans.gameObject.SetActive(false);
                        Destroy(gameObject);
                    }
                }
            }
        }
    */
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("player"))
        {
            timer += Time.deltaTime;
            if (timer >= 1)
            {
                timer = 0;
                if (dropType == dropType.Object && InventoryManager.instance.AddObject(ref objectDetali1))
                {
                    InventoryManager.instance.annotationTrans.gameObject.SetActive(false);
                    Destroy(gameObject);
                }
                else if (dropType == dropType.Skill && skillManager.instance.AddSkill(ref skillInfor))
                {
                    InventoryManager.instance.annotationTrans.gameObject.SetActive(false);
                    Destroy(gameObject);
                }
            }
        }
    }

    
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("player"))
        {
            timer = 0;
        }
    }

    private void OnMouseExit()
    {
        InventoryManager.instance.annotationTrans.gameObject.SetActive(false);
    }

    private void OnMouseOver()
    {
        if (dropType == dropType.Object)
        {
            InventoryManager.instance.ShowAnnotation("道具", objectDetali1.scriptableObject.description + "*" + objectDetali1.number);
        }
        else if (dropType == dropType.Skill)
        {
            InventoryManager.instance.ShowAnnotation("技能", skillInfor.description);
        }
    }
}
