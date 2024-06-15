using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragDropObj : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    bool CanDrag, CanRoted, CanResize;
    public GameObject Resize;

    private RectTransform rectTransform;
    [SerializeField] private Canvas canvas;
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("DragDown");
    }

    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("OnDrag");
        if (CanDrag)
        {
            Resize.SetActive(false);

            CanResize = false;
            rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {

        Debug.Log("EndDown");
        CanRoted = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        CanRoted = true;
        CanResize = true;
        Resize.SetActive(true);
        Debug.Log("PointDown");
    }

    private void Update()
    {
        if (CanRoted && Input.GetMouseButton(1)) // Right mouse button
        {
            CanDrag = false;
            CanResize = false;
            float rotationSpeed = 5f; // Adjust as needed
            float angle = Input.GetAxis("Mouse X") * rotationSpeed;
            rectTransform.Rotate(Vector3.forward, -angle);
        }
        else if (!CanDrag)
        {
            CanDrag = true;
        }

        // if (CanResize && Input.GetMouseButton(0))
        // {
        //     float resizeSpeed = 1f; // Adjust as needed
        //     float sizeX = Input.GetAxis("Mouse X") * resizeSpeed;
        //     float sizeY = Input.GetAxis("Mouse Y") * resizeSpeed;
        //     Debug.Log(sizeX + "_X : " + sizeY + "_Y");


        // }

    }
}
