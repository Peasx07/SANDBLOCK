using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour, IDropHandler, IPointerDownHandler
{
    [SerializeField] SetInventory setInventory;
    public void OnDrop(PointerEventData eventData)
    {
       Debug.Log("DropSlot");
       if(eventData.pointerDrag != null){
            setInventory.DropOnSlot = true;
            eventData.pointerDrag.GetComponent<RectTransform>().anchoredPosition = GetComponent<RectTransform>().anchoredPosition;
            
       }else{
        Debug.Log("Can't Drop");
       }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
            Debug.Log("DDDDDDD");

    }
}
