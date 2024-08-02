using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class playtime : MonoBehaviour
{
    public int playtimes;
    private int seconds, minutes, hour, days;

    private void Start()
    {
        StartCoroutine(Playtimer());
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
            Debug.Log(PlayerPrefs.GetString("playtime"));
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
