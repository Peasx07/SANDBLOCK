using System.Collections;
using System.Collections.Generic;
using Project.Networking;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class SetTanGramColor : MonoBehaviour
{

    public TanGramValues tangramValue;
    public Build build;
    public bool CanPlace;
    public GameObject Player, BoatRef;
    DriveBoat boatControl;
    [SerializeField] private DestroyBuild destroyBuild;
    [SerializeField] private GameObject[] TangramObj = new GameObject[7];
    [SerializeField] private loadgame loadgame;
    [SerializeField] private JoinRooms joinRooms;
    Color Coll;
    void Start()
    {
        tangramValue = this.GetComponent<TanGramValues>();



    }
    public void SetColor()
    {
        destroyBuild.setTanGramColor = this.GetComponent<SetTanGramColor>();

        for (int i = 0; i <= 6; i++)
        {
            if (ColorUtility.TryParseHtmlString(GetComponent<TanGramValues>().Color[i], out Coll))
            {
                // Set the color of the Renderer's material
                this.gameObject.transform.GetChild(i).GetComponent<Renderer>().material.color = Coll;

            }

        }

        if (tangramValue.TanAction != 3)
        {
            // destroyBuild.SetDestroy();
        }

        // build.BuildSucess = true

        if (tangramValue.TanAction == 5 || tangramValue.TanAction == 6)
        {
            // transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);

        }
        else if (tangramValue.TanAction == 3)
        {

            boatControl = this.gameObject.AddComponent<DriveBoat>();
            boatControl.player = Player;
            boatControl.Drive = false;

            for (int i = 0; i <= 6; i++)
            {
                // this.GetComponent<DestroyBuild>().TanChi[i].GetComponent<CheckDestroyTangram>().boatControl = boatControl;
                this.gameObject.transform.GetChild(i).GetComponent<CheckDestroyTangram>().boatControl = boatControl;
            }

        }
        else
        {
            // build.BuildSucess = true;
        }


        build.BuildSucess = true;


    }
    DestroyBuild DestroyBuildss;

    public void SetBoat()
    {
        DestroyBuildss = gameObject.GetComponent<DestroyBuild>();
        if (tangramValue.TanAction == 3)
        {
            Debug.Log("Boattt");
            GameObject obj;
            obj = Instantiate(new GameObject("Roted"), transform);
            obj.transform.localPosition = Vector3.zero;
            obj.AddComponent<CheckDestroyTangram>();
            obj.GetComponent<CheckDestroyTangram>().MasterItem = gameObject.transform.GetChild(1).GetComponent<CheckDestroyTangram>().MasterItem;
            obj.GetComponent<CheckDestroyTangram>().PlayerAnim = gameObject.transform.GetChild(1).GetComponent<CheckDestroyTangram>().PlayerAnim;
            for (int i = 0; i < 7; i++)
            {

                DestroyBuildss.TanChi[i].transform.parent = obj.transform;

            }
            for (int i = 0; i < DestroyBuildss.Sticker.Length; i++)
            {
                if (DestroyBuildss.Sticker[i] != null)
                {
                    DestroyBuildss.Sticker[i].transform.parent = obj.transform;

                }

            }


            if (tangramValue.BoatRotedStage == 1)
            {
                obj.transform.localRotation = Quaternion.Euler(0, 90, 0);

            }
            else if (tangramValue.BoatRotedStage == 2)
            {
                obj.transform.localRotation = Quaternion.Euler(0, 270, 0);

            }


            BoatRef.transform.parent = obj.transform;
            BoatRef.transform.position = DestroyBuildss.TanChi[tangramValue.BoatStandPoint].transform.position;
            BoatRef.transform.position = new Vector3(BoatRef.transform.position.x, BoatRef.transform.position.y + 6, BoatRef.transform.position.z);
        }

    }
    public void SetAI()
    {
        DestroyBuildss = gameObject.GetComponent<DestroyBuild>();

        if (tangramValue.TanAction == 5)
        {//Bird 87
            // transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
            GameObject obj;
            obj = Instantiate(new GameObject("Roted"), transform);
            obj.transform.localPosition = Vector3.zero;
            obj.AddComponent<CheckDestroyTangram>();
            obj.GetComponent<CheckDestroyTangram>().MasterItem = gameObject.transform.GetChild(1).GetComponent<CheckDestroyTangram>().MasterItem;
            obj.GetComponent<CheckDestroyTangram>().PlayerAnim = gameObject.transform.GetChild(1).GetComponent<CheckDestroyTangram>().PlayerAnim;
            for (int i = 6; i >= 0; i--)
            {
                gameObject.transform.GetChild(i).transform.parent = obj.transform;


            }
            for (int i = 0; i < DestroyBuildss.Sticker.Length; i++)
            {
                if (DestroyBuildss.Sticker[i] != null)
                {
                    DestroyBuildss.Sticker[i].transform.parent = obj.transform;

                }

            }
            if (tangramValue.BirdRotedStage == 1)
            {
                obj.transform.localRotation = Quaternion.Euler(0, 87, 0);

            }
            else if (tangramValue.BirdRotedStage == 2)
            {
                obj.transform.localRotation = Quaternion.Euler(0, 267, 0);

            }

            gameObject.AddComponent<BirdRandom>();
            gameObject.GetComponent<BirdRandom>().MoveAnim = true;
            gameObject.GetComponent<BirdRandom>().joinRooms = joinRooms;
            gameObject.GetComponent<BirdRandom>().loadgame = loadgame;
            gameObject.GetComponent<BirdRandom>().RefTranFrom = obj.transform;

        }
        else if (tangramValue.TanAction == 6)
        {//Rabbit  95
            // transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);

            GameObject obj;
            obj = Instantiate(new GameObject("Roted"), transform);
            obj.transform.localPosition = Vector3.zero;

            obj.AddComponent<CheckDestroyTangram>();
            obj.GetComponent<CheckDestroyTangram>().MasterItem = gameObject.transform.GetChild(1).GetComponent<CheckDestroyTangram>().MasterItem;
            obj.GetComponent<CheckDestroyTangram>().PlayerAnim = gameObject.transform.GetChild(1).GetComponent<CheckDestroyTangram>().PlayerAnim;

            for (int i = 6; i >= 0; i--)
            {
                gameObject.transform.GetChild(i).transform.parent = obj.transform;

            }
            for (int i = 0; i < DestroyBuildss.Sticker.Length; i++)
            {
                if (DestroyBuildss.Sticker[i] != null)
                {
                    DestroyBuildss.Sticker[i].transform.parent = obj.transform;

                }

            }
            if (tangramValue.RabbitRotedStage == 1)
            {
                obj.transform.localRotation = Quaternion.Euler(0, 95, 0);
            }
            else if (tangramValue.RabbitRotedStage == 2)
            {
                obj.transform.localRotation = Quaternion.Euler(0, 275, 0);
            }

            gameObject.AddComponent<NavMeshAgent>();
            gameObject.GetComponent<NavMeshAgent>().radius = 3.12f;

            gameObject.AddComponent<RandomMovement>();
            gameObject.GetComponent<RandomMovement>().range = 20;
            gameObject.GetComponent<RandomMovement>().CanMove = true;
            gameObject.GetComponent<RandomMovement>().RefTransFrom = obj.transform;
            gameObject.GetComponent<RandomMovement>().loadgame = loadgame;
            gameObject.GetComponent<RandomMovement>().joinRooms = joinRooms;




        }

        build.BuildSucess = true;

    }

}
