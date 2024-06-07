using UnityEngine;
using TMPro;
public class LoadUID : MonoBehaviour
{
  
    void Start()
    {
        this.GetComponent<TMP_Text>().text = "UID: " + PlayerPrefs.GetInt("u_id");
    }

   
}
