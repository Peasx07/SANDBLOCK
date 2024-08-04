using System;
using System.Collections;
using System.Collections.Generic;
using Project.Networking;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class DestroyBuild : MonoBehaviour
{

   public GameObject[] TanChi = new GameObject[7];
   public GameObject[] Sticker;

   [SerializeField] private GameObject DestroyUI;
   [SerializeField] private Button[] desbtn = new Button[2];
   [SerializeField] private Build build;
   [SerializeField] private player player;
   [Header("Scripts")]
   public SetTanGramColor setTanGramColor;
   public CheckItemSlot Inventorysss;
   [SerializeField] private HostControler hostControler;



   //For Craft Anim
   public Transform Squre, SqureBoom;
   [SerializeField] private Vector3[] SqurePosition = new Vector3[7], SqureBoomPosition = new Vector3[7], TargetPosition = new Vector3[7];
   [SerializeField] private Quaternion[] SqureRoted = new Quaternion[7], SqureBoomRoted = new Quaternion[7], TargetRoted = new Quaternion[7];
   private float timer = 0f, animationDuration = .2f;
   public bool a, transitioning, BuildSucess = true;
   int evn;
   private void Start()
   {


   }
   public void SetDestroy()
   {

      for (int i = 0; i <= 6; i++)
      {
         if (TanChi[i] == null)
         {

            TanChi[i] = this.gameObject.transform.GetChild(i).gameObject;

         }
         TanChi[i].GetComponent<CheckDestroyTangram>().MasterItem = this.gameObject;

      }
      // setTanGramColor.SetDestroyTanGram();
      if (this.GetComponent<TanGramValues>().TanAction == 3)
      {
         setTanGramColor.SetBoat();

      }
   }

   public void Deeeeestroy()
   {

      build.objects[1] = this.gameObject;
      DestroyUI.SetActive(true);

      evn += desbtn[0].onClick.GetPersistentEventCount();


      if (DestroyUI.activeSelf)
      {
         if (evn == 1)
         {
            desbtn[0].onClick.RemoveAllListeners();
            desbtn[1].onClick.RemoveAllListeners();
            desbtn[2].onClick.RemoveAllListeners();
            desbtn[0].onClick.AddListener(() => Destroyyy("destroy", this.gameObject.name));//Destroy
            desbtn[1].onClick.AddListener(() => Destroyyy("recall", this.gameObject.name));//Recall
            //Move
            desbtn[2].onClick.AddListener(() => build.SelectObject(3, 0, 0, 0, 0, Int32.Parse(this.gameObject.name.Split("_")[0])));
            desbtn[2].onClick.AddListener(() => Destroy(this.gameObject));


         }
      }

   }

   public void DestroyItemMultiplayer()
   {

      build.objects[1] = this.gameObject;
      DestroyUI.SetActive(true);

      evn += desbtn[0].onClick.GetPersistentEventCount();


      if (DestroyUI.activeSelf)
      {
         if (evn == 1)
         {
            desbtn[0].onClick.RemoveAllListeners();
            desbtn[1].onClick.RemoveAllListeners();
            desbtn[2].onClick.RemoveAllListeners();

            desbtn[0].onClick.AddListener(() => hostControler.DestroyItem(ItemIndex: Int32.Parse(this.gameObject.name.Split("_")[1])));
            desbtn[0].onClick.AddListener(() => MuitiplayerDestroyyy("destroy", this.gameObject.name));//Destroy

            desbtn[1].onClick.AddListener(() => hostControler.RecallItem(ItemIndex: Int32.Parse(this.gameObject.name.Split("_")[1])));
            desbtn[1].onClick.AddListener(() => MuitiplayerDestroyyy("recall", this.gameObject.name));//Recall

            //Move
            desbtn[2].onClick.AddListener(() => build.SelectObject(action: 3, 0, 0, 0, 0, i_id: Int32.Parse(this.gameObject.name.Split("_")[0])));
            desbtn[2].onClick.AddListener(() => hostControler.MoveItem(ItemIndex: Int32.Parse(this.gameObject.name.Split("_")[1])));
            desbtn[2].onClick.AddListener(() => Destroy(this.gameObject));


         }
      }

   }


   int id, mId;
   public void Destroyyy(string action, string master)
   {

      Debug.Log(master.Split("_")[0]);
      id = Int32.Parse(master.Split("_")[0]);

      if (action == "recall")
      {
         StartCoroutine(SaveBuild(i_id: id, 0, 0, 0, 0, action: 1, 0, status: 1, "recall"));

      }
      else if (action == "destroy")
      {
         StartCoroutine(UpdataStickerValues(i_id: id, stage: "local"));

      }

      DestroyUI.SetActive(false);
      Debug.Log(DestroyUI.activeSelf);


   }


   public void MuitiplayerDestroyyy(string action, string master)
   {

      Debug.Log(master.Split("_")[0]);
      mId = Int32.Parse(master.Split("_")[0]);

      if (action == "recall")
      {
         StartCoroutine(SaveBuild(i_id: mId, 0, 0, 0, 0, action: 5, 0, status: 1, "recall"));

      }
      else if (action == "destroy")
      {
         StartCoroutine(UpdataStickerValues(i_id: mId, stage: "multiplayer"));

      }

      DestroyUI.SetActive(false);
      Debug.Log(DestroyUI.activeSelf);


   }



   [SerializeField] private string[] ObCols = { "D99BFF", "FF8E00", "FF7575", "8894FF", "2AD997", "FFC600", "FF0000" };

   IEnumerator UpdataStickerValues(int i_id, string stage)
   {
      WWWForm form = new WWWForm();

      form.AddField("i_id", i_id);
      form.AddField("u_id", PlayerPrefs.GetInt("u_id"));


      using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "AddStickerCount", form))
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
               if (stage == "local")
               {
                  StartCoroutine(SaveBuild(i_id, 0, 0, 0, 0, action: 4, tan_id: 8, status: 2, "destroy"));

               }
               else if (stage == "multiplayer")
               {
                  StartCoroutine(SaveBuild(i_id, 0, 0, 0, 0, action: 6,tan_id: 8, status: 2, "destroy"));

               }

            }
            www.Dispose();
         }
      }
   }

   IEnumerator SaveBuild(int i_id, float PosX, float PosY, float PosZ, float Roted, int action, int tan_id, int status, string buildaction)
   {
      WWWForm form = new WWWForm();
      for (int i = 0; i <= 6; i++)
      {
         form.AddField("color", ObCols[i]);

      }

      form.AddField("i_id", i_id);
      form.AddField("status", status);
      form.AddField("action", action);
      form.AddField("tan_id", tan_id);
      form.AddField("PosX", PosX.ToString());
      form.AddField("PosY", PosY.ToString());
      form.AddField("PosZ", PosZ.ToString());
      form.AddField("Roted", Roted.ToString());
      form.AddField("u_id", PlayerPrefs.GetInt("u_id"));

      using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "savebuild", form))
      {
         yield return www.SendWebRequest();

         if (www.result != UnityWebRequest.Result.Success)
         {
            Debug.LogError(www.error);
         }
         else
         {
            Debug.Log(www.downloadHandler.text);
            if (buildaction == "destroy")
            {
               StartCoroutine(DestroyAnim());

            }
            else
            {
               Destroy(TanChi[0].GetComponent<CheckDestroyTangram>().MasterItem);
               Inventorysss.CanBuild.GetComponent<Build>().BuildSucess = true;
               Inventorysss.LoadVallssss();
               // StartCoroutine(DestroyAnim()); Fix Bug
               Debug.Log("Save Build");
            }

            // StartCoroutine(DestroyAnim());
         }
         www.Dispose();
      }
   }



   IEnumerator DestroyAnim()
   {
      player.CanMove = false;
      Squre.position = TanChi[0].GetComponent<CheckDestroyTangram>().MasterItem.transform.position;
      SqureBoom.position = TanChi[0].GetComponent<CheckDestroyTangram>().MasterItem.transform.position;

      Squre.localScale = TanChi[0].GetComponent<CheckDestroyTangram>().MasterItem.transform.localScale;
      SqureBoom.localScale = TanChi[0].GetComponent<CheckDestroyTangram>().MasterItem.transform.localScale;


      for (int i = 0; i <= 6; i++)
      {
         SqurePosition[i] = Squre.transform.GetChild(i).position;
         SqureRoted[i] = Squre.transform.GetChild(i).rotation;

         SqureBoomPosition[i] = SqureBoom.transform.GetChild(i).position;
         SqureBoomRoted[i] = SqureBoom.transform.GetChild(i).rotation;

         TargetPosition[i] = TanChi[0].GetComponent<CheckDestroyTangram>().MasterItem.transform.GetChild(i).position;
         TargetRoted[i] = TanChi[0].GetComponent<CheckDestroyTangram>().MasterItem.transform.GetChild(i).rotation;


      }
      transitioning = true;
      while (transitioning)
      {
         if (transitioning)
         {
            timer += Time.deltaTime;


            float t = Mathf.Clamp01(timer / animationDuration);




            for (int i = 0; i < 7; i++)
            {
               if (!a)
               {
                  TanChi[i].transform.position = Vector3.Lerp(TanChi[i].transform.position, SqureBoomPosition[i], t);
                  TanChi[i].transform.rotation = Quaternion.Lerp(TanChi[i].transform.rotation, SqureBoomRoted[i], t);

               }
               else
               {
                  TanChi[i].transform.position = Vector3.Lerp(SqureBoomPosition[i], SqurePosition[i], t);
                  TanChi[i].transform.rotation = Quaternion.Lerp(SqureBoomRoted[i], SqureRoted[i], t);

               }


            }

            yield return null;
         }
         if (timer >= animationDuration)
         {
            if (a)
            {
               // enabled = false;
               timer = 0f;
               a = false;
               transitioning = false;
               player.CanMove = true;

               Destroy(TanChi[0].GetComponent<CheckDestroyTangram>().MasterItem);
               Inventorysss.CanBuild.GetComponent<Build>().BuildSucess = true;
               Inventorysss.LoadVallssss();
               // StartCoroutine(DestroyAnim()); Fix Bug
               Debug.Log("Save Build");
               StopCoroutine(DestroyAnim());

            }
            else
            {
               transitioning = false;
               yield return new WaitForSeconds(.4f);
               a = true;
               timer = 0f;
               transitioning = true;

            }

         }
      }



   }
}
