using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class skillSolt : MonoBehaviour,IBeginDragHandler, IEndDragHandler, IDragHandler
{
    RectTransform rectTransform;
    public Image skillCoolTimeImage;
    public float time;
    public float timer;
    public  int index;
    bool isDrag;
    Image image;
    // Start is called before the first frame update
    void Start()
    {
        image = GetComponent<Image>();
        skillCoolTimeImage.fillAmount = 0;
        index = transform.GetSiblingIndex();
        rectTransform = GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        show();
    }



    void show()
    {
        if (GetComponent<Image>().sprite.name != "nullImage" && !skillManager.instance.skillBarList.skillList[index].isCanUse)
        {
            if (timer > 0)
            {
                timer -= Time.deltaTime;
                skillCoolTimeImage.fillAmount = timer / time;
            }
            else
            {
                skillCoolTimeImage.fillAmount = 0;
                skillManager.instance.skillBarList.skillList[index].isCanUse = true;
            }
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (GetComponent<Image>().sprite.name != "nullImage")
        {
            isDrag = true;
            image.raycastTarget = false;
            Instantiate(skillManager.instance.skillSoltGameObject, transform.parent).transform.SetSiblingIndex(index);
            transform.SetParent(transform.parent.parent);
        }
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (isDrag)
        {
            rectTransform.position = eventData.position;
        }
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        if (eventData.pointerCurrentRaycast.gameObject && isDrag)
        {
            
            if (eventData.pointerCurrentRaycast.gameObject.transform.CompareTag("skillImage"))
            {
                if (eventData.pointerCurrentRaycast.gameObject.transform.GetSiblingIndex() != index)
                {
                    skillManager.instance.ExchangeSkill(index, timer);
                    Destroy(gameObject);
                    return;
                }
                else
                {
                    skillManager.instance.RefreshSkillBar();
                    Destroy(gameObject);
                    return;
                }
            }
        }
        skillManager.instance.DrapSkill(index,timer);
        Destroy(gameObject);

    }


}
