using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;

[System.Serializable]
public class mockup
{
    public int[] i_id { get; set; }
    public string[] image { get; set; }
    public List<List<int>> DisX { get; set; }
}


public class testAPI : MonoBehaviour
{

    mockup ItD;

    public void TestLoad()
    {

    }
    private void Start()
    {
        StartCoroutine(LoadItems());
    }
    IEnumerator LoadItems()
    {


        WWWForm form = new WWWForm();
        form.AddField("test", "1");

        // Send HTTP request
        using (UnityWebRequest www = UnityWebRequest.Post("http://localhost:3000/loaaditemtest", form))
        {

            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                if (www.downloadHandler.text == "0")
                {
                    www.Dispose();

                    Debug.Log("No items found.");
                    yield break; // Exit the coroutine if there are no items
                }

                if (www.downloadHandler.text != "0")
                {

                    ItD = JsonUtility.FromJson<mockup>(www.downloadHandler.text);
                    string json = www.downloadHandler.text;
                    mockup mockup = JsonConvert.DeserializeObject<mockup>(www.downloadHandler.text);
                    Debug.Log("First i_id: " + mockup.i_id[0]);
                    Debug.Log("First image: " + mockup.image[0]);
                    Debug.Log("First DisX list: " + string.Join(", ", mockup.DisX[0]));
                }
            }
        }
    }
}
