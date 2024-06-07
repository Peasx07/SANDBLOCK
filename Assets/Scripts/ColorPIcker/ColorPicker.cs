using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ColorPicker : MonoBehaviour
{

   public string color;
   [SerializeField] private RawImage ColorInfo;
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


}
