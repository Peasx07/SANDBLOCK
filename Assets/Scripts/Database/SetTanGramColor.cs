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

    Color Coll;
    void Start()
    {
        tangramValue = this.GetComponent<TanGramValues>();



    }
    public void SetColor()
    {
        Debug.Log("Set 1");

        for (int i = 0; i <= 6; i++)
        {
            if (ColorUtility.TryParseHtmlString(GetComponent<TanGramValues>().Color[i], out Coll))
            {
                // Set the color of the Renderer's material
                this.gameObject.transform.GetChild(i).GetComponent<Renderer>().material.color = Coll;

            }

        }

        Debug.Log("Set 2");

        // build.BuildSucess = true
     
        if (tangramValue.TanAction == 5 || tangramValue.TanAction == 6)
        {
            transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);

        }
        else if (tangramValue.TanAction == 3)
        {
            // CubeClone = Instantiate(Cube, this.transform);
            // CubeClone.transform.localPosition = new Vector3(-5.51f, 3.13f, 0);
            boatControl = this.gameObject.AddComponent<BoatControl>();
            boatControl.Player = Player;
            // boatControl.PointBox = CubeClone;
            for (int i = 0; i <= 6; i++)
            {
                this.gameObject.transform.GetChild(i).GetComponent<CheckDestroyTangram>().boatControl = boatControl;
            }
            // build.BuildSucess = true;

        }
        else
        {
            // build.BuildSucess = true;
        }
        Debug.Log("Set 3");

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

            obj.transform.localRotation = Quaternion.Euler(0, 87, 0);

            gameObject.AddComponent<BirdRandom>();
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

            obj.transform.localRotation = Quaternion.Euler(0, 95, 0);

            gameObject.AddComponent<NavMeshAgent>();
            gameObject.GetComponent<NavMeshAgent>().radius = 3.12f;

            gameObject.AddComponent<RandomMovement>();
            gameObject.GetComponent<RandomMovement>().range = 20;



        }
        build.BuildSucess = true;

    }

}
