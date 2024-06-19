using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DriveBoat : MonoBehaviour
{
    public float speed = 10f;
    public float turnSpeed = 5f;
    public bool Drive;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Drive)
        {

            float moveForward = Input.GetAxis("Vertical") * speed * Time.deltaTime;
            float turn = Input.GetAxis("Horizontal") * turnSpeed * Time.deltaTime;

            // Move the boat forward or backward
            transform.Translate(Vector3.forward * moveForward);

            // Rotate the boat
            transform.Rotate(Vector3.up * turn);
        }
    }
}
