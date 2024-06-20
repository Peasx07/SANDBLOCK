using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CaptureTanGram : MonoBehaviour
{
    public Camera uiCamera;
    public string savePath = "Assets/TanGramRawMat/";
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            RenderTexture renderTexture = new RenderTexture(Screen.width, Screen.height, 24);
            uiCamera.targetTexture = renderTexture;
            Texture2D screenShot = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);

            uiCamera.Render();
            RenderTexture.active = renderTexture;
            screenShot.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
            screenShot.Apply();
            uiCamera.targetTexture = null;
            RenderTexture.active = null;
            Destroy(renderTexture);

            byte[] bytes = screenShot.EncodeToPNG();
            string filename = savePath + "screenshot_" + System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".png";

            try
            {
                System.IO.File.WriteAllBytes(filename, bytes);
                Debug.Log("Screenshot saved to: " + filename);
            }
            catch (System.Exception e)
            {
                Debug.LogError("Failed to save screenshot: " + e.Message);
            }

        }
    }
}
