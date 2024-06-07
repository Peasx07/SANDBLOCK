using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class TanGramAnimation : MonoBehaviour
{

    public GameObject[] ob2 = new GameObject[7];
    public GameObject[] TanMaster;
    private float[] DisX = new float[7];
    private float[] DisY = new float[7];
    public float SX, SY;
    public string[] Sim = new string[5];
    public int[] RanTanId = new int[12];
    public float dviX = 16;
    public float dviY = 15;
    //For Craft Anim
    public Transform TargetObject, Squre, SqureBoom;
    [SerializeField] private Vector3[] SqurePosition = new Vector3[7], SqureBoomPosition = new Vector3[7], TargetPosition = new Vector3[7];
    [SerializeField] private Quaternion[] SqureRoted = new Quaternion[7], SqureBoomRoted = new Quaternion[7], TargetRoted = new Quaternion[7];
    private float timer = 0f, animationDuration = .2f;
    public bool a, transitioning, BuildSucess = true;

    public void LoadTan()
    {
        int tan_id = RanTanId[Random.Range(0, RanTanId.Length)];
        if (tan_id != 0)
        {
            StartCoroutine(TanGramBluePrints(tan_id));

        }

    }

    TangramValue Tanv;


    void Awake()
    {
        LoadTan();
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
                if (www.downloadHandler.text != "0")
                {

                    Tanv = JsonUtility.FromJson<TangramValue>(www.downloadHandler.text);

                    CraftTan();
                }
                www.Dispose();

            }
        }

    }

    private void CraftTan()
    {



        for (int i = 0; i <= 6; i++)
        {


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

        ob2[Tanv.point - 1].transform.localPosition = new Vector3(SX, SY, 0);
        for (int i = 0; i <= 6; i++)
        {
            if (i != Tanv.point - 1)
            {
                ob2[i].transform.localPosition = new Vector3(ob2[Tanv.point - 1].transform.localPosition.x + DisX[i], ob2[Tanv.point - 1].transform.localPosition.y + DisY[i], 0);
            }
        }
        CraftAnim();
    }

    private void Update()
    {
        if (transitioning)
        {
            timer += Time.deltaTime;


            float t = Mathf.Clamp01(timer / animationDuration);




            for (int i = 0; i <= 6; i++)
            {
                if (!a)
                {
                    ob2[i].transform.position = Vector3.Lerp(SqurePosition[i], SqureBoomPosition[i], t);
                    ob2[i].transform.rotation = Quaternion.Lerp(SqureRoted[i], SqureBoomRoted[i], t);

                }
                else
                {
                    ob2[i].transform.position = Vector3.Lerp(SqureBoomPosition[i], TargetPosition[i], t);
                    ob2[i].transform.rotation = Quaternion.Lerp(SqureBoomRoted[i], TargetRoted[i], t);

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

                }
                else
                {
                    transitioning = false;
                    StartCoroutine(WaitAnim());

                }

            }
        }

    }
    //Craft Animation
    private void CraftAnim()
    {
        Squre.position = TargetObject.position;
        SqureBoom.position = TargetObject.position;
        Squre.localScale = TargetObject.localScale;
        SqureBoom.localScale = TargetObject.localScale;


        for (int i = 0; i <= 6; i++)
        {
            SqurePosition[i] = Squre.transform.GetChild(i).position;
            SqureRoted[i] = Squre.transform.GetChild(i).rotation;

            SqureBoomPosition[i] = SqureBoom.transform.GetChild(i).position;
            SqureBoomRoted[i] = SqureBoom.transform.GetChild(i).rotation;

            TargetPosition[i] = TargetObject.transform.GetChild(i).position;
            TargetRoted[i] = TargetObject.transform.GetChild(i).rotation;


        }
        transitioning = true;

    }
    IEnumerator WaitAnim()
    {

        yield return new WaitForSeconds(.4f);
        a = true;
        timer = 0f;
        transitioning = true;
        yield return new WaitForSeconds(2);
        LoadTan();
    }
}
