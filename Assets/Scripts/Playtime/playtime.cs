using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// using UnityEditor;
using UnityEngine.Networking;

public class playtime : MonoBehaviour
{
    [ReadOnly] public int playtimes;
    private int seconds, minutes, hour, days;

    private void Start()
    {

        if (PlayerPrefs.GetString("playtime") != "")
        {
            playtimes = Int32.Parse(PlayerPrefs.GetString("playtime").Split("_")[4]);

        }
        else
        {
            playtimes = 0;

        }
        StartCoroutine(Playtimer());
    }
    public void ResetTime()
    {
        PlayerPrefs.SetString("playtime", "0_0_0_0_0");
        playtimes = 0;

    }

    string timefomat;

    IEnumerator Playtimer()
    {

        while (true)
        {
            yield return new WaitForSeconds(1);
            playtimes++;
            seconds = playtimes % 60;
            minutes = (playtimes / 60) % 60;
            hour = (playtimes / 3600) % 24;
            days = (playtimes / 86400) % 365;
            timefomat = seconds.ToString() + "_" + minutes.ToString() + "_" + hour.ToString() + "_" + days.ToString() + "_" + playtimes.ToString();
            PlayerPrefs.SetString("playtime", timefomat);
            // Debug.Log(PlayerPrefs.GetString("playtime"));
            // Debug.Log("Sec:" + seconds.ToString() + " Min:" + minutes.ToString() + " Hour:" + hour.ToString() + " Day:" + days.ToString());
        }
    }

    IEnumerator UserTimer()
    {
        WWWForm form = new WWWForm();
        form.AddField("u_id", PlayerPrefs.GetInt("u_id"));

        using (UnityWebRequest www = UnityWebRequest.Post("https://www.my-server.com/myapi", form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                Debug.Log("Form upload complete!");
            }
        }
    }
}


// [CustomEditor(typeof(playtime))]
// public class playtimeEditor : Editor
// {
//     public override void OnInspectorGUI()
//     {
//         DrawDefaultInspector();
//         playtime pt = (playtime)target;
//         GUILayout.Label("Time: " + PlayerPrefs.GetString("playtime"));
        
//         // if (GUILayout.Button("ResetTime"))
//         // {
//         //     pt.ResetTime();
//         // }
//     }

// }