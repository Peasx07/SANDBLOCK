using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using System;
using CheckServer;
using UnityEngine.SceneManagement;
using System.Net.NetworkInformation;


public class CraftSystem : MonoBehaviour
{

    [SerializeField] private Build Build;
    // [SerializeField] private CheckDestroyTangram CheckDestroyTangram;
    CheckServerManager checkServerManager = new CheckServerManager();

    private GameObject ob1;
    public GameObject[] ob2 = new GameObject[7];
    public GameObject[] StickerValue;
    public float dviX = 15;
    public float dviY = 15;
    public float dviXS = 18;
    public float dviYS = 15;


    public GameObject[] TanMaster;
    [SerializeField] private UseItem ItemManager;
    [SerializeField] private player playanim;
    public GameObject Sticker, BoatSeat;
    private Transform TanMasTran;
    public TMP_Dropdown tt;
    // [SerializeField] private GameObject HammerBtn

    //Find Distance
    private float[] DisX = new float[7];
    private float[] DisY = new float[7];
    public float[] SX, SY;
    public List<string> Sim, Sn;
    public List<float> Scale;
    public List<int> SRoted;

    //Public Class
    public TangramValue Tanv = new TangramValue();
    TanGramValues ItemValue;
    [SerializeField] private AchivementColtroler achivementColtroler;

    // public void CC()//Fake Value For Test
    // {
    //     int tan_id = Int32.Parse(tt.options[tt.value].text);
    //     StartCoroutine(TanGramBluePrints(tan_id, 3, 0, -2.5f, 0, 0, 0, new TanGramValues()));

    // }

    public void CraftHammer(int i_id, TanGramValues tanGramValues)
    {
        StartCoroutine(TanGramBluePrints(4, 1, 0, 0, 0, 0, i_id, tanGramValues));


    }
    public void LoadTanGramBlueprints(int tan_id, int BuildAction, float PosX, float PosY, float PosZ, int Roted, int i_id, TanGramValues tanGramValues)
    {

        StartCoroutine(TanGramBluePrints(tan_id, BuildAction, PosX, PosY, PosZ, Roted, i_id, tanGramValues));

    }


