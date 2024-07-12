using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace PlaySound
{


    public class AudioControl : MonoBehaviour
    {
        public static AudioSource Audio_Btn;
        public static void InitAudio(AudioSource audioSource){
            Audio_Btn = audioSource;
        }
        public static void BtnHover()
        {
            Audio_Btn.Play();
            
        }

    }
}
