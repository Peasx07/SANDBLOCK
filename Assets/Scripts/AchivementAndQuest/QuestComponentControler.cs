using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class QuestComponentControler : MonoBehaviour
{

    [SerializeField] private int QuestIndex;

    public TMP_Text QuestInfo, QuestRequrement;
    public GameObject CompleatIcon;

    [ReadOnly] public bool QuestSuccess;
    [ReadOnly] public int QuestNow, QuestEnd;
    public string TypeOfQuest;
     public string QuestName, PlayerPrefsQuestName;


    public void SetValueQuset()
    {
        PlayerPrefs.SetString("Quename" + QuestIndex, QuestName);
        PlayerPrefs.SetString("Quepf" + QuestIndex, PlayerPrefsQuestName);
        PlayerPrefs.SetInt("Queend" + QuestIndex, QuestEnd);
    }
    private void Start() {
        QuestName = PlayerPrefs.GetString("Quename" + QuestIndex);
        PlayerPrefsQuestName = PlayerPrefs.GetString("Quepf" + QuestIndex);
        QuestEnd = PlayerPrefs.GetInt("Queend" + QuestIndex);
    }

    public void UpdateQuest()
    {
        QuestInfo.text = QuestName;
        QuestRequrement.text = QuestNow + "/" + QuestEnd;
        if (QuestSuccess)
        {
            QuestRequrement.text = "compleated";
            CompleatIcon.SetActive(true);
        }
        else
        {
            QuestRequrement.text = QuestNow + "/" + QuestEnd;
            CompleatIcon.SetActive(false);

        }
    }
    private void FixedUpdate()
    {
        UpdateQuest();
        if (PlayerPrefs.HasKey(PlayerPrefsQuestName))
        {
            QuestNow = PlayerPrefs.GetInt(PlayerPrefsQuestName);
            Debug.Log(PlayerPrefs.GetInt(PlayerPrefsQuestName));
        }
        if (QuestNow >= QuestEnd)
        {
            QuestSuccess = true;
        }
        else
        {
            QuestSuccess = false;
        }
    }
}
