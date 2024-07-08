using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConnServer : MonoBehaviour
{

   [ReadOnly]
    private string hostInstance = "http://app.sa.ac.th:3000/";

    public static string host;

    private void Awake()
    {
        host = hostInstance;
    }

    private void OnValidate()
    {
        host = hostInstance;
    }
}