    IEnumerator TanGramBluePrints(int tan_id, int BuildAction, float PosX, float PosY, float PosZ, int Roted, int i_id, TanGramValues tanGramValues)
    {


        if (BuildAction != 2)//Manual Build
        {

            TanMaster[0].GetComponent<TanGramValues>().Color = tanGramValues.Color;
            TanMaster[0].GetComponent<TanGramValues>().SId = tanGramValues.SId;
            TanMaster[0].GetComponent<TanGramValues>().SDisX = tanGramValues.SDisX;
            TanMaster[0].GetComponent<TanGramValues>().SDisY = tanGramValues.SDisY;
            TanMaster[0].GetComponent<TanGramValues>().Sim = tanGramValues.Sim;
            TanMaster[0].GetComponent<TanGramValues>().Sn = tanGramValues.Sn;
            TanMaster[0].GetComponent<TanGramValues>().SRo = tanGramValues.SRo;
            TanMaster[0].GetComponent<TanGramValues>().SSc = tanGramValues.SSc;
            TanMaster[0].GetComponent<TanGramValues>().TanAction = tanGramValues.TanAction;
            TanMaster[0].GetComponent<TanGramValues>().BirdRotedStage = tanGramValues.BirdRotedStage;
            TanMaster[0].GetComponent<TanGramValues>().RabbitRotedStage = tanGramValues.RabbitRotedStage;
            TanMaster[0].GetComponent<TanGramValues>().BoatRotedStage = tanGramValues.BoatRotedStage;
            TanMaster[0].GetComponent<TanGramValues>().BoatStandPoint = tanGramValues.BoatStandPoint;
        }


        WWWForm form = new WWWForm();


        form.AddField("Tanid", tan_id);

        // Send HTTP request
        using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "getbp", form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                StartCoroutine(checkServerManager.ServerCheck(ServerCallBack));

                Debug.LogError(www.error);
                www.Dispose();

            }
            else
            {
                if (www.downloadHandler.text != "0")
                {

                    Tanv = JsonUtility.FromJson<TangramValue>(www.downloadHandler.text);

                    if (Tanv.action == 1)
                    {
                        playanim.isCraft = true;
                        // playanim.GetComponent<Animator>().StopPlayback();
                        // playanim.GetComponent<Animator>().Play("craft");

                        yield return new WaitForSeconds(0.5f);
                        CraftTan(BuildAction, PosX, PosY, PosZ, Roted, i_id, tanGramValues);


                    }
                    else
                    {
                        CraftTan(BuildAction, PosX, PosY, PosZ, Roted, i_id, tanGramValues);


                    }
                    www.Dispose();
                }


            }
        }

    }
    private void ServerCallBack(bool success)
    {

        if (!success)
        {
            SceneManager.LoadScene("start");
        }

    }
    string[] Colors = new string[7];

    //    public RectTransform[] rectTransforms;
    //    public RectTransform[] rectTransfo ;

    public void CraftTan(int BuildAction, float PosX, float PosY, float PosZ, int Roted, int i_id, TanGramValues tanGramValues)
    {

        Sim = tanGramValues.Sim;
        Sn = tanGramValues.Sn;
        Scale = tanGramValues.SSc;
        SRoted = tanGramValues.SRo;


        //Color Values
        Colors = tanGramValues.Color;

        TanMasTran = TanMaster[0].GetComponent<Transform>();
        TanMaster[0].transform.localScale = new Vector3(Tanv.scale, Tanv.scale, Tanv.scale);


        Color Color = new Color();

        for (int i = 0; i <= 6; i++)
        {



            // Debug.Log(colors[i] + "_" + i_id);
            ob2[i] = TanMaster[0].gameObject.transform.GetChild(i).gameObject;
            ob1 = TanMaster[0].gameObject.transform.GetChild(6).gameObject;
            ob2[i].name = i_id.ToString() + "_" + Tanv.ob_name;
            ob1.name = i_id.ToString() + "_" + Tanv.ob_name;
            if (Tanv.action == 1)
            {
                ob2[i].tag = "use";

            }
            else
            {
                ob2[i].tag = "build";

            }
            if (Colors[i] != "")
            {
                if (ColorUtility.TryParseHtmlString(Colors[i], out Color))
                {
                    // Set the color of the Renderer's material
                    // ob2[i].GetComponent<Renderer>().material.color = Color;

                }
            }

        }
        // color = new Color();

        for (int i = 0; i <= 6; i++)
        {

            // rectTransforms[i].anchoredPosition = new Vector2(Tanv.DistanceX[i], Tanv.DistanceY[i]);
            // Vector2 anchoredPosition = rectTransforms[i].anchoredPosition;
            // Vector3 worldPosition;
            // RectTransformUtility.ScreenPointToWorldPointInRectangle(rectTransforms[i], anchoredPosition, Camera.main, out worldPosition);
            // Debug.Log("World Position: " + worldPosition);
            if (i == 6)
            {
                ob2[i].transform.rotation = Quaternion.Euler(Tanv.Roted[i], 270, 90);
                break;
            }

            ob2[i].transform.localPosition = new Vector3(ob2[6].transform.localPosition.x + (Tanv.DistanceX[i] / dviX), ob2[6].transform.localPosition.y + (Tanv.DistanceY[i] / dviY), 0);
            ob2[i].transform.rotation = Quaternion.Euler(Tanv.Roted[i], 270, 90);
            // Debug.Log(AllS_id[])
        }

        for (int i = 0; i <= 6; i++)
        {
            if (i != Tanv.point - 1)
            {
                DisX[i] = ob2[i].transform.localPosition.x - ob2[Tanv.point - 1].transform.localPosition.x;
                DisY[i] = ob2[i].transform.localPosition.y - ob2[Tanv.point - 1].transform.localPosition.y;
            }

        }

        ob2[Tanv.point - 1].transform.localPosition = new Vector3(SX[1], SY[1], 0);
        for (int i = 0; i <= 6; i++)
        {
            if (i != Tanv.point - 1)
            {
                ob2[i].transform.localPosition = new Vector3(ob2[Tanv.point - 1].transform.localPosition.x + DisX[i], ob2[Tanv.point - 1].transform.localPosition.y + DisY[i], 0);
            }
        }
        // TanMaster[0].transform.localScale = new Vector3(Tanv.scale, Tanv.scale, Tanv.scale);
        ItemValue = TanMaster[0].GetComponent<TanGramValues>();


        StickerValue = new GameObject[ItemValue.SId.Count];
        TanMaster[0].GetComponent<DestroyBuild>().Sticker = new GameObject[0];

        for (int i = 0; i < ItemValue.SId.Count; i++)
        {//Create Sticker
            if (ItemValue.SId[i] != 0)
            {



                if (Sim[i].Split(".png").Length > 1)
                {
                    // Debug.Log("Sticker " + i);

                    Material loadmat = Resources.Load<Material>("StickerMaterial/" + Sim[i].Split(".png")[0]);

                    StickerValue[i] = Instantiate(Sticker, TanMasTran);
                    StickerValue[i].transform.localPosition = new Vector3((ItemValue.SDisX[i] / dviXS) + ob1.transform.localPosition.x, (ItemValue.SDisY[i] / dviYS) + ob1.transform.localPosition.y - .5f, -0.26f);
                    if (loadmat != null)
                    {
                        StickerValue[i].name = Sn[i];
                        StickerValue[i].GetComponent<Renderer>().material = loadmat;
                        StickerValue[i].transform.eulerAngles = new Vector3(StickerValue[i].transform.eulerAngles.x, StickerValue[i].transform.eulerAngles.y, SRoted[i]);
                        StickerValue[i].transform.localScale = new Vector3(Scale[i] * 2, Scale[i] * 2, StickerValue[i].transform.localScale.z);
                    }
                    else
                    {
                        Debug.Log("Failed to load material!");
                    }
                    Sim[i] = "0";
                }
            }
        }
        TanMaster[0].GetComponent<DestroyBuild>().Sticker = StickerValue;

        //For Boat System
        TanMaster[0].GetComponent<SetTanGramColor>().BoatRef = null;

        if (TanMaster[0].GetComponent<TanGramValues>().TanAction == 3)
        {
            TanMaster[0].GetComponent<SetTanGramColor>().BoatRef = Instantiate(BoatSeat);
        }



        if (BuildAction == 1)//ManualBuild Or Hammer
        {
            CheckCraftAchivement(Tanv.ob_name);
            ItemManager.Ueeee(0, Tanv.action == 1 ? 3 : 2, i_id, tanGramValues);

        }
        else if (BuildAction == 2)//Build Auto
        {


            // ItemManager.GetComponent<UseItem>().bull(PosX, PosY, PosZ, Roted, i_id);
            // Debug.Log(PosX + "_" + PosY + "_" +PosZ + "_" + Roted + "_" + i_id + "_");

            Build.SelectObject(2, PosX, PosY, PosZ, Roted, i_id);

        }
        else if (BuildAction == 3)//Other Build
        {


            // ItemManager.GetComponent<UseItem>().bull(PosX, PosY, PosZ, Roted, i_id);
            // Debug.Log(PosX + "_" + PosY + "_" +PosZ + "_" + Roted + "_" + i_id + "_");

            Build.SelectObject(4, PosX, PosY, PosZ, Roted, i_id);

        }


    }

    public void CheckCraftAchivement(string ob_name)
    {

        if (ob_name == "cat" || ob_name == "แมว")
        {

            int slt = PlayerPrefs.HasKey("UsecatTime") ? PlayerPrefs.GetInt("UsecatTime") : 0;
            PlayerPrefs.SetInt("UsecatTime", slt += 1);

            achivementColtroler.SetUserAchivement(5);


        }
        else if (ob_name == "dog" || ob_name == "หมา")
        {
            int slt = PlayerPrefs.HasKey("UsedogTime") ? PlayerPrefs.GetInt("UsedogTime") : 0;
            PlayerPrefs.SetInt("UsedogTime", slt += 1);

            achivementColtroler.SetUserAchivement(3);

        }
        else if (ob_name == "bird" || ob_name == "นก")
        {
            int slt = PlayerPrefs.HasKey("UsebirdTime") ? PlayerPrefs.GetInt("UsebirdTime") : 0;
            PlayerPrefs.SetInt("UsebirdTime", slt += 1);
            
            achivementColtroler.SetUserAchivement(4);

        }
        else if (ob_name == "rabbit" || ob_name == "กระต่าย")
        {
            int slt = PlayerPrefs.HasKey("UserabbitTime") ? PlayerPrefs.GetInt("UserabbitTime") : 0;
            PlayerPrefs.SetInt("UserabbitTime", slt += 1);


        }
    }


}
