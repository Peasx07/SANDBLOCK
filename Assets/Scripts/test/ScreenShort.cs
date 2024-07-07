using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ScreenShort : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            CaptureTangram();
        }
    }
    public void CaptureTangram()
    {
        Debug.Log("Assets/Paper/v2/Screen-" + DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss"));
        ScreenCapture.CaptureScreenshot("Assets/Paper/v2/Screen-" + DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + ".png");
    }
}
