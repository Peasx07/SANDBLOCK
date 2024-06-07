using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class Triangle : MonoBehaviour, ICustomDrag, IPointerDownHandler, IPointerUpHandler
{
    private RectTransform rectTransform;
    private bool isDragging = false;
    private Vector3 lastMousePosition;
    private bool canRotate = false; // Flag to determine if rotation is allowed for this object
    private static Triangle selectedTriangle; // Reference to the currently selected triangle

    public GameObject uiPanel; // Reference to the UI panel to be hidden during drag and rotate

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            isDragging = true;
            lastMousePosition = Input.mousePosition;

            // Disable UI panel during drag
            ToggleUI(true);
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            // Check if this object can rotate
            canRotate = true;
            ToggleUI(true);

            // Set this triangle as the selected triangle
            SetSelectedTriangle(this);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            isDragging = false;

            // Enable UI panel after drop
            ToggleUI(false);
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            canRotate = false;

            // Disable UI panel after rotating
            ToggleUI(false);
        }
    }

    public void OnCurrentDrag(PointerEventData eventData)
    {
        if (isDragging)
        {
            Vector3 currentMousePosition = Input.mousePosition;
            Vector3 movement = currentMousePosition - lastMousePosition;
            rectTransform.position += movement;
            lastMousePosition = currentMousePosition;
        }
    }

    private void Update()
    {
        if (canRotate && Input.GetMouseButton(1)) // Right mouse button
        {
            float rotationSpeed = 5f; // Adjust as needed
            float angle = Input.GetAxis("Mouse X") * rotationSpeed;
            rectTransform.Rotate(Vector3.forward, -angle);
        }
    }

    private void SetSelectedTriangle(Triangle triangle)
    {
        // Disable rotation for the previously selected triangle (if any)
        if (selectedTriangle != null && selectedTriangle != triangle)
        {
            selectedTriangle.canRotate = false;
        }

        // Set the new selected triangle
        selectedTriangle = triangle;
    }

    private void ToggleUI(bool active)
    {
        if (uiPanel != null)
        {
            uiPanel.SetActive(active);
        }
    }
}
