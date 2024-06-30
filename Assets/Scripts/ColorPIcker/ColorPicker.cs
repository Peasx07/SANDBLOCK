using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ColorPicker : MonoBehaviour
{

   public string color;
   [SerializeField] private RawImage ColorInfo;
   [SerializeField] private TMP_InputField HEXin;
   public void PickColor(string HexCode)
   {
      color = HexCode;
   }
   private void FixedUpdate()
   {
      
      if (color != null)
      {
         ColorInfo.color = HexToColor(color);
      }
   }
   Color HexToColor(string hex)
   {
      // Convert hexadecimal string to Color
      Color color = Color.black;
      ColorUtility.TryParseHtmlString("#" + hex, out color); // Prefix "#" is required
      return color;
   }

   public void HexColor()
   {
      Debug.Log(HEXin.text.Split("#").Length);
      if (HEXin.text.Split("#").Length > 1)
      {
         ColorInfo.color = HexToColor(HEXin.text.Split("#")[1]);
      }
      else
      {
         ColorInfo.color = HexToColor(HEXin.text);

      }
   }
}
