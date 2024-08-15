using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System;
using TMPro;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ChekObject : MonoBehaviour
{

    public Transform ob1, SqureBp;
    public List<Transform> ob2, ObBp;
    public List<RawImage> ObRaw;
    public List<GameObject> ObObj;
    public RectTransform obb1;

    public List<RectTransform> obb2;
    public GameObject Inventory, Crafts, GuildTangram, MainUi, Guild;

    public TMP_Text tantxt;
    public TMP_Text warnnnn;

    public int[] StartX, StartY, StartR, BX, BY;
    public int i_id;

    //Class
    TangramValue TanV;

    //Text
    public TMP_InputField ObjName;
    public TMP_Dropdown blueprintval;


    void Awake()
    {


    }



    public void ResetTanGram()
    {
        for (int i = 0; i <= 6; i++)
        {
            ob2[i].position = new Vector2(StartX[i], StartY[i]);
            ob2[i].Rotate(0, 0, StartR[i]);


        }
    }


    public void CheckTanDb()
    {


        StartCoroutine(TanDb());
    }

    IEnumerator TanDb()
    {
        // Create WWWForm and add JSON data
        Vector2 obj1localpos;

        WWWForm form = new WWWForm();
        for (int i = 0; i <= 6; i++)
        {
            obj1localpos = ob2[i].InverseTransformPoint(ob1.position);


            if (i == 6)
            {
                form.AddField("Roted", (int)ob1.eulerAngles.z);

            }
            else
            {
                form.AddField("PositionDis", (int)Vector2.Distance(Vector2.zero, obj1localpos));
                form.AddField("Roted", (int)ob2[i].eulerAngles.z);
            }


        }

        // Send HTTP request
        using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "check", form))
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
            }
        }

    }























    public void CraftTanGram()
    {
        for (int a = 0; a < 4; a++)
        {
            Debug.Log(a);
            for (int n = 0; n < 4; n++)
            {
                Debug.Log("---" + n);
                if (n == 2)
                {
                    break;
                }
            }
        }

    }

    public void TanChkVal()
    {
        float distance = 0;
        tantxt.text = "";
        Vector2 object1LocalPosition;
        float disaa;
        for (int i = 0; i <= 6; i++)
        {

            //    if(i == 6){
            //     float angle = 0;
            //     angle = ob1.eulerAngles.z;
            //     Debug.Log(angle);
            //     Debug.Log((angle % 360) / 4);
            //     float anglea = (angle % 360) * (90 / 360);
            //     // Debug.Log(anglea);

            //     tantxt.text += "Dis OB " + i + anglea.ToString("###") + "\n";
            //     break;
            //    }
            object1LocalPosition = ob2[i].InverseTransformPoint(ob1.position);
            disaa = Vector2.Distance(Vector2.zero, object1LocalPosition);
            distance = Vector2.Distance(ob1.position, ob2[i].position);

            //    Debug.Log(ob2[i].position);
            Debug.LogWarning(object1LocalPosition);
            //    Debug.LogWarning(object1LocalPosition.y);
            // Debug.Log("Dis OB " + i + ": " + distance);
            // ob2[0].position = new Vector3(686.88f, 464.16f, 0.00f);
            // Debug.Log("Dis OB " + i + ": " + ob2[i].eulerAngles.z);
            tantxt.text += "Dis OB " + i + ": D " + distance.ToString("###") + " DWS " + disaa + " _R_ " + ob2[i].eulerAngles.z.ToString("###") + "\n";
        }
    }









    public Vector3 pointToTransform = new Vector3(-12.83f, -32.64f, 0);
    public float rx;
    public float ry;
    public void Seet()
    {
        tantxt.text = "";
        for (int i = 0; i < 6; i++)
        {
            tantxt.text += "Dis OB " + i + ": DX " + (obb2[i].anchoredPosition.x - obb1.anchoredPosition.x).ToString("####") + " DY " + (obb2[i].anchoredPosition.y - obb1.anchoredPosition.y).ToString("####") + " _R_ " + ob2[i].eulerAngles.z.ToString("###") + "\n";

        }
        StartCoroutine(TanDbIns());


    }



    IEnumerator TanDbIns()
    {


        WWWForm form = new WWWForm();
        form.AddField("ObjName", ObjName.text);

        for (int i = 0; i <= 6; i++)
        {



            if (i == 6)
            {
                form.AddField("Roted", (int)ob1.eulerAngles.z);

            }
            else
            {
                form.AddField("PositionDisX", ((float)(obb2[i].anchoredPosition.x - obb1.anchoredPosition.x)).ToString());
                form.AddField("PositionDisY", ((float)(obb2[i].anchoredPosition.y - obb1.anchoredPosition.y)).ToString());
                form.AddField("Roted", (int)ob2[i].eulerAngles.z);


            }


        }

        // Send HTTP request
        using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "inn", form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                warnnnn.text = "Error";

                Debug.LogError(www.error);
            }
            else
            {
                tantxt.text = "OK";

                Debug.Log(www.downloadHandler.text);
                www.Dispose();
            }
        }

    }

    public int Tan_id;
    public GameObject CraftCompo, ColorCompo, SrickerCompo;
    public StickerManager stickerManager;
    public CreateObj createObj;
    public Vector2[] anchoredPos;
    public Vector2[] pivot;
    public Vector2[] size;
    public RectTransform[] rectTransform;
    public void Tancheckssss()
    {//Main TanGramCheck

        StartCoroutine(TancheckDb2());
    }
    Vector2 anchoredPosition;
    IEnumerator TancheckDb2()
    {


        WWWForm form = new WWWForm();


        for (int i = 0; i <= 6; i++)
        {


            if (i == 6)
            {
                form.AddField("Roted", (int)ob2[i].eulerAngles.z);
                rectTransform[i] = obb1;


            }
            else
            {
                form.AddField("PositionDisX", ((float)(obb2[i].anchoredPosition.x - obb1.anchoredPosition.x)).ToString());
                form.AddField("PositionDisY", ((float)(obb2[i].anchoredPosition.y - obb1.anchoredPosition.y)).ToString());
                form.AddField("Roted", (int)ob2[i].eulerAngles.z);
                rectTransform[i] = obb2[i];


            }
            anchoredPosition = obb2[i].anchoredPosition;
            Vector3 worldPosition;
            RectTransformUtility.ScreenPointToWorldPointInRectangle(obb2[i], anchoredPosition, Camera.main, out worldPosition);
            Vector3 localPosition = obb2[i].InverseTransformPoint(worldPosition);

            Debug.Log("World Position: " + worldPosition);

            // Debug.Log((int)ob2[i].eulerAngles.z);


        }
        form.AddField("i_id", i_id);


        // Send HTTP request
        using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "check", form))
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
                   

                        if (www.downloadHandler.text != "4")
                        {
                            Tan_id = Int32.Parse(www.downloadHandler.text);
                            for (int i = 0; i <= 6; i++)
                            {
                                ObObj[i].GetComponent<Triangle>().enabled = false;
                                ObObj[i].GetComponent<SetColor>().CanSetColor = true;
                            }
                            CraftCompo.SetActive(false);
                            ColorCompo.SetActive(true);
                        }
                        else if (www.downloadHandler.text == "4")
                        {
                            i_id = 0;
                            Crafts.SetActive(false);
                            Guild.SetActive(false);
                            Inventory.SetActive(true);
                            MainUi.SetActive(true);
                            Inventory.GetComponent<CheckItemSlot>().LoadVallssss();
                        }
                   
                }
                Debug.Log(www.downloadHandler.text);
                if (www.downloadHandler.text == "0")
                {
                    tantxt.text = "Can't Found This Item";
                    yield return new WaitForSeconds(2);
                    tantxt.text = "";

                }
                www.Dispose();

            }
        }

    }

    [SerializeField] private string[] ObCols = { "D99BFF", "FF8E00", "FF7575", "8894FF", "2AD997", "FFC600", "FF0000" };
    [SerializeField] private string[] ObSetCol = new string[7];
    public void SetColor()
    {
        for (int i = 0; i <= 6; i++)
        {
            Debug.Log(ConvertToHex(ObRaw[i].color));
            ObSetCol[i] = ConvertToHex(ObRaw[i].color);
            ColorCompo.SetActive(false);
            SrickerCompo.SetActive(true);
            ObObj[i].GetComponent<SetColor>().CanSetColor = false;

            // Debug.Log(ColorUtility.To)
        }
        stickerManager.LoadStickerValue();

    }
    public void ResetColor()
    {
        for (int i = 0; i <= 6; i++)
        {
            Debug.Log(ObRaw[i].color = HexToColor(ObCols[i]));
            // Debug.Log(ColorUtility.To)
        }
    }
    public string ConvertToHex(Color color)
    {
        Color32 color32 = color;
        string hex = color32.r.ToString("X2") + color32.g.ToString("X2") + color32.b.ToString("X2");
        return hex;
    }

    Color HexToColor(string hex)
    {
        // Convert hexadecimal string to Color
        Color color = Color.black;
        ColorUtility.TryParseHtmlString("#" + hex, out color); // Prefix "#" is required
        return color;
    }




    public void BuidlTannn()
    {
        int slt = PlayerPrefs.HasKey("CraftTangramTime") ? PlayerPrefs.GetInt("CraftTangramTime") : 0;
        PlayerPrefs.SetInt("CraftTangramTime", slt += 1);

        // createObj.SaveSticker();
        StartCoroutine(BuildTanGrams());
        StartCoroutine(AddUserblueprint());
    }
    //SaveTanGramValue
    IEnumerator BuildTanGrams()
    {


        WWWForm form = new WWWForm();


        for (int i = 0; i <= 6; i++)
        {
            form.AddField("color", ObSetCol[i]);

        }
        for (int i = 0; i < createObj.Clone.Count; i++)
        {
            if (createObj.Clone[i] != null)
            {


                if (createObj.s_id[i] != 0)
                {
                    form.AddField("s_id", createObj.s_id[i]);
                    form.AddField("us_id", createObj.us_id[i]);
                    form.AddField("s_type", createObj.s_type[i]);
                    form.AddField("s_DisX", createObj.DisX[i].ToString());
                    form.AddField("s_DisY", createObj.DisY[i].ToString());
                    form.AddField("s_Scale", createObj.Scale[i].ToString());
                    form.AddField("s_Roted", createObj.Roted[i].ToString());
                }

            }
        }

        form.AddField("i_id", i_id);
        form.AddField("tan_id", Tan_id);//// Send Data To Save Blue Print
        form.AddField("status", 1);
        form.AddField("PosX", 0);
        form.AddField("PosY", 0);
        form.AddField("PosZ", 0);
        form.AddField("Roted", 0);


        // Send HTTP request
        using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "crafttangram", form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                if (www.downloadHandler.text == "1")
                {
                    Debug.Log(www.downloadHandler.text);
                    i_id = 0;
                    Crafts.SetActive(false);
                    Guild.SetActive(false);
                    Inventory.SetActive(true);
                    MainUi.SetActive(true);
                    Inventory.GetComponent<CheckItemSlot>().LoadVallssss();
                }
                www.Dispose();

            }
        }

    }
    IEnumerator AddUserblueprint()
    {


        WWWForm form = new WWWForm();


        form.AddField("u_id", PlayerPrefs.GetInt("u_id"));//// Send Data To Save Blue Print
        form.AddField("tan_id", Tan_id);//// Send Data To Save Blue Print


        // Send HTTP request
        using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "adduserblueprint", form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                if (www.downloadHandler.text == "1")
                {

                }
                www.Dispose();

            }
        }

    }





    //BluePrint
    public void LoadTanGramBlueprints(int tan_id)
    {
        // GuildTangram.SetActive(true);
        StartCoroutine(TanGramBluePrints(tan_id));

    }
    public void LoadTanBPForTest(int tan_id)
    {
        // GuildTangram.SetActive(true);
        StartCoroutine(LoadBluePrintForTest(tan_id));

    }
    public void LoadBlueprints()
    {
        StartCoroutine(TanGramBluePrints(4));
        GuildTangram.SetActive(true);

    }





    IEnumerator TanGramBluePrints(int tan_id)
    {


        WWWForm form = new WWWForm();


        form.AddField("Tanid", tan_id);

        // Send HTTP request
        using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "getbp", form))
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
                TanV = JsonUtility.FromJson<TangramValue>(www.downloadHandler.text);
                for (int a = 0; a <= 6; a++)
                {
                    if (a == 6)
                    {
                        Debug.Log(TanV.Roted[a] + " R");
                        ObBp[a].transform.eulerAngles = new Vector3(ObBp[a].transform.eulerAngles.x, ObBp[a].transform.eulerAngles.y, TanV.Roted[a]);
                        // ob2[a].transform.eulerAngles = new Vector3(ob2[a].transform.eulerAngles.x, ob2[a].transform.eulerAngles.y, TanV.Roted[a]);


                    }
                    else
                    {
                        Debug.Log(TanV.DistanceX[a] + " X");
                        Debug.Log(TanV.DistanceY[a] + " Y");
                        Debug.Log(TanV.Roted[a] + " R");
                        ObBp[a].GetComponent<RectTransform>().anchoredPosition = new Vector2(ob1.GetComponent<RectTransform>().anchoredPosition.x + TanV.DistanceX[a], ob1.GetComponent<RectTransform>().anchoredPosition.y + TanV.DistanceY[a]);
                        ObBp[a].GetComponent<RectTransform>().anchoredPosition = new Vector2(SqureBp.GetComponent<RectTransform>().anchoredPosition.x + TanV.DistanceX[a], SqureBp.GetComponent<RectTransform>().anchoredPosition.y + TanV.DistanceY[a]);
                        ObBp[a].transform.eulerAngles = new Vector3(ObBp[a].transform.eulerAngles.x, ObBp[a].transform.eulerAngles.y, TanV.Roted[a]);
                        // ob2[a].GetComponent<RectTransform>().anchoredPosition = new Vector2(ob1.GetComponent<RectTransform>().anchoredPosition.x + TanV.DistanceX[a], ob1.GetComponent<RectTransform>().anchoredPosition.y + TanV.DistanceY[a]);
                        // ob2[a].transform.eulerAngles = new Vector3(ob2[a].transform.eulerAngles.x, ob2[a].transform.eulerAngles.y, TanV.Roted[a]);

                    }
                }

                // Debug.Log(www.downloadHandler.text);
                www.Dispose();
            }
        }

    }



    IEnumerator LoadBluePrintForTest(int tan_id)
    {


        WWWForm form = new WWWForm();


        form.AddField("Tanid", tan_id);

        // Send HTTP request
        using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "getbp", form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {

                TanV = JsonUtility.FromJson<TangramValue>(www.downloadHandler.text);
                for (int a = 0; a <= 6; a++)
                {
                    if (a == 6)
                    {

                        ob2[a].transform.eulerAngles = new Vector3(ob2[a].transform.eulerAngles.x, ob2[a].transform.eulerAngles.y, TanV.Roted[a]);


                    }
                    else
                    {


                        ob2[a].GetComponent<RectTransform>().anchoredPosition = new Vector2(ob1.GetComponent<RectTransform>().anchoredPosition.x + TanV.DistanceX[a], ob1.GetComponent<RectTransform>().anchoredPosition.y + TanV.DistanceY[a]);
                        ob2[a].transform.eulerAngles = new Vector3(ob2[a].transform.eulerAngles.x, ob2[a].transform.eulerAngles.y, TanV.Roted[a]);

                    }
                }

                // Debug.Log(www.downloadHandler.text);
                www.Dispose();
            }
        }

    }


}
