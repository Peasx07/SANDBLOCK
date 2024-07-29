using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SetColor : MonoBehaviour, IPointerDownHandler
{

    [SerializeField] private ColorPicker ColorPickers;
    public bool CanSetColor;
    string hexColor;
    public void OnPointerDown(PointerEventData eventData)
    {
        if (CanSetColor)
        {
            hexColor = ColorPickers.color;
            if (hexColor != null)
            {
                this.gameObject.GetComponent<RawImage>().color = ColorPickers.ColorInfo.color;
            }
        }
    }

    Color HexToColor(string hex)
    {
        // Convert hexadecimal string to Color
        Color color = Color.black;
        ColorUtility.TryParseHtmlString("#" + hex, out color); // Prefix "#" is required
        return color;
    }
}

