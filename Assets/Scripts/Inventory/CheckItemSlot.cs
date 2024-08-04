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
    [SerializeField] private GameObject ItemPrefab, Inventory, GiftBox;
    [SerializeField] private Button Meeting, Setting, CraftTanGram, OpenBag, Achivement;

    public Build CanBuild;
    RectTransform rec;
    ItemData ItD;
    TanGramValues tanGramValues;
    public GameObject ShortCutBg;

    public GameObject[] Slot, Itemes;
    public List<GameObject> ItemInShortCut;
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
        // StartCoroutine(AutoLoadItem());

    }
    IEnumerator AutoLoadItem()
    {
        yield return new WaitForSeconds(60);
        LoadVallssss();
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
                StartCoroutine(LoadItems(actionsss, 0));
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


    bool HaveGiveBox;
    public void LoadItemsss(int actionsss, int u_id)
    {
        StartCoroutine(LoadItems(actionsss, u_id));
    }
    IEnumerator LoadItems(int actionsss, int u_id)
    {


        WWWForm form = new WWWForm();

        if (actionsss == 3)
        {
            form.AddField("u_id", u_id);

        }
        else
        {
            form.AddField("u_id", PlayerPrefs.GetInt("u_id"));

        }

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

                    if (actionsss != 3)
                    {
                        CraftTangram.Length = ItD.i_id.Length;
                        CraftTangram.init();
                    }


                    for (int i = 0; i < ItD.i_id.Length; i++)
                    {

                        tanGramValues.Color = ItD.Color[i].ToArray();
                        tanGramValues.SDisX = ItD.SDisX[i];
                        tanGramValues.SDisY = ItD.SDisY[i];
                        tanGramValues.SId = ItD.SId[i];
                        tanGramValues.Sim = ItD.Sim[i];
                        tanGramValues.Sn = ItD.Sn[i];
                        tanGramValues.SRo = ItD.SRo[i];
                        tanGramValues.SSc = ItD.SSc[i];
                        tanGramValues.TanAction = ItD.action[i];
                        tanGramValues.BirdRotedStage = ItD.BirdRotedStage[i];
                        tanGramValues.RabbitRotedStage = ItD.RabbitRotedStage[i];
                        tanGramValues.BoatRotedStage = ItD.BoatRotedStage[i];
                        tanGramValues.BoatStandPoint = ItD.BoatStandPoint[i];

                        tanGramValues = GetComponent<TanGramValues>();


                        if (ItD.i_status[i] == 3 && (actionsss == 1 || actionsss == 3))//Build Auto
                        {
                            // runsc.GetComponent<UseItem>().BuildAuto(ItD.tan_id[i], 1, ItD.PosX[i], ItD.PosY[i], ItD.PosZ[i], ItD.Roted[i], ItD.i_id[i], tanGramValues);
                            TanGramMaster.Color = ItD.Color[i].ToArray();
                            TanGramMaster.SDisX = ItD.SDisX[i];
                            TanGramMaster.SDisY = ItD.SDisY[i];
                            TanGramMaster.SId = ItD.SId[i];
                            TanGramMaster.Sim = ItD.Sim[i];
                            TanGramMaster.Sn = ItD.Sn[i];
                            TanGramMaster.SRo = ItD.SRo[i];
                            TanGramMaster.SSc = ItD.SSc[i];
                            TanGramMaster.TanAction = ItD.action[i];
                            TanGramMaster.BirdRotedStage = ItD.BirdRotedStage[i];
                            TanGramMaster.RabbitRotedStage = ItD.RabbitRotedStage[i];
                            TanGramMaster.BoatRotedStage = ItD.BoatRotedStage[i];
                            TanGramMaster.BoatStandPoint = ItD.BoatStandPoint[i];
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
                        else if (ItD.i_status[i] == 1 && actionsss != 3)//Create ItemOnSlot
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

                            CheckItemSlotValue();
                            // Texture2D texture = LoadTextureFromFile("Assets/TanGramUI/ItemUI/" + ItD.image[i]);
                            Texture2D texture = Resources.Load<Texture2D>("ItemUI/" + ItD.image[i].Split(".png")[0]);

                            GameObject newChild = Instantiate(ItemPrefab, Inventory.GetComponent<Transform>());
                            newChild.GetComponent<RectTransform>().anchoredPosition = Slot[Vall[0]].GetComponent<RectTransform>().anchoredPosition;
                            newChild.name = ItD.i_id[i] + "_" + ItD.tan_id[i] + "_" + ItD.i_status[i] + "_" + ItD.action[i];

                            TanGramValues tanvs = newChild.GetComponent<TanGramValues>();
                            ItemValue itv = newChild.GetComponent<ItemValue>();
                            //TanGramValues
                            tanvs.Color = GetComponent<TanGramValues>().Color;
                            tanvs.SDisX = ItD.SDisX[i];
                            tanvs.SDisY = ItD.SDisY[i];
                            tanvs.SId = ItD.SId[i];
                            tanvs.Sim = ItD.Sim[i];
                            tanvs.Sn = ItD.Sn[i];
                            tanvs.SRo = ItD.SRo[i];
                            tanvs.SSc = ItD.SSc[i];
                            tanvs.TanAction = ItD.action[i];
                            tanvs.BirdRotedStage = ItD.BirdRotedStage[i];
                            tanvs.RabbitRotedStage = ItD.RabbitRotedStage[i];
                            tanvs.BoatRotedStage = ItD.BoatRotedStage[i];
                            tanvs.BoatStandPoint = ItD.BoatStandPoint[i];
                            //ItemData
                            itv.DistanceX = ItD.DistanceX[i].ToArray();
                            itv.DistanceY = ItD.DistanceY[i].ToArray();
                            itv.Roted = ItD.RotedBp[i].ToArray();
                            itv.point = ItD.point[i];
                            itv.action = ItD.actionbp[i];
                            itv.scale = ItD.scale[i];
                            itv.ob_name = ItD.ob_name[i];


                            newChild.GetComponent<UnityEngine.UI.Image>().sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
                            Itemes[Vall[1]] = newChild;
                            if (Vall[1] >= 3)
                            {
                                Itemes[Vall[1]].SetActive(false);

                            }



                        }
                        else if (ItD.i_status[i] == 2 && actionsss != 3)
                        {
                            CraftTangram.AddItem(ItD.i_id[i]);
                            if (GiftBox != null)
                            {
                                HaveGiveBox = true;
                                Destroy(GiftBox);

                            }




                        }

                        //Wait For Build
                        CanBuild.BuildSucess = true;

                        yield return new WaitUntil(() => CanBuild.BuildSucess);

                        if (CanBuild.BuildSucess)
                        {
                            CanBuild.BuildSucess = false;
                        }


                    }
                    //If Load And Build Success
                    Meeting.interactable = true;
                    Setting.interactable = true;
                    CraftTanGram.interactable = true;
                    OpenBag.interactable = true;
                    Achivement.interactable = true;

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



                    www.Dispose();

                }

                www.Dispose();

            }

        }

    }



    private void FixedUpdate()
    {
        Vector2 recs;
        Vector2 reci;
        ItemInShortCut.Clear();
        for (int i = 0; i < 3; i++)
        {
            recs = Slot[i].GetComponent<RectTransform>().anchoredPosition;
            foreach (var teme in Itemes)
            {
                if (teme != null)
                {
                    reci = teme.GetComponent<RectTransform>().anchoredPosition;
                    if (reci == recs)
                    {
                        ItemInShortCut.Add(teme);
                    }
                }
            }
        }
    }



    public void CheckItemSlotValue()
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

    public void CloseInventoryShortCut()
    {
        ShortCutBg.SetActive(false);

        for (int i = 0; i < 3; i++)
        {
            if (Slot[i] != null)
            {
                Slot[i].SetActive(false);
            }
        }
        foreach (var inve in ItemInShortCut)
        {
            if (inve != null)
            {
                inve.SetActive(false);
            }
        }
    }

    public void OpenInventoryShortCut()
    {
        ShortCutBg.SetActive(true);

        for (int i = 0; i < 3; i++)
        {
            if (Slot[i] != null)
            {
                Slot[i].SetActive(true);
            }
        }


        foreach (var inve in ItemInShortCut)
        {
            if (inve != null)
            {
                inve.SetActive(true);
            }
        }
    }

}
