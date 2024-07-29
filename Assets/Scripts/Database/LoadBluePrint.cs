using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class LoadBluePrint : MonoBehaviour
{
    [SerializeField] private GameObject[] BluePrint;
    [SerializeField] private GameObject BluePrintUI, ShowBPUI;
    [SerializeField] private ChekObject chekObject;



    public void LoadUserBp()
    {
        StartCoroutine(LoadBpss());
    }

    IEnumerator LoadBpss()
    {

        WWWForm form = new WWWForm();
        form.AddField("u_id", PlayerPrefs.GetInt("u_id"));


        // Send HTTP request
        using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "loaduserblueprint", form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
                www.Dispose();

            }
            else
            {
                if (www.downloadHandler.text != "0" && www.downloadHandler.text != "2")
                {
                    BpValue bpv = JsonUtility.FromJson<BpValue>(www.downloadHandler.text);
                    int max_slot = BluePrint.Length;
                    for (int i = 0; i < bpv.image.Length; i++)
                    {
                        if (i < max_slot)
                        {


                            Texture2D texture = Resources.Load<Texture2D>("ItemUI/" + bpv.image[i].Split(".png")[0]);
                            BluePrint[i].GetComponent<UnityEngine.UI.Image>().sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
                            BluePrint[i].GetComponent<UnityEngine.UI.Image>().color = Color.black;
                            BluePrint[i].GetComponent<UnityEngine.UI.Image>().color = Color.black;
                            BluePrint[i].GetComponent<Button>().interactable = true;
                            BluePrint[i].name = bpv.tan_id[i].ToString();
                        }
                        else
                        {
                            www.Dispose();
                            break;
                        }
                    }

                }

            }
        }

    }
    public void LoadBpFromValue()
    {

        chekObject.LoadTanGramBlueprints(Int32.Parse(this.name));
        BluePrintUI.SetActive(true);
        ShowBPUI.SetActive(false);
    }

}

public class BpValue
{
    public string[] image;
    public int[] tan_id;
}
