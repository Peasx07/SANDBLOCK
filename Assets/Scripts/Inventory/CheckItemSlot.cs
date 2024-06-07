using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.IO;
using UnityEngine.UI;
using System;
using CheckServer;
using UnityEngine.SceneManagement;
using Newtonsoft.Json;

public class CheckItemSlot : MonoBehaviour
{
    //Call Class

    [SerializeField] private UseHammer Usehammers;
    [SerializeField] private CraftTangram CraftTangram;
    [SerializeField] private CraftSystem craftSystem;
    [SerializeField] private TanGramValues TanGramMaster;

    public Build CanBuild;

    [SerializeField] private GameObject ItemPrefab, Inventory, GiftBox, TangramMaster;
    public GameObject runsc;
    RectTransform rec;
    ItemData ItD;
    TanGramValues tanGramValues;

    public GameObject[] Slot, Itemes;
    public int[] SlotValue;

    private int[] Vall = new int[2];
    CheckServerManager checkServerManager = new CheckServerManager();


    private void Awake()
    {
        ServerCheck();
        UserCheck();
        StartCoroutine(LoadValues(1));

        StartCoroutine(LoadSticker());

    }
    // private void FixedUpdate()
    // {
    //     ServerCheck();

    // }
    public void ServerCheck()
    {
        StartCoroutine(checkServerManager.ServerCheck(ServerCallBack));

    }
    public void UserCheck()
    {
        StartCoroutine(checkServerManager.UserCheck(UserCllBack));

    }
    private void ServerCallBack(bool success)
    {

        if (!success)
        {
            SceneManager.LoadScene("start");
        }

    }

    private void UserCllBack(bool success)
    {

        if (!success)
        {
            PlayerPrefs.SetInt("u_id", 0);
            SceneManager.LoadScene("start");
        }

    }
    public void LoadVallssss()
    {
        for (int i = 0; i < Slot.Length; i++)
        {
            if (Itemes[i] != null)
            {
                Destroy(Itemes[i]);

            }

        }


        StartCoroutine(LoadValues(2));
        StartCoroutine(LoadSticker());


    }

