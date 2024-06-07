using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using CheckServer;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject WarnUI;
    [SerializeField] private TMP_Text WarnText;
    CheckServerManager checkServerManager = new CheckServerManager();
    bool Conn;
    private void Awake()
    {
        StartCoroutine(checkServerManager.ServerCheck(ServerCallBack));
    }

    public void ServerCheck()
    {
        StartCoroutine(checkServerManager.ServerCheck(ServerCallBack));

    }

    private void ServerCallBack(bool success)
    {
        Conn = success;
        if (!success)
        {
            WarnText.text = "Can't Connect To Server";
            WarnUI.SetActive(true);
        }
        else
        {
            WarnUI.SetActive(false);

        }
    }
    public void PlayGame()
    {
        if (Conn)
        {


            if (PlayerPrefs.GetInt("u_id") != 0)
            {
                SceneManager.LoadScene("craft");
            }
            else
            {
                SceneManager.LoadScene("account");
            }
        }
    }

    public void Exit()
    {
        Application.Quit();
    }
}
