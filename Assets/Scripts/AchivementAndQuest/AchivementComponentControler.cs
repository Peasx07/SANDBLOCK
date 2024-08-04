using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchivementComponentControler : MonoBehaviour
{
    public bool isDo;
    [SerializeField] public GameObject SuccessIcon;
    [SerializeField] public Image AchivementBtn;
    [SerializeField] public TMP_Text InFoText;
    [SerializeField]public string Success_Text, UNSuccess_Text;
    public int AchivementID;
    Color col;
    
    private void Start() {
        SetAchivement();
    }

    public void SetAchivement()
    {
        if (isDo)
        {
            SuccessIcon.SetActive(true);
            col = new Color(255, 255, 255, 0);
            AchivementBtn.color = col;
            InFoText.text = Success_Text;
        }
        else
        {
            SuccessIcon.SetActive(false);
            col = new Color(255, 255, 255, 255);
            AchivementBtn.color = col;
            InFoText.text = UNSuccess_Text;

        }
    }

  
}
