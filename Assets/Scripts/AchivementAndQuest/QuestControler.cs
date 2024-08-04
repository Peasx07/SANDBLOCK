using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class QuestControler : MonoBehaviour
{

    [SerializeField] private QuestComponentControler[] QeCompoControl;
    [SerializeField] private string[] Questname, QuestPlayerPrefs;
    [SerializeField] private int[] QuestMaxStart;
    [SerializeField] private int[] QuestMaxEnd;


    private void Start()
    {
        CheckQuestDaily();
    }

       void CheckQuestDaily()
    {
        bool reset = false;
        if (PlayerPrefs.HasKey("SavedDateTime1day"))
        {
            string savedDateTimeString = PlayerPrefs.GetString("SavedDateTime1day");

            DateTime savedDateTime = DateTime.Parse(savedDateTimeString);
            DateTime currentDateTime = DateTime.Now;

            if (savedDateTime < currentDateTime)
            {
                reset = true;
            }
        }
        else
        {
            reset = true;
        }
        if (reset)
        {
            DateTime nextday = DateTime.Now.AddDays(1);
            string dateTimeString = nextday.ToString("o"); // "o" stands for round-trip date/time pattern
            PlayerPrefs.SetString("SavedDateTime1day", dateTimeString);
            reset = false;
            Debug.Log("Reset Daily");
            CreateDailyQuset();
        }


    }

    void CreateDailyQuset()
    {
        foreach (string Pf in QuestPlayerPrefs)
        {
            PlayerPrefs.SetInt(Pf, 0);
        }
        for (int i = 0; i < QeCompoControl.Length; i++)
        {
            int ran = UnityEngine.Random.Range(0, Questname.Length);
            if (QeCompoControl[i].TypeOfQuest == "daily")
            {
                QeCompoControl[i].QuestName = Questname[ran];
                QeCompoControl[i].PlayerPrefsQuestName = QuestPlayerPrefs[ran];
                QeCompoControl[i].QuestEnd = UnityEngine.Random.Range(QuestMaxStart[ran], QuestMaxEnd[ran]);
                QeCompoControl[i].QuestSuccess = false;
                QeCompoControl[i].SetValueQuset();

            }
        }
    }


}
