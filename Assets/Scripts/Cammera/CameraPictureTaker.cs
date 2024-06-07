using UnityEngine;

public class CameraPictureTaker : MonoBehaviour
{
    public Camera mainCamera; // Reference to your main camera
    public int width = 1920; // Width of the picture
    public int height = 1080; // Height of the picture
    public string savePath = "Screenshots/"; // Path to save the picture (relative to the project folder)

    public void TakePicture()
    {
        // Create a RenderTexture with the desired width and height
        RenderTexture renderTexture = new RenderTexture(width, height, 24);
        
        // Set the target texture of the camera to the created RenderTexture
        mainCamera.targetTexture = renderTexture;

        // Render the camera to the RenderTexture
        mainCamera.Render();

        // Create a new Texture2D and read the RenderTexture data into it
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGB24, false);
        RenderTexture.active = renderTexture;
        texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        texture.Apply();

        // Save the Texture2D as a PNG file
        byte[] bytes = texture.EncodeToPNG();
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

        // Clean up
        RenderTexture.active = null;
        mainCamera.targetTexture = null;
        Destroy(renderTexture);
    }
}
