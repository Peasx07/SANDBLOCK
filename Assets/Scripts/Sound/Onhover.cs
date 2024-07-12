using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using PlaySound;

public class Onhover : MonoBehaviour
{
    public AudioSource BtnSound;
    private void Awake() {
        AudioControl.InitAudio(BtnSound);
    }
    public void OnClickSound()
    {
        
        AudioControl.BtnHover();
    }
}
