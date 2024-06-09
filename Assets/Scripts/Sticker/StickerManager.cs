using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.IO;
using UnityEngine.UI;

public class StickerValueS
{
    public int[] s_id;
    public string[] s_name;
    public string[] s_image;
    public int[] us_id;
    public int[] count;
}

public class StickerManager : MonoBehaviour
{

    StickerValueS SiVal;
    public GameObject[] StickerBtn = new GameObject[24];
    [SerializeField] private int StickerSlot;

    private void Awake()
    {

    }
    public void LoadStickerValue()
    {
        StartCoroutine(LoadSticker());
    }

    
    IEnumerator LoadSticker()
    {
        WWWForm form = new WWWForm();
        form.AddField("u_id", PlayerPrefs.GetInt("u_id"));



        using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "allsticker", form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                if (www.downloadHandler.text != "0")
                {
                    SiVal = JsonUtility.FromJson<StickerValueS>(www.downloadHandler.text);
                    for (int i = 0; i < SiVal.s_id.Length; i++)
                    {
                        if(i < StickerSlot){

                           
                        StickerBtn[i].GetComponent<StickerValue>().s_id = SiVal.s_id[i];
                        StickerBtn[i].GetComponent<StickerValue>().s_name = SiVal.s_name[i];
                        StickerBtn[i].GetComponent<StickerValue>().s_image = SiVal.s_image[i];
                        StickerBtn[i].GetComponent<StickerValue>().us_id = SiVal.us_id[i];
                        StickerBtn[i].GetComponent<StickerValue>().count = SiVal.count[i];
                        Texture2D texture = Resources.Load<Texture2D>("StickerUI/" + SiVal.s_image[i].Split(".png")[0]);
                        StickerBtn[i].GetComponent<Image>().sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
                        StickerBtn[i].GetComponent<Image>().color = Color.white;
                       }

                    }
                     www.Dispose(); 
                }
            }
        }
    }



    private Texture2D LoadTextureFromFile(string path)
    {
        Texture2D texture = null;
        byte[] fileData;

        if (File.Exists(path))
        {
            fileData = File.ReadAllBytes(path);
            texture = new Texture2D(2, 2);
            texture.LoadImage(fileData); // LoadImage auto-resizes the texture dimensions.
        }
        else
        {
            Debug.LogError("File not found at path: " + path);
        }

        return texture;
    }




}
