using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ColorPicker : MonoBehaviour
{

   public string color;
   public RawImage ColorInfo;
   public TMP_InputField HEXin;
   public bool HexVal = true;
   public void PickColor(string HexCode)
   {
      color = HexCode;
   }
   private void FixedUpdate()
   {

      if (color != null && HexVal)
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
      Color col;
      
      if (HEXin.text.Split("#").Length > 1)
      {

         col = ColorInfo.color = HexToColor(HEXin.text.Split("#")[1]);
      }
      else
      {
         col = ColorInfo.color = HexToColor(HEXin.text);

      }
      HexVal = col == Color.white;
      
   }
}
