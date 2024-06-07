using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;
using TMPro;
public class Setting : MonoBehaviour
{

    [SerializeField] private player player;
    [SerializeField] private TMP_Text Warn;
    [SerializeField] private TMP_InputField ConPass;
    public void SettingUIOpen()
    {
        player.CanMove = false;
    }
    public void SettingUIClose()
    {
        player.CanMove = true;
    }
    public void Logout()
    {
        PlayerPrefs.SetInt("u_id", 0);
        SceneManager.LoadScene("start");
    }
    public void Home()
    {

        SceneManager.LoadScene("start");
    }
    public void Deleat()
    {
        if (PlayerPrefs.GetInt("u_id") != 0)
        {
            if (ConPass.text != null && ConPass.text != "")
            {
                StartCoroutine(DeleatUser());

            }
            else
            {
                Warn.text = "Can't Null";
            }

        }
    }



    IEnumerator DeleatUser()
    {
        WWWForm form = new WWWForm();
        form.AddField("u_id", PlayerPrefs.GetInt("u_id"));
        form.AddField("password", ConPass.text);


        using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "deleatuser", form))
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
                    PlayerPrefs.SetInt("u_id", 0);
                    SceneManager.LoadScene("start");
                    www.Dispose();
                }
                else if (www.downloadHandler.text == "2")
                {
                    Warn.text = "Wrong Password";
                }
                else if (www.downloadHandler.text == "3")
                {
                    Warn.text = "Server Error";

                }

            }
        }
    }
}
