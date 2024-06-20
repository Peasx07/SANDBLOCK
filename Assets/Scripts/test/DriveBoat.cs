using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DriveBoat : MonoBehaviour
{
    public float speed = 10f;
    public float turnSpeed = 30f;
    public bool Drive;
    public GameObject player;
    SetTanGramColor setTanGramColor;

    private Rigidbody rb;

    void Start()
    {
        setTanGramColor = this.GetComponent<SetTanGramColor>();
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
            SetPlayerPos();

        }
    }
    void SetPlayerPos(){
        if(Drive){
            player.transform.position = setTanGramColor.BoatRef.transform.position;
            // player.transform.localRotation = Quaternion.Euler(player.transform.localRotation.x, this.transform.localRotation.y , player.transform.localRotation.z);
            // player.transform.rotation = Quaternion.Euler(setTanGramColor.BoatRef.transform.rotation.x, setTanGramColor.BoatRef.transform.rotation.y, setTanGramColor.BoatRef.transform.rotation.z);

            player.transform.rotation = setTanGramColor.BoatRef.transform.rotation * Quaternion.Euler(0 , 270, 0);
        }
    }
}
