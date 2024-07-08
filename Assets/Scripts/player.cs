using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class player : MonoBehaviour
{

    Transform trn;
    Rigidbody plrig;
    [SerializeField] private Transform camtrn;

    [SerializeField] private Animator PlayersAnim;
    [SerializeField] private GameObject CtaftTanGram2D;
    public AudioSource PlayerAudio;
    public DriveBoat DriveBoatSc;
    public string PlayerHitTag;

    public float speedX = 2;
    public float speedY = 1;
    public bool isHitting = false;
    public bool isCraft = false;
    public bool CanMove = true;
    public bool CanHit = true;
    public bool CanSleep = true;
    public bool DriveBoat = false;
    public bool CanDrive = true;
    public bool MoveMultiplayer = false;
    private void Awake()
    {
        NativeLeakDetection.Mode = NativeLeakDetectionMode.EnabledWithStackTrace;
    }
    void Start()
    {
        CanMove = true;
        trn = GetComponent<Transform>();
        plrig = GetComponent<Rigidbody>();
    }




    float mouseVerticalAxis;
    public float X = 18, Y = 15, Z = .9f;
    void Update()
    {
        if (!MoveMultiplayer)
        {


            bool isMoving = false;
            mouseVerticalAxis = Input.GetAxis("Mouse ScrollWheel");


            if (mouseVerticalAxis > 0)
            {

                if (X > 18 && Y > 15)
                {
                    X -= 5.7f;
                    Y -= 3.6f;

                }
            }
            // Check if mouse moved down
            else if (mouseVerticalAxis < 0)
            {

                if (X < 42 && Y < 32)
                {
                    X += 5.7f;
                    Y += 3.6f;

                }
            }
            camtrn.position = new Vector3(trn.position.x + X, trn.position.y + Y, trn.position.z - Z);

            if (!isHitting && CanMove && !DriveBoat)
            {


                if (Input.GetKey(KeyCode.W))
                {
                    isMoving = true;
                    trn.rotation = Quaternion.Euler(0, 0f, 0);
                    trn.Translate(-speedX * Time.deltaTime, 0, 0);
                }
                else if (Input.GetKey(KeyCode.A))
                {
                    isMoving = true;
                    trn.rotation = Quaternion.Euler(0, 270, 0);
                    trn.Translate(-speedX * Time.deltaTime, 0, 0);
                }
                else if (Input.GetKey(KeyCode.D))
                {
                    isMoving = true;
                    trn.rotation = Quaternion.Euler(0, 90, 0);
                    trn.Translate(-speedX * Time.deltaTime, 0, 0);
                }
                else if (Input.GetKey(KeyCode.S))
                {
                    isMoving = true;
                    trn.rotation = Quaternion.Euler(0, 180, 0);
                    trn.Translate(-speedX * Time.deltaTime, 0, 0);
                }
            }
            if (Input.GetKey(KeyCode.LeftShift))
            {
                if (DriveBoat)
                {
                    // CanDrive = false;
                    DriveBoatSc.Drive = false;
                    DriveBoat = false;
                    GetComponent<NavMeshAgent>().enabled = true;
                    GetComponent<Rigidbody>().useGravity = true;
                    GetComponent<Rigidbody>().isKinematic = false;
                    trn.localPosition = new Vector3(228.8f, -5.9f, -103.2f);

                    Debug.Log("Goo");
                }
            }
            if (isMoving && !DriveBoat)
            {


                PlayersAnim.Play("walk");
                PlayerAudio.Play(0);
                // speedX = 10;
            }
            else
            {
                if (!isHitting)
                {
                    if (!isCraft)
                    {
                        PlayersAnim.Play("idle");

                    }
                }
                if (isCraft)
                {
                    // Debug.Log("Craftss");
                    // PlayersAnim.Play("craft");

                }
            }

            if (Input.GetMouseButtonDown(1) && !isHitting)
            {
                if (CanHit && !CtaftTanGram2D.activeSelf)
                {


                    PlayersAnim.Play("hit");
                    isHitting = true;

                    Invoke("EndHitAnimation", 1);
                }
            }

            if (CanDrive)
            {
                if (DriveBoat)
                {
                    GetComponent<NavMeshAgent>().enabled = false;
                    GetComponent<Rigidbody>().useGravity = false;
                    GetComponent<Rigidbody>().isKinematic = true;
                    // Boat.transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y - 2, transform.localPosition.z);
                    // Boat.transform.localRotation = transform.localRotation;
                }
            }
        }
    }

    void EndHitAnimation()
    {
        isHitting = false;
        PlayerAudio.Stop();

        PlayersAnim.Play("idle");
    }
    private void OnCollisionStay(Collision other)
    {
        PlayerHitTag = other.gameObject.tag;
        // Debug.Log(PlayerHitTag);

        if (other.gameObject.CompareTag("ground"))
        {
            plrig.constraints = RigidbodyConstraints.FreezeAll;
        }
        else
        {
            plrig.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;

        }
        // Debug.Log(other.gameObject.tag);
    }
}
