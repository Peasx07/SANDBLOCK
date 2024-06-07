using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System;


namespace CheckServer
{


    public class CheckServerManager : MonoBehaviour
    {
        // ConnServer connServer = new ConnServer();

        public IEnumerator ServerCheck(Action<bool> callback)
        {


            // Send HTTP request
            using (UnityWebRequest www = UnityWebRequest.Get(ConnServer.host + "checkserver"))
            {
                yield return www.SendWebRequest();

                if (www.result != UnityWebRequest.Result.Success)
                {
                    callback?.Invoke(false);
                    Debug.LogError(www.error);

                     www.Dispose(); 


                }
                else
                {
                    Debug.Log(www.downloadHandler.text);

                    if (www.downloadHandler.text == "1")
                    {
                        callback?.Invoke(true);

                    }
                    else
                    {
                        callback?.Invoke(false);

                    }
                }
                www.Dispose(); 
            }

        }

        public IEnumerator UserCheck(Action<bool> callback)
        {
            
            WWWForm form = new WWWForm();
            form.AddField("u_id", PlayerPrefs.GetInt("u_id"));
            // Send HTTP request
            using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "checkuser", form))
            {
                yield return www.SendWebRequest();

                if (www.result != UnityWebRequest.Result.Success)
                {
                    callback?.Invoke(false);


                }
                else
                {
                    Debug.Log(www.downloadHandler.text);

                    if (www.downloadHandler.text == "1")
                    {
                        callback?.Invoke(true);

                    }
                    else
                    {
                        callback?.Invoke(false);

                    }
                     www.Dispose(); 
                }
            }

        }


    }




}
