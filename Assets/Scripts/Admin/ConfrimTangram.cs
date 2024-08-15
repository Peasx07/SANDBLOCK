using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Networking;
using System;



public class TanList
{
    public int[] tanid;
    public int[] onaction;
    public float[] onscale;
    public string[] onname;
}

public class ConfrimTangram : MonoBehaviour
{
    [Header("TanGramObj")]
    [SerializeField] private Transform[] TamGram = new Transform[7];
    [SerializeField] private Transform[] CaptureTamGram = new Transform[7];
    [SerializeField] private List<string> Data;

    [SerializeField] private TMP_Dropdown Action, TanNameList;
    [SerializeField] private TMP_Text TanGramName;
    [SerializeField] private TMP_InputField TanGramImage, Scale;
    [SerializeField] private GameObject ActionGame, ScaleGame;



    public int TanIndex;
    public int TanId;
    public int TanNameStatus;
    TangramValue TanV;
    TanList tanList;

    private void Awake() {
        StartCoroutine(LoadTanGramCheck());
    }

    public void LoadTan()
    {
        if (tanList.tanid.Length > 0)
        {

            string[] Datas = TanNameList.options[TanNameList.value].text.Split(',');

            // Ensure the array has the correct number of elements
            if (Datas.Length < 3)
            {

                return;
            }

            // Parse the required values
            TanId = Int32.Parse(Datas[0]);
            TanGramName.text = Datas[1];
            TanNameStatus = Int32.Parse(Datas[2]);
            Debug.Log(Action.options[Action.value].text);
            // Debug.Log(Datas[0]);
            // Debug.Log(Datas[1]);
            // Debug.Log(Datas[2]);
            if (TanNameStatus == 0)
            {
                ActionGame.SetActive(true);
                ScaleGame.SetActive(true);
            }
            else
            {
                ActionGame.SetActive(false);
                ScaleGame.SetActive(false);
            }

            StartCoroutine(TanGramBluePrints(TanId));
        }

    }



    public void LoadTangrams()
    {
        StartCoroutine(LoadTanGramCheck());

    }
    IEnumerator LoadTanGramCheck()
    {

        TanNameList.ClearOptions();
        // Send HTTP request
        using (UnityWebRequest www = UnityWebRequest.Get(ConnServer.host + "loadchecktangram"))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                tanList = JsonUtility.FromJson<TanList>(www.downloadHandler.text);
                Data = new List<string>();  // Initialize the list without a predefined size
                for (int i = 0; i < tanList.tanid.Length; i++)
                {
                    if (tanList.onaction[i] != 0 && tanList.onscale[i] != 0)
                    {
                        Data.Add(tanList.tanid[i] + "," + tanList.onname[i] + "," + 1);
                    }
                    else
                    {
                        Data.Add(tanList.tanid[i] + "," + tanList.onname[i] + "," + 0);
                    }
                }

                TanNameList.AddOptions(Data);
                LoadTan();
                www.Dispose();
            }
        }

    }


    IEnumerator TanGramBluePrints(int tan_id)
    {


        WWWForm form = new WWWForm();

        Debug.Log(tan_id);
        form.AddField("Tanid", tan_id);

        // Send HTTP request
        using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "getbpall", form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                // tantxt.text = www.downloadHandler.text;
                // for(int i=0; i < 6; i++){
                //     ob2[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(ob1.GetComponent<RectTransform>().anchoredPosition.x + rx, ob1.GetComponent<RectTransform>().anchoredPosition.y + ry);
                // }
                if (www.downloadHandler.text != "0")
                {


                    TanV = JsonUtility.FromJson<TangramValue>(www.downloadHandler.text);
                    for (int a = 0; a < 7; a++)
                    {
                        if (a == 6)
                        {

                            //TangramAdmin
                            TamGram[a].transform.eulerAngles = new Vector3(TamGram[a].transform.eulerAngles.x, TamGram[a].transform.eulerAngles.y, TanV.Roted[a]);
                            //CaptureTanGram
                            // CaptureTamGram[a].transform.eulerAngles = new Vector3(CaptureTamGram[a].transform.eulerAngles.x, CaptureTamGram[a].transform.eulerAngles.y, TanV.Roted[a]);



                        }
                        else
                        {
                            //TangramAdmin
                            TamGram[a].GetComponent<RectTransform>().anchoredPosition = new Vector2(TamGram[6].GetComponent<RectTransform>().anchoredPosition.x + TanV.DistanceX[a], TamGram[6].GetComponent<RectTransform>().anchoredPosition.y + TanV.DistanceY[a]);
                            TamGram[a].transform.eulerAngles = new Vector3(TamGram[a].transform.eulerAngles.x, TamGram[a].transform.eulerAngles.y, TanV.Roted[a]);

                            //CaptureTanGram
                            // CaptureTamGram[a].GetComponent<RectTransform>().anchoredPosition = new Vector2(CaptureTamGram[6].GetComponent<RectTransform>().anchoredPosition.x + TanV.DistanceX[a], CaptureTamGram[6].GetComponent<RectTransform>().anchoredPosition.y + TanV.DistanceY[a]);
                            // CaptureTamGram[a].transform.eulerAngles = new Vector3(CaptureTamGram[a].transform.eulerAngles.x, CaptureTamGram[a].transform.eulerAngles.y, TanV.Roted[a]);

                        }
                    }
                }

                // Debug.Log(www.downloadHandler.text);
                www.Dispose();
            }
        }

    }

    public void SaveTanCehck()
    {
        if (TanIndex != 0)
        {


            StartCoroutine(SaveCheck());
        }
    }
    IEnumerator SaveCheck()
    {


        WWWForm form = new WWWForm();
        int actionss = 0;
        int ac = Action.value;
        if (ac == 0)
        {
            actionss = 5;
        }
        else if (ac == 1)
        {
            actionss = 6;
        }
        else if (ac == 2)
        {
            actionss = 3;
        }
        else if (ac == 3)
        {
            actionss = 1;
        }
        else if (ac == 4)
        {
            actionss = 4;
        }

        form.AddField("ObName", TanNameStatus);
        form.AddField("tanid", TanId);
        form.AddField("point", TanIndex);
        form.AddField("image", TanGramImage.text);
        form.AddField("OnAction", actionss);
        form.AddField("OnScale", Scale.text);

        // Send HTTP request
        using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "checktangram", form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {

                Debug.Log(www.downloadHandler.text);
                www.Dispose();
                LoadTangrams();
            }
        }

    }

    
}
