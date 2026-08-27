using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class bagSolt : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    bool isDrag;
    RectTransform rectTransform;
    int currIndex;
    int changeIndex;
    GameObject currBagGameObject;
    GameObject changeBagGameObject;
    Image image;
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        image=GetComponent<Image>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (GetComponentInChildren<Text>().text!=null)
        {
            currIndex = transform.GetSiblingIndex();
            currBagGameObject = transform.parent.gameObject;
            isDrag = true;
            image.raycastTarget = false;
            Instantiate(InventoryManager.instance.bagSolt, currBagGameObject.transform).transform.SetSiblingIndex(currIndex);
            transform.SetParent(transform.parent.parent);
        }


    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isDrag)
        {
            rectTransform.position= eventData.position;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDrag = false;
        if (eventData.pointerCurrentRaycast.gameObject)
        {
            if (eventData.pointerCurrentRaycast.gameObject.CompareTag("bagSoltImage"))
            {
                changeBagGameObject = eventData.pointerCurrentRaycast.gameObject.transform.parent.gameObject;
                changeIndex = eventData.pointerCurrentRaycast.gameObject.transform.GetSiblingIndex();
                InventoryManager.instance.ExchangeObject(currIndex, changeIndex, currBagGameObject, changeBagGameObject);
            }
            else if (eventData.pointerCurrentRaycast.gameObject.CompareTag("bagImage"))
            {
                InventoryManager.instance.RefreshBag();
            }
        }
        else
        {
            InventoryManager.instance.DropObject(currIndex, currBagGameObject);
        }
        image.raycastTarget = true;
        InventoryManager.instance.RefreshBag();
        Destroy(gameObject);
    }

}
