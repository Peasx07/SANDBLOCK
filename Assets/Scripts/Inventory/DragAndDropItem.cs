using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using System;
using System.IO.Compression;
public class DragAndDropItem : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private CraftTangramPreview craftTangramPreview;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    public SetInventory Inventory;
    public UseItem ItemMange;
    public GameObject MainUI;
    public Vector2 StartPos;
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private void Start()
    {
        StartPos = GetComponent<RectTransform>().anchoredPosition;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // if(Inventory.activeSelf)
        if (Inventory.see)
        {
            Debug.Log("OnBeginDrag");
            canvasGroup.alpha = .6f;
            canvasGroup.blocksRaycasts = false;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (Inventory.see)
        {
            Debug.Log("OnDrag");
            rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (Inventory.see)
        {
            Debug.Log("OnEndDrag");
            if (!Inventory.DropOnSlot)
            {
                eventData.pointerDrag.GetComponent<RectTransform>().anchoredPosition = StartPos;
            }
            else
            {
                StartPos = GetComponent<RectTransform>().anchoredPosition;
                Inventory.DropOnSlot = false;
            }
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            Debug.Log("---------------------------------");
        }

    }

    string[] itname;
    public void OnPointerDown(PointerEventData eventData)
    {

        if (!Inventory.see)
        {
            itname = eventData.pointerCurrentRaycast.gameObject.name.Split("_");
            Debug.Log(itname[2]);
            if (itname[2] == "1")
            {
                MainUI.SetActive(false);
                ItemMange.Ueeee(Int32.Parse(itname[1]), 1, Int32.Parse(itname[0]), this.gameObject.GetComponent<TanGramValues>());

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
        else
        {

        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (Inventory.see)
        {
            Debug.Log("Drop");
        }
    }
    bool PointerDown;
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (Inventory.see)
        {
            craftTangramPreview.CraftPreview(this.GetComponent<ItemValue>());
        }

    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (Inventory.see)
        {
            craftTangramPreview.TanGramMaster.SetActive(false);


        }


        // craftTangramPreview.CraftPreview(this.GetComponent<ItemData>());

    }
}
