using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using Project.Networking;


public class Build : MonoBehaviour
{

    [SerializeField] private player player;
    public GameObject[] objects;
    public GameObject Players;
    private GameObject pendingObject;
    [SerializeField] private TanGramValues tanGramValues;
    [SerializeField] private SetTanGramColor setTanGramColor;
    [SerializeField] private DestroyBuild destroyBuild;
    [SerializeField] private CheckItemSlot checkItemSlot;
    [Header("Multiplayer")]
    [SerializeField] private loadgame loadgame;
    public List<GameObject> AllItems;

    private Vector3 pos;
    private RaycastHit hit;
    public float rotedAmount;
    public float gridSize;
    bool gridOn = false;
    private int i_ids;
    bool isMove;
    [SerializeField] private Toggle gridToggle;

    public GameObject conbtn;

    //For Craft Anim
    public Transform TargetObject, Squre, SqureBoom;
    [SerializeField] private Vector3[] SqurePosition, SqureBoomPosition, TargetPosition;
    [SerializeField] private Quaternion[] SqureRoted, SqureBoomRoted, TargetRoted;
    private float timer = 0f, animationDuration = .2f;
    public bool a, transitioning, BuildSucess = true;



    void Update()
    {
        if (pendingObject != null)
        {
            if (gridOn)
            {
                pendingObject.transform.position = new Vector3(
                    RoundNearestGrid(pos.x),
                    RoundNearestGrid(pos.y),
                    RoundNearestGrid(pos.z)
                );
            }
            else { pendingObject.transform.position = pos; }

        }

        if (transitioning)
        {
            timer += Time.deltaTime;


            float t = Mathf.Clamp01(timer / animationDuration);




            for (int i = 0; i <= 6; i++)
            {
                if (!a)
                {
                    destroyBuild.TanChi[i].transform.position = Vector3.Lerp(SqurePosition[i], SqureBoomPosition[i], t);
                    destroyBuild.TanChi[i].transform.rotation = Quaternion.Lerp(SqureRoted[i], SqureBoomRoted[i], t);

                }
                else
                {
                    destroyBuild.TanChi[i].transform.position = Vector3.Lerp(SqureBoomPosition[i], TargetPosition[i], t);
                    destroyBuild.TanChi[i].transform.rotation = Quaternion.Lerp(SqureBoomRoted[i], TargetRoted[i], t);

                }


            }



            if (timer >= animationDuration)
            {
                if (a)
                {
                    // enabled = false;
                    timer = 0f;
                    a = false;
                    transitioning = false;
                    checkItemSlot.CloseInventoryShortCut();
                    conbtn.SetActive(true);
                    player.CanMove = true;


                }
                else
                {
                    transitioning = false;
                    StartCoroutine(WaitAnim());

                }

            }
        }

    }
    public void PlaceObject()
    {

        if (!isMove)
        {
            if (tanGramValues.TanAction == 6 || tanGramValues.TanAction == 5)
            {

                setTanGramColor.SetAI();
            }
            // CraftAnim();
        }
        else
        {
            if (tanGramValues.TanAction == 5)
            {
                pendingObject.GetComponent<BirdRandom>().CanFly = true;
                pendingObject.GetComponent<BirdRandom>().CanRunSc = true;
                pendingObject.GetComponent<BirdRandom>().MoveAnim = true;

                // StartCoroutine(pendingObject.GetComponent<BirdRandom>().MoveObject());
                Debug.LogWarning("Birddddddd");
            }
            isMove = false;

        }
        conbtn.SetActive(false);
        checkItemSlot.OpenInventoryShortCut();
        if (loadgame.MultiPlayerStage)
        {
            StartCoroutine(SaveBuild(i_ids, pendingObject.transform.localPosition.x, pendingObject.transform.localPosition.y, pendingObject.transform.localPosition.z, pendingObject.transform.localEulerAngles.y, status: "multiplayer"));

        }
        else
        {
            StartCoroutine(SaveBuild(i_ids, pendingObject.transform.localPosition.x, pendingObject.transform.localPosition.y, pendingObject.transform.localPosition.z, pendingObject.transform.localEulerAngles.y, status: "local"));

        }

        pendingObject = null;
        player.CanHit = true;

        // ItemSystem.GetComponent<CheckItemSlot>().LoadItems();
    }

    public void RotedObject()
    {
        pendingObject.transform.Rotate(Vector3.up, rotedAmount);
    }

