using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using CheckServer;
using UnityEngine.SceneManagement;

public class UserValue
{
    public int u_id;
    public string role;
}

public class Account : MonoBehaviour
{
    [SerializeField] private TMP_InputField username;
    [SerializeField] private TMP_InputField password;
    [SerializeField] private TMP_Text warntext;
   
    UserValue userValue;
    CheckServerManager checkServerManager = new CheckServerManager();

    private void Awake()
    {
        ServerCheck();
    }
    public void ServerCheck()
    {
        StartCoroutine(checkServerManager.ServerCheck(ServerCallBack));

    }

    private void ServerCallBack(bool success)
    {
        if (!success)
        {
            SceneManager.LoadScene("start");
        }
    }
    public void Login()
    {
        StartCoroutine(AccountManager("login", 1));

    }
    public void Register()
    {
        StartCoroutine(AccountManager("register", 1));

    }



    IEnumerator AccountManager(string destination, int action)
    {
        warntext.color = Color.red;
        warntext.text = "";

        if (!string.IsNullOrEmpty(username.text) && !string.IsNullOrEmpty(password.text))
        {

            WWWForm form = new WWWForm();


            form.AddField("username", username.text);
            form.AddField("password", password.text);


            // Send HTTP request
            using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + destination, form))
            {
                yield return www.SendWebRequest();

                if (www.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError(www.error);
                }
                else
                {
                    string res = www.downloadHandler.text;

                    if (res == "0")
                    {
                        warntext.text = "Server Error";
                    }
                    else
                    {
                        if (destination == "login")
                        {
                            if (res == "2")
                            {
                                warntext.color = Color.red;

                                warntext.text = "Wrong Username Or Password";
                            }
                            else
                            {
                                userValue = JsonUtility.FromJson<UserValue>(res);
                                PlayerPrefs.SetInt("u_id", userValue.u_id);
                                PlayerPrefs.SetString("role", userValue.role);
                                if (action == 1)
                                {

                                    SceneManager.LoadScene("craft");
                                     www.Dispose(); 
                                }
                                else
                                {
                                    StartCoroutine(NewPlayer());
                                }

                            }
                        }
                        else if (destination == "register")
                        {
                            if (res == "2")
                            {
                                warntext.text = "This Username Already Used";
                            }
                            else
                            {
                                StartCoroutine(AccountManager("login", 2));
                                warntext.color = Color.green;
                                warntext.text = "Create Account Success";

                            }
                        }
                    }




                }
            }
        }
        else
        {
            warntext.text = "Can't Null";
            yield return new WaitForSeconds(2);
            warntext.text = "";

        }

    }



    IEnumerator NewPlayer()
    {

        Debug.Log("NewPlayer");

        WWWForm form = new WWWForm();


        form.AddField("u_id", PlayerPrefs.GetInt("u_id"));


        // Send HTTP request
        using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "newplayer", form))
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
                    yield return new WaitForSeconds(2);
                    SceneManager.LoadScene("craft");
                     www.Dispose(); 
                }


            }
        }



    }
}
