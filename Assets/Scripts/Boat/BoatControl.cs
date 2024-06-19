using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoatControl : MonoBehaviour
{
    public GameObject Player;
    public bool Drive;
    public float BoatSpeedX = 15;
    Transform trn;
    [SerializeField] private bool isMoving;

    // public bool CanDrive;
    public GameObject PointBox;
    [SerializeField] private Vector3 playerDistanceFromBoatEnd = new Vector3(0, 5.77f, -10.39f);
    // Start is called before the first frame update
    void Start()
    {
        trn = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Player.GetComponent<player>().DriveBoat)
        {
            HandleBoatMovement();
            
            UpdatePlayerPositionAndRotation();
        }
        // else
        // {
        //     Drive = false;
        // }
    }
    void HandleBoatMovement()
    {
            Player.transform.rotation = Quaternion.Euler(0, 90, 0);

        if (Drive)
        {
                Debug.Log("Move");

            if (Input.GetKey(KeyCode.W))
            {
                Debug.Log("Move");
                isMoving = true;
                trn.rotation = Quaternion.Euler(0, 0f, 0);
                trn.Translate(-BoatSpeedX * Time.deltaTime, 0, 0);

            }
            else if (Input.GetKey(KeyCode.D))
            {
                isMoving = true;
                trn.rotation = Quaternion.Euler(0, 270, 0);
                trn.Translate(BoatSpeedX * Time.deltaTime, 0, 0);
            }
            else if (Input.GetKey(KeyCode.A))
            {
                isMoving = true;
                trn.rotation = Quaternion.Euler(0, 270, 0);
                trn.Translate(-BoatSpeedX * Time.deltaTime, 0, 0);
            }
            else if (Input.GetKey(KeyCode.S))
            {

                isMoving = true;
                trn.rotation = Quaternion.Euler(0, 180, 0);
                trn.Translate(-BoatSpeedX * Time.deltaTime, 0, 0);
            }
        }
    }



    void UpdatePlayerPositionAndRotation()
    {
        // Calculate the offset from the boat's end
        Vector3 playerOffset = transform.forward * playerDistanceFromBoatEnd.x + transform.up * playerDistanceFromBoatEnd.y + transform.right * playerDistanceFromBoatEnd.z;

        // Set the player's position at the end of the boat
        Player.transform.position = transform.position + playerOffset;

        // Match the player's rotation to the boat's rotation
        
        if (Input.GetKey(KeyCode.D))
        {
            Player.transform.rotation = Quaternion.Euler(0, 90, 0);

        }
        else
        {
            Player.transform.rotation = transform.rotation;

        }
    }


    // public void Setup()
    // {
    //     if (!Drive)
    //     {


    //         Player.transform.position = PointBox.transform.position;
    //         Player.transform.parent = PointBox.transform;
    //         Debug.Log("Setup");
    //     }
    // }
}