    multiplayerplayer multiplayerplayer;
    private void FixedUpdate()
    {
        // Debug.Log(player.PlayerHitTag == "");
        if (loadgame.MultiPlayerStage)
        {
            multiplayerplayer = loadgame.ThisPlayer.GetComponent<multiplayerplayer>();
            if (multiplayerplayer.PlayerHitTag == "bridge")
            {
                pos = new Vector3(loadgame.ThisPlayer.transform.position.x + 3, loadgame.ThisPlayer.transform.position.y - 3.8f, loadgame.ThisPlayer.transform.position.z);

            }
            else if (multiplayerplayer.PlayerHitTag != "build")
            {
                pos = new Vector3(loadgame.ThisPlayer.transform.position.x - 2, loadgame.ThisPlayer.transform.position.y, loadgame.ThisPlayer.transform.position.z);

            }
        }
        else
        {
            if (player.PlayerHitTag == "bridge")
            {
                pos = new Vector3(Players.transform.position.x + 3, Players.transform.position.y - 3.8f, Players.transform.position.z);

            }
            else if (player.PlayerHitTag != "build")
            {
                pos = new Vector3(Players.transform.position.x - 2, Players.transform.position.y, Players.transform.position.z);

            }
        }


    }
    public int ItemIndex;
    public void SelectObject(int action, float PosX, float PosY, float PosZ, int Roted, int i_id)
    {
        objects[0].tag = "build";
        if (action == 1)//Manual Build
        {

            player.CanHit = false;
            i_ids = i_id;
            pendingObject = Instantiate(objects[0], pos, transform.rotation);
            AllItems.Add(pendingObject);

            for (int i = 7; i < objects[0].transform.childCount; i++)
            {
                Destroy(objects[0].transform.GetChild(i).gameObject);
            }
            TargetObject = pendingObject.GetComponent<Transform>();
            //Check TanGramValues
            tanGramValues = pendingObject.GetComponent<TanGramValues>();
            setTanGramColor = pendingObject.GetComponent<SetTanGramColor>();
            destroyBuild = pendingObject.GetComponent<DestroyBuild>();

            setTanGramColor.SetColor();
            destroyBuild.SetDestroy();
            checkItemSlot.CloseInventoryShortCut();
            CraftAnim();

            pendingObject.name = i_id + "_" + (AllItems.Count - 1);

        }
        else if (action == 2)//Build Auto
        {


            pendingObject = Instantiate(objects[0], new Vector3(PosX, PosY, PosZ), Quaternion.Euler(0, Roted, 0));


            for (int i = 7; i < objects[0].transform.childCount; i++)
            {
                Destroy(objects[0].transform.GetChild(i).gameObject);
            }


            //Check TanGramValues
            tanGramValues = pendingObject.GetComponent<TanGramValues>();
            setTanGramColor = pendingObject.GetComponent<SetTanGramColor>();
            destroyBuild = pendingObject.GetComponent<DestroyBuild>();


            setTanGramColor.SetColor();


            destroyBuild.SetDestroy();


            if (tanGramValues.TanAction == 6 || tanGramValues.TanAction == 5)
            {

                setTanGramColor.SetAI();
            }
            AllItems.Add(pendingObject);
            pendingObject.name = i_id + "_" + (AllItems.Count - 1);
            pendingObject = null;


            // BuildSucess = true;
        }
        else if (action == 3)//Move
        {
            player.CanHit = false;

            i_ids = i_id;
            pendingObject = Instantiate(objects[1], pos, transform.rotation);
            AllItems.Add(pendingObject);

            TargetObject = pendingObject.GetComponent<Transform>();

            //Check TanGramValues
            tanGramValues = pendingObject.GetComponent<TanGramValues>();
            setTanGramColor = pendingObject.GetComponent<SetTanGramColor>();
            destroyBuild = pendingObject.GetComponent<DestroyBuild>();
            if (tanGramValues.TanAction == 5)
            {
                pendingObject.GetComponent<BirdRandom>().CanFly = false;
                pendingObject.GetComponent<BirdRandom>().MoveAnim = false;

                //Canfly == false
            }
            isMove = true;

            checkItemSlot.CloseInventoryShortCut();
            conbtn.SetActive(true);

            pendingObject.name = i_id + "_" + (AllItems.Count - 1);

        }
        else if (action == 4)
        {
            GameObject pdo;
            pdo = Instantiate(objects[0], new Vector3(PosX, PosY, PosZ), Quaternion.Euler(0, Roted, 0));


            for (int i = 7; i < objects[0].transform.childCount; i++)
            {
                Destroy(objects[0].transform.GetChild(i).gameObject);
            }


            //Check TanGramValues
            tanGramValues = pdo.GetComponent<TanGramValues>();
            setTanGramColor = pdo.GetComponent<SetTanGramColor>();
            destroyBuild = pdo.GetComponent<DestroyBuild>();


            setTanGramColor.SetColor();


            destroyBuild.SetDestroy();


            if (tanGramValues.TanAction == 6 || tanGramValues.TanAction == 5)
            {

                setTanGramColor.SetAI();
            }
            AllItems.Add(pdo);
            pdo.name = i_id + "_" + (AllItems.Count - 1);
            pdo = null;
        }
        else if (action == 5)
        {

            player.CanHit = false;
            GameObject pdo;
            i_ids = i_id;
            pdo = Instantiate(AllItems[ItemIndex], pos, transform.rotation);
            AllItems.Add(pdo);

            TargetObject = pdo.GetComponent<Transform>();

            //Check TanGramValues
            tanGramValues = pdo.GetComponent<TanGramValues>();
            setTanGramColor = pdo.GetComponent<SetTanGramColor>();
            destroyBuild = pdo.GetComponent<DestroyBuild>();
            if (tanGramValues.TanAction == 5)
            {
                pdo.GetComponent<BirdRandom>().CanFly = false;
                pdo.GetComponent<BirdRandom>().MoveAnim = false;

                //Canfly == false
            }
            isMove = true;

            checkItemSlot.CloseInventoryShortCut();
            conbtn.SetActive(true);

            pdo.name = i_id + "_" + (AllItems.Count - 1);
            Destroy(AllItems[ItemIndex]);
        }


    }

