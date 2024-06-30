using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UsernameControler : MonoBehaviour
{
    
    void Update()
    {
        
        this.transform.localRotation =  Quaternion.Euler(0, -(this.transform.parent.localEulerAngles.y + 90), 0);
    }
}
