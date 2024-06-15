using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class SetTanGramColor : MonoBehaviour
{

    public TanGramValues tangramValue;
    public Build build;
    public bool CanPlace;
    public GameObject Player;
    public GameObject Cube, CubeClone;
    BoatControl boatControl;
    [SerializeField] private DestroyBuild destroyBuild;
    [SerializeField] private GameObject[] TangramObj = new GameObject[7];
    Color Coll;
    void Start()
    {
        tangramValue = this.GetComponent<TanGramValues>();



    }
    public void SetColor()
    {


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
            transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);

        }
        else if (tangramValue.TanAction == 3)
        {

            boatControl = this.gameObject.AddComponent<BoatControl>();
            boatControl.Player = Player;

            for (int i = 0; i <= 6; i++)
            {
                this.gameObject.transform.GetChild(i).GetComponent<CheckDestroyTangram>().boatControl = boatControl;
            }
            // GameObject obj;
            // obj = Instantiate(new GameObject("Roted"), transform);
            // obj.transform.localPosition = Vector3.zero;
            // obj.AddComponent<CheckDestroyTangram>();
            // obj.GetComponent<CheckDestroyTangram>().MasterItem = gameObject.transform.GetChild(1).GetComponent<CheckDestroyTangram>().MasterItem;
            // obj.GetComponent<CheckDestroyTangram>().PlayerAnim = gameObject.transform.GetChild(1).GetComponent<CheckDestroyTangram>().PlayerAnim;
            // for (int n = gameObject.transform.childCount - 1; n >= 0; n--)
            // {
            //     // Debug.Log();
            //     if (gameObject.transform.GetChild(n).tag == "build")
            //     {
            //         for(int i=0; i < 7; i++){
            //             if(TangramObj[i] == null){
            //                 TangramObj[i]  = gameObject.transform.GetChild(n).gameObject;
            //                 break;
            //             }                        
            //         }
            //         gameObject.transform.GetChild(n).transform.parent = obj.transform;

            //     }


            // }
            // destroyBuild.TanChi = TangramObj;
            // destroyBuild.SetDestroy();
        }
        else
        {
            // build.BuildSucess = true;
        }


        build.BuildSucess = true;


    }
    public void SetAI()
    {
        if (tangramValue.TanAction == 5)
        {//Bird 87
            transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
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
            if (tangramValue.BirdRotedStage == 1)
            {
                obj.transform.localRotation = Quaternion.Euler(0, 87, 0);

            }
            else if (tangramValue.BirdRotedStage == 2)
            {
                obj.transform.localRotation = Quaternion.Euler(0, 267, 0);

            }

            gameObject.AddComponent<BirdRandom>();
            gameObject.GetComponent<BirdRandom>().RefTranFrom = obj.transform;
        }
        else if (tangramValue.TanAction == 6)
        {//Rabbit  95
            transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);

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



        }
        else if (tangramValue.TanAction == 3)
        {
            // GameObject obj;
            // obj = Instantiate(new GameObject("Roted"), transform);
            // obj.transform.localPosition = Vector3.zero;
            // obj.AddComponent<CheckDestroyTangram>();
            // obj.GetComponent<CheckDestroyTangram>().MasterItem = gameObject.transform.GetChild(1).GetComponent<CheckDestroyTangram>().MasterItem;
            // obj.GetComponent<CheckDestroyTangram>().PlayerAnim = gameObject.transform.GetChild(1).GetComponent<CheckDestroyTangram>().PlayerAnim;
            // for (int n = gameObject.transform.childCount - 1; n >= 0; n--)
            // {
            //     // Debug.Log();
            //     if (gameObject.transform.GetChild(n).tag == "build")
            //     {
            //         for(int i=0; i < 7; i++){
            //             if(TangramObj[i] == null){
            //                 TangramObj[i]  = gameObject.transform.GetChild(n).gameObject;
            //                 break;
            //             }                        
            //         }
            //         gameObject.transform.GetChild(n).transform.parent = obj.transform;

            //     }


            // }
            // destroyBuild.TanChi = TangramObj;
            // destroyBuild.SetDestroy();
        }
        build.BuildSucess = true;

    }

}
