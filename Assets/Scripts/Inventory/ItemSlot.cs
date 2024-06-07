using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour, IDropHandler, IPointerDownHandler
{
    public void OnDrop(PointerEventData eventData)
    {
       Debug.Log("DropSlot");
       if(eventData.pointerDrag != null){
            eventData.pointerDrag.GetComponent<RectTransform>().anchoredPosition = GetComponent<RectTransform>().anchoredPosition;
            // Debug.Log(eventData.pointerDrag.GetComponent<RectTransform>().name);
            // Debug.Log(eventData.pointerDrag.GetComponent<RectTransform>().name);
       }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
            Debug.Log("DDDDDDD");

    }
}