    public void ToggleGrid()
    {
        if (gridToggle.isOn)
        {
            gridOn = false;
        }
        else { gridOn = false; }
    }

    float RoundNearestGrid(float pos)
    {
        float xDif = pos % gridSize;
        pos -= xDif;
        if (xDif > (gridSize / 2))
        {
            pos += gridSize;
        }
        return pos;
    }

    IEnumerator SaveBuild(int i_id, float PosX, float PosY, float PosZ, float Roted, string status)
    {


        WWWForm form = new WWWForm();


        if (status == "local")
        {
            form.AddField("action", 1);
        }
        else if (status == "multiplayer")
        {
            form.AddField("action", 5);
            form.AddField("u_id", loadgame.HostUID);
        }

        form.AddField("i_id", i_id);
        form.AddField("status", 3);
        form.AddField("PosX", PosX.ToString());
        form.AddField("PosY", PosY.ToString());
        form.AddField("PosZ", PosZ.ToString());
        form.AddField("Roted", Roted.ToString());

        // Send HTTP request
        using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "savebuild", form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                www.Dispose();
                // BuildSucess = false;
                // if (www.downloadHandler.text == "1")
                // {
                //     BuildSucess = true;
                //     BuildSucess = false;
                //     yield return new WaitForSeconds(.2f);
                // }


            }
        }

    }

    //Craft Animation
    private void CraftAnim()
    {
        player.CanMove = false;
        Squre.position = TargetObject.position;
        SqureBoom.position = TargetObject.position;
        Squre.localScale = TargetObject.localScale;
        SqureBoom.localScale = TargetObject.localScale;


        for (int i = 0; i <= 6; i++)
        {
            Debug.Log(destroyBuild.TanChi[i]);
            SqurePosition[i] = Squre.transform.GetChild(i).position;
            SqureRoted[i] = Squre.transform.GetChild(i).rotation;

            SqureBoomPosition[i] = SqureBoom.transform.GetChild(i).position;
            SqureBoomRoted[i] = SqureBoom.transform.GetChild(i).rotation;

            TargetPosition[i] = destroyBuild.TanChi[i].transform.position;
            TargetRoted[i] = destroyBuild.TanChi[i].transform.rotation;


        }
        transitioning = true;

    }
    IEnumerator WaitAnim()
    {

        yield return new WaitForSeconds(.4f);
        a = true;
        timer = 0f;
        transitioning = true;

    }
}
