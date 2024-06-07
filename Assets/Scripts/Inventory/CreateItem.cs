using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System;

namespace CreateItem
{
    public class CraftItem : MonoBehaviour
    {
        
        // CheckItemSlot checkItemSlot = new CheckItemSlot();
        private string[] Colors = { "#E2B83C", "#2A8CDF", "#D64C35", "#289C59", "#E258D9", "#E2983E", "#D64C35" };




        public IEnumerator CraftingCoroutine(Action<bool> callback)
        {
            Debug.Log("Crafting started");

            // Simulate crafting process
            yield return new WaitForSeconds(2);

            Debug.Log("Crafting completed");

            // Add item to inventory or perform other actions

            // Invoke the callback with a value indicating success
            callback?.Invoke(true);
        }


        // public void InsertSqure()
        // {
        //     StartCoroutine(Insertss(8, 2, 0f, 0f, 0f));

        // }
        public IEnumerator Insertss(int tan_id, int i_status, float WorldPosX, float WorldPosY,float WorldPosZ, float WorldRoted, Action<bool> callback)
        {


            WWWForm form = new WWWForm();
            form.AddField("u_id", PlayerPrefs.GetInt("u_id"));
            form.AddField("tan_id", tan_id);
            form.AddField("i_status", i_status);
            form.AddField("WorldPosX", WorldPosX.ToString());
            form.AddField("WorldPosY", WorldPosX.ToString());
            form.AddField("WorldPosZ", WorldPosZ.ToString());
            form.AddField("WorldRoted", WorldRoted.ToString());
            form.AddField("ColBig1", Colors[0]);
            form.AddField("ColBig2", Colors[1]);
            form.AddField("ColMed", Colors[2]);
            form.AddField("ColSmall1", Colors[3]);
            form.AddField("ColSmall2", Colors[4]);
            form.AddField("ColTrep", Colors[5]);
            form.AddField("ColSqure", Colors[6]);

            // Send HTTP request
            using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "insertitem", form))
            {
                yield return www.SendWebRequest();

                if (www.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError(www.error);
                }
                else
                {
                    Debug.Log(www.downloadHandler.text);

                    if (www.downloadHandler.text == "1")
                    {
                        callback?.Invoke(true);
                     
                    }
                     www.Dispose(); 
                }
            }

        }
    }

    public class Blueprint : MonoBehaviour
    {
        public GameObject Item;
    }
}
