using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using CheckServer;
using UnityEngine.SceneManagement;
using Unity.Mathematics;
using System;
using PlaySound;

public class UserValue
{
    public int u_id;
    public string role;
}

public class Account : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernamelog, usernamereg;
    [SerializeField] private TMP_InputField passwordlog, passwordreg, passwordregcon;
    [SerializeField] private TMP_Text warntext;
    [SerializeField] private GameObject WarnLogin, WarnRegister, LoginCompo, PlayCompo;

    UserValue userValue;
    CheckServerManager checkServerManager = new CheckServerManager();

    private void Start()
    {
        ServerCheck();
        if (PlayerPrefs.GetInt("u_id") != 0)
        {
            
            PlayCompo.SetActive(true);
        }
        else
        {
            PlayCompo.SetActive(false);
            LoginCompo.SetActive(true);


        }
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
        StartCoroutine(Loginss());

    }
    public void Register()
    {
        StartCoroutine(Resgis());

    }



    IEnumerator Loginss()
    {
        warntext.color = Color.red;
        warntext.text = "";

        if (!string.IsNullOrEmpty(usernamelog.text) && !string.IsNullOrEmpty(passwordlog.text))
        {

            WWWForm form = new WWWForm();


            form.AddField("username", usernamelog.text);
            form.AddField("password", passwordlog.text);


            // Send HTTP request
            using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "login", form))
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
                    else if (res == "2")
                    {
                        WarnLogin.SetActive(true);
                    }
                    else
                    {
                        userValue = JsonUtility.FromJson<UserValue>(res);
                        PlayerPrefs.SetInt("u_id", userValue.u_id);
                        PlayerPrefs.SetString("role", userValue.role);
                        PlayerPrefs.SetString("username", usernamelog.text);
                        SceneManager.LoadScene("craft");
                        www.Dispose();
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
    IEnumerator Resgis()
    {
        warntext.color = Color.red;
        warntext.text = "";

        if (!string.IsNullOrEmpty(usernamereg.text) && !string.IsNullOrEmpty(passwordreg.text))
        {
            if (passwordreg.text == passwordregcon.text)
            {



                WWWForm form = new WWWForm();


                form.AddField("username", usernamereg.text);
                form.AddField("password", passwordreg.text);


                // Send HTTP request
                using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "register", form))
                {
                    yield return www.SendWebRequest();

                    if (www.result != UnityWebRequest.Result.Success)
                    {
                        Debug.LogError(www.error);
                    }
                    else
                    {
                        string res = www.downloadHandler.text;
                        Debug.Log(res.Split('"').Length);
                        if (res == "0")
                        {
                            warntext.text = "Server Error";
                        }
                        else if (res.Split('"').Length > 1)
                        {
                            if (res.Split('"')[1] == "usal")
                            {
                                warntext.text = "This Username Already Used";

                            }
                        }
                        else
                        {
                            PlayerPrefs.SetInt("u_id", Int32.Parse(res.ToString()));

                            StartCoroutine(NewPlayer());



                        }





                    }
                }
            }
            else
            {
                warntext.text = "Password Don't Match";
                yield return new WaitForSeconds(2);
                warntext.text = "";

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
                    WarnRegister.SetActive(true);

                    yield return new WaitForSeconds(2);
                    // SceneManager.LoadScene("craft");
                    www.Dispose();
                }


            }
        }



    }
}
