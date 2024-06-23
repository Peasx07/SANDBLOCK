using System.Collections;
using System.Collections.Generic;
using Project.Networking;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private float speed = 4;
    [Header("Class References")]
    [SerializeField] NetworkIdentity networkIdentity;


    void Update()
    {
        if (networkIdentity.IsControl())
        {
            checkMove();
        }
    }
    private void Start()
    {
        transform.localPosition = new Vector3(0, -20, 0);

    }
    float hor;
    float ver;
    float topp;

    private void checkMove()
    {
        if (Input.GetKey(KeyCode.A))
        {
            hor += speed;
        }
        if (Input.GetKey(KeyCode.W))
        {
            ver += speed;
        }
        if (Input.GetKey(KeyCode.S))
        {
            ver -= speed;
        }
        if (Input.GetKey(KeyCode.D))
        {
            hor -= speed;
        }
        if (Input.GetKey(KeyCode.Space))
        {
            topp += speed;
        }
        if (Input.GetKey(KeyCode.LeftShift))
        {
            topp -= speed;
        }
        transform.position += new Vector3(hor, topp, ver) * Time.deltaTime;
        hor = 0;
        ver = 0;
        topp = 0;
    }
}
