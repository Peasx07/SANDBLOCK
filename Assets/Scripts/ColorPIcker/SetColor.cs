using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SetColor : MonoBehaviour, IPointerDownHandler
{

    [SerializeField] private GameObject ColorPickers;
    public bool CanSetColor;
    string hexColor;
    public void OnPointerDown(PointerEventData eventData)
    {
        if (CanSetColor)
        {
            hexColor = ColorPickers.GetComponent<ColorPicker>().color;
            if (hexColor != null)
            {

                Debug.Log(ColorUtility.ToHtmlStringRGB(this.gameObject.GetComponent<RawImage>().color));
                this.gameObject.GetComponent<RawImage>().color = HexToColor(hexColor);
                print(HexToColor(hexColor));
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