    IEnumerator LoadValues(int actionsss)
    {
        ServerCheck();
        CanBuild.BuildSucess = true;
        SlotValue = new int[Slot.Length];
        Itemes = new GameObject[Slot.Length];

        WWWForm form = new WWWForm();
        form.AddField("u_id", PlayerPrefs.GetInt("u_id"));


        // Send HTTP request
        using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "loaditem", form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
                www.Dispose();

            }
            else
            {
                StartCoroutine(LoadItems(actionsss));
                www.Dispose();


            }
        }

    }
    IEnumerator LoadSticker()
    {

        WWWForm form = new WWWForm();
        form.AddField("u_id", PlayerPrefs.GetInt("u_id"));


        // Send HTTP request
        using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "loadsticker", form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                www.Dispose();


            }
        }

    }


    string[] Colors = new string[7];
    float[] SDisX = new float[5];
    float[] SDisY = new float[5];
    string[] Sim = new string[5];
    string[] Sn = new string[5];
    int c;
    bool HaveGiveBox;

    IEnumerator LoadItems(int actionsss)
    {


        WWWForm form = new WWWForm();


        form.AddField("u_id", PlayerPrefs.GetInt("u_id"));

        // Send HTTP request
        using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "allitems", form))
        {

            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                // CanBuild.BuildSucess = true;
                if (www.downloadHandler.text == "0")
                {
                    www.Dispose();

                    Debug.Log("No items found.");
                    yield break; // Exit the coroutine if there are no items
                }

                if (www.downloadHandler.text != "0")
                {

                    // ItD = JsonUtility.FromJson<ItemData>(www.downloadHandler.text);/////
                    ItD = JsonConvert.DeserializeObject<ItemData>(www.downloadHandler.text);/////

                    www.Dispose();
                    tanGramValues = GetComponent<TanGramValues>();

                    CraftTangram.Length = ItD.i_id.Length;
                    CraftTangram.init();
                    Debug.Log("First DisX list: " + string.Join(", ", ItD.DistanceX[0]));
                    Debug.Log("First DisY list: " + string.Join(", ", ItD.DistanceY[0]));
                    Debug.Log("First Roted list: " + string.Join(", ", ItD.RotedBp[0]));
                    for (int i = 0; i < ItD.i_id.Length; i++)
                    {
                        //Color Values
                        Colors = new string[7];
                        Colors[0] = ItD.ColorB1[i];
                        Colors[1] = ItD.ColorB2[i];
                        Colors[2] = ItD.ColorMed[i];
                        Colors[3] = ItD.ColorSmall1[i];
                        Colors[4] = ItD.ColorSmall2[i];
                        Colors[5] = ItD.ColorTrep[i];
                        Colors[6] = ItD.ColorSqure[i];
                        //Sticker Value
                        //X Values
                        SDisX = new float[5];
                        SDisX[0] = ItD.SDisX1[i];
                        SDisX[1] = ItD.SDisX2[i];
                        SDisX[2] = ItD.SDisX3[i];
                        SDisX[3] = ItD.SDisX4[i];
                        SDisX[4] = ItD.SDisX5[i];
                        //Y Values
                        SDisY = new float[5];
                        SDisY[0] = ItD.SDisY1[i];
                        SDisY[1] = ItD.SDisY2[i];
                        SDisY[2] = ItD.SDisY3[i];
                        SDisY[3] = ItD.SDisY4[i];
                        SDisY[4] = ItD.SDisY5[i];
                        //SImage
                        Sim = new string[5];
                        Sim[0] = ItD.Sim1[i];
                        Sim[1] = ItD.Sim2[i];
                        Sim[2] = ItD.Sim3[i];
                        Sim[3] = ItD.Sim4[i];
                        Sim[4] = ItD.Sim5[i];
                        //SName
                        Sn = new string[5];
                        Sn[0] = ItD.Sn1[i];
                        Sn[1] = ItD.Sn2[i];
                        Sn[2] = ItD.Sn3[i];
                        Sn[3] = ItD.Sn4[i];
                        Sn[4] = ItD.Sn5[i];


                        tanGramValues.Color = Colors;
                        tanGramValues.SDisX = SDisX;
                        tanGramValues.SDisY = SDisY;
                        tanGramValues.Sim = Sim;
                        tanGramValues.Sn = Sn;
                        tanGramValues.TanAction = ItD.action[i];
                        // tanGramValues = GetComponent<TanGramValues>();  

                        if (ItD.i_status[i] == 3 && actionsss == 1)
                        {
                            // runsc.GetComponent<UseItem>().BuildAuto(ItD.tan_id[i], 1, ItD.PosX[i], ItD.PosY[i], ItD.PosZ[i], ItD.Roted[i], ItD.i_id[i], tanGramValues);
                            TanGramMaster.Color = Colors;
                            TanGramMaster.SDisX = SDisX;
                            TanGramMaster.SDisY = SDisY;
                            TanGramMaster.Sim = Sim;
                            TanGramMaster.Sn = Sn;
                            TanGramMaster.TanAction = ItD.action[i];

                            // craftSystem.LoadTanGramBlueprints(ItD.tan_id[i], 2, ItD.PosX[i], ItD.PosY[i], ItD.PosZ[i], ItD.Roted[i], ItD.i_id[i], tanGramValues);
                            craftSystem.Tanv.DistanceX = ItD.DistanceX[i].ToArray();
                            craftSystem.Tanv.DistanceY = ItD.DistanceY[i].ToArray();
                            craftSystem.Tanv.Roted = ItD.RotedBp[i].ToArray();
                            craftSystem.Tanv.point = ItD.point[i];
                            craftSystem.Tanv.action = ItD.actionbp[i];
                            craftSystem.Tanv.scale = ItD.scale[i];
                            craftSystem.Tanv.ob_name = ItD.ob_name[i];

                            
                            craftSystem.CraftTan(2, ItD.PosX[i], ItD.PosY[i], ItD.PosZ[i], ItD.Roted[i], ItD.i_id[i], tanGramValues);

                            // tanGramValues = new TanGramValues();
                        }
                        else if (ItD.i_status[i] == 1)
                        {
                            if (ItD.action[i] == 1)
                            {

                                if (!Usehammers.use)
                                {
                                    Usehammers.i_id = ItD.i_id[i];
                                    // Usehammers.Colors = Colors;
                                    Usehammers.use = true;
                                }

                                continue;
                            }

                            cccc();
                            // Texture2D texture = LoadTextureFromFile("Assets/TanGramUI/ItemUI/" + ItD.image[i]);
                            Texture2D texture = Resources.Load<Texture2D>("ItemUI/" + ItD.image[i].Split(".png")[0]);

                            GameObject newChild = Instantiate(ItemPrefab, Inventory.GetComponent<Transform>());
                            newChild.GetComponent<RectTransform>().anchoredPosition = Slot[Vall[0]].GetComponent<RectTransform>().anchoredPosition;
                            newChild.name = ItD.i_id[i] + "_" + ItD.tan_id[i] + "_" + ItD.i_status[i] + "_" + ItD.action[i];


                            newChild.GetComponent<TanGramValues>().Color = GetComponent<TanGramValues>().Color;
                            newChild.GetComponent<TanGramValues>().SDisX = SDisX;
                            newChild.GetComponent<TanGramValues>().SDisY = SDisY;
                            newChild.GetComponent<TanGramValues>().Sim = Sim;
                            newChild.GetComponent<TanGramValues>().Sn = Sn;
                            newChild.GetComponent<TanGramValues>().TanAction = ItD.action[i];


                            newChild.GetComponent<UnityEngine.UI.Image>().sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
                            Itemes[Vall[1]] = newChild;
                            if (Vall[1] >= 3)
                            {
                                Itemes[Vall[1]].SetActive(false);

                            }

                            // CanBuild.BuildSucess = true;

                        }
                        else if (ItD.i_status[i] == 2)
                        {
                            CraftTangram.AddItem(ItD.i_id[i]);
                            if (GiftBox != null)
                            {
                                HaveGiveBox = true;
                                Destroy(GiftBox);

                            }

                            // CanBuild.BuildSucess = true;


                        }
                        else
                        {
                            // CanBuild.BuildSucess = true;
                        }
                        Colors = new string[7];
                        CanBuild.BuildSucess = true;

                        yield return new WaitUntil(() => CanBuild.BuildSucess);

                        // yield return new WaitForSeconds(.2f);
                        // c++;
                        // Debug.Log(CanBuild.BuildSucess + " :BEF");
                        if (CanBuild.BuildSucess)
                        {
                            // c++;

                            CanBuild.BuildSucess = false;

                        }
                        // Debug.Log(CanBuild.BuildSucess + " :After");

                        // Debug.Log(c + " : Time");
                    }
                    CraftTangram.SetValsss();
                    if (Usehammers.use)
                    {
                        HaveGiveBox = true;
                        Destroy(GiftBox);
                    }
                    if (!HaveGiveBox)
                    {
                        if (GiftBox != null)
                        {
                            GiftBox.SetActive(true);
                        }
                    }
                    CanBuild.BuildSucess = true;

                    Debug.Log("BuildSuceess" + Time.deltaTime);
                    c = 0;
                    www.Dispose();

                }

                www.Dispose();

            }

        }

    }







    public void cccc()
    {
        for (int i = 0; i < SlotValue.Length; i++)
        {
            SlotValue[i] = 0;
        }
        for (int i = 0; i < Itemes.Length; i++)
        {
            if (Itemes[i] != null)
            {
                rec = Itemes[i].GetComponent<RectTransform>();
                // Debug.Log(Itemes[i].GetComponent<RectTransform>());

                for (int n = 0; n < Slot.Length; n++)
                {
                    if (rec.anchoredPosition == Slot[n].GetComponent<RectTransform>().anchoredPosition)
                    {
                        SlotValue[n] = 1;
                        Debug.Log(n);
                        break;
                    }
                }
            }
        }

        for (int i = 0; i < Slot.Length; i++)
        {
            if (SlotValue[i] == 0)
            {
                Vall[0] = i;
                break;
            }
        }


        for (int i = 0; i < Slot.Length; i++)
        {
            if (Itemes[i] == null)
            {
                Vall[1] = i;
                break;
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
