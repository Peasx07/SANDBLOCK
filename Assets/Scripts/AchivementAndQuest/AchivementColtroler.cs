using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

[System.Serializable]
public class am_idValue
{
    public int[] am_id;
}


public class AchivementColtroler : MonoBehaviour
{

    [SerializeField] private AchivementComponentControler[] AmCompoControl;
    am_idValue AmValue;
    [ReadOnly] public int[] am_id;
    void Start()
    {
        StartCoroutine(CheckAchivement());
    }
    public void CheckAchivementSSSS()
    {
        StartCoroutine(CheckAchivement());
    }
    IEnumerator CheckAchivement()
    {
        WWWForm form = new WWWForm();
        form.AddField("u_id", PlayerPrefs.GetInt("u_id"));


        UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "loaduserachivement", form);
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.Log(www.error);
        }
        else
        {
            AmValue = JsonUtility.FromJson<am_idValue>(www.downloadHandler.text);
            am_id = AmValue.am_id;
            Debug.Log(www.downloadHandler.text);
            for (int n = 0; n < AmCompoControl.Length; n++)
            {
                AmCompoControl[n].isDo = false;
                AmCompoControl[n].SetAchivement();

            }
            for (int i = 0; i < AmValue.am_id.Length; i++)
            {
                for (int n = 0; n < AmCompoControl.Length; n++)
                {
                    if (AmCompoControl[n].AchivementID == AmValue.am_id[i])
                    {
                        AmCompoControl[n].isDo = true;
                        AmCompoControl[n].SetAchivement();
                    }
                    continue;
                }
                // Debug.Log(AmValue.am_id[i]);
            }
            www.Dispose();

        }
    }

    public void SetUserAchivement(int am_id)
    {
        // StartCoroutine(SetAchivement(am_id: am_id));
        for(int i = 0; i < AmCompoControl.Length; i++){
            if(AmCompoControl[i].AchivementID == am_id){
                if(!AmCompoControl[i].isDo){
                    StartCoroutine(SetAchivement(am_id));
                }else{
                    break;
                }
            }
        }
        Debug.Log(am_id);
    }

    IEnumerator SetAchivement(int am_id)
    {
        WWWForm form = new WWWForm();
        form.AddField("u_id", PlayerPrefs.GetInt("u_id"));
        form.AddField("am_id", am_id);

        UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "setuserachivement", form);
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.Log(www.error);
        }
        else
        {
            Debug.Log("OK");
        }
        www.Dispose();
    }
}
