using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ResizeSticker : MonoBehaviour, IDragHandler
{
    public Canvas canvas;
    public RectTransform MainSticker;
    public void OnDrag(PointerEventData eventData)
    {
        float averageDelta = (eventData.delta.x + eventData.delta.y) / 2 / canvas.scaleFactor;

            // Create a uniform scale change vector
            Vector3 scaleChange = new Vector3(averageDelta, averageDelta, 0) * 0.1f; // Adjust the multiplier to control the resizing sensitivity

            // Apply the scale change uniformly
            MainSticker.localScale += scaleChange;

            // Optional: Clamp the scale to prevent it from getting too small or too large
            float minScale = 0.1f;
            float maxScale = 10f;
            MainSticker.localScale = new Vector3(
                Mathf.Clamp(MainSticker.localScale.x, minScale, maxScale),
                Mathf.Clamp(MainSticker.localScale.y, minScale, maxScale),
                MainSticker.localScale.z
            );
    }


}
