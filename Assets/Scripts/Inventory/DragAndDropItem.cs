using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using System;
public class DragAndDropItem : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IDropHandler
{
    [SerializeField] private Canvas canvas;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    public GameObject Inventory;
    public GameObject ItemMange;
    public GameObject MainUI;
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        // if(Inventory.activeSelf)
        if (Inventory.GetComponent<SetInventory>().see)
        {
            Debug.Log("OnBeginDrag");
            canvasGroup.alpha = .6f;
            canvasGroup.blocksRaycasts = false;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (Inventory.GetComponent<SetInventory>().see)
        {
            Debug.Log("OnDrag");
            rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (Inventory.GetComponent<SetInventory>().see)
        {
            Debug.Log("OnEndDrag");
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            Debug.Log("---------------------------------");
        }

    }

    string[] itname;
    public void OnPointerDown(PointerEventData eventData)
    {

        if (!Inventory.GetComponent<SetInventory>().see)
        {
            itname = eventData.pointerCurrentRaycast.gameObject.name.Split("_");
                Debug.Log(itname[2]);
            if (itname[2] == "1")
            {
                MainUI.SetActive(false);
                ItemMange.GetComponent<UseItem>().Ueeee(Int32.Parse(itname[1]), 1, Int32.Parse(itname[0]), this.gameObject.GetComponent<TanGramValues>());

            }
            // else if (itname[2] == "2")
            // {
            //     ItemMange.GetComponent<UseItem>().CraftTanGrams(Int32.Parse(itname[1]), Int32.Parse(itname[0]));
            // }
            if (itname[3] != "1")
            {
                Destroy(eventData.pointerCurrentRaycast.gameObject);

            }

            // Debug.Log(eventData.pointerCurrentRaycast.gameObject.name);
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (Inventory.GetComponent<SetInventory>().see)
        {
            Debug.Log("Drop");
        }
    }
}
