using System.Collections;
using System.Collections.Generic;
using Project.Networking;
using UnityEngine;

public class BirdRandom : MonoBehaviour
{
    private Vector3 targetPosition = Vector3.zero;
    private float randomX;
    private float randomZ;
    public float durationfly = 10f;
    public float durationup = 5f;
    private int loopCount = 0;
    public bool CanFly = true, CanRunSc;
    public int action = 1;
    public bool MoveAnim;
    Vector3 currentEulerAngles;
    Quaternion newLocalRotation;
    Transform AniTran;
    [HideInInspector] public Transform RefTranFrom;
    public float timer = 0f, animationDuration = .2f;
    public float actionDuration = .15f;
    bool a;
    public loadgame loadgame;
    public JoinRooms joinRooms;

    private void Start()
    {
        Vector3 newPosition = transform.position;
        newPosition.y = -2.5f;
        transform.position = newPosition;
        AniTran = RefTranFrom;
        if(loadgame.MultiPlayerStage){
            if(!joinRooms.isHost){
                CanFly = false;
            }
        }
        StartCoroutine(MoveObject());
    }

    private void FixedUpdate()
    {
        if (CanRunSc)
        {
            StartCoroutine(MoveObject());
        }
    }

    private void Update()
    {
       

            if (MoveAnim)
            {
                currentEulerAngles = RefTranFrom.localRotation.eulerAngles;

                timer += Time.deltaTime;
                if (timer >= actionDuration)
                {
                    // Reset timer
                    timer = 0f;
                    if (a)
                    {
                        action--;
                    }
                    else
                    {
                        action++;
                    }

                    // Set newLocalRotation based on action
                    if (action == 1)
                    {
                        newLocalRotation = Quaternion.Euler(currentEulerAngles.x, currentEulerAngles.y, 10);
                        a = false;

                    }
                    else if (action == 2)
                    {
                        newLocalRotation = Quaternion.Euler(currentEulerAngles.x, currentEulerAngles.y, 0);
                    }
                    else if (action == 3)
                    {
                        newLocalRotation = Quaternion.Euler(currentEulerAngles.x, currentEulerAngles.y, -10);
                        a = true;
                    }
                }


                else
                {
                    float t = Mathf.Clamp01(timer / actionDuration);
                    AniTran.localRotation = Quaternion.Slerp(AniTran.localRotation, newLocalRotation, t);
                }
            
        }
    }
    Vector3 BirdRan;
    public IEnumerator MoveObject()
    {
        while (CanFly)
        {
            MoveAnim = true;

            if (CanFly)
            {

                if (!CanFly)
                {
                    break;
                }
                loopCount = 0;
                Vector3 startPosition = transform.position;
                targetPosition = new Vector3(startPosition.x, 3.5f, startPosition.z);

                // ขึ้น
                float elapsedTime = 0f;
                while (elapsedTime < durationup && CanFly)
                {

                    if (!CanFly)
                    {
                        break;
                    }
                    if (transform == null) yield break;
                    float t = elapsedTime / durationup;
                    transform.position = Vector3.Lerp(startPosition, targetPosition, t);
                    elapsedTime += Time.deltaTime;
                    yield return null;
                }
                // MoveAnim = true;

                // เว็ต y = 60
                transform.position = targetPosition;

                LockYPosition();

                while (loopCount < 2 && CanFly)//Raddom การบิน2ครั้ง
                {
                    if (!CanFly)
                    {
                        break;
                    }
                    if (transform == null) yield break;
                    ranxz();

                    // ไปที่สุ่ม
                    Vector3 moveToRandomPosition = targetPosition;

                    Quaternion targetRotation = Quaternion.LookRotation(moveToRandomPosition - transform.position); // Calculate target rotation
                    elapsedTime = 0f;
                    startPosition = transform.position;
                    BirdRan = new Vector3(moveToRandomPosition.x, Random.Range(1f, 4), moveToRandomPosition.z);

                    while (elapsedTime < durationfly && CanFly)
                    {

                        if (!CanFly)
                        {
                            break;
                        }
                        float t = elapsedTime / durationfly;
                        transform.position = Vector3.Lerp(startPosition, BirdRan, t);
                        // transform.position = Vector3.Lerp(BirdRan, moveToRandomPosition, t);
                        transform.rotation = targetRotation; // Interpolate rotation
                        elapsedTime += Time.deltaTime;
                        yield return null;
                    }

                    loopCount++;
                }


                Vector3 moveBackTo8 = new Vector3(startPosition.x, -2.5f, startPosition.z);
                elapsedTime = 0f;
                Quaternion targetRotations = Quaternion.identity; // Initialize target rotation

                while (elapsedTime < durationfly && CanFly)
                {

                    if (!CanFly)
                    {
                        break;
                    }
                    if (transform == null) yield break;
                    float t = elapsedTime / durationfly;
                    transform.position = Vector3.Lerp(targetPosition, moveBackTo8, t);
                 
                    if (targetRotations == Quaternion.identity) // Check if target rotation has not been set
                    {
                        // Calculate target rotation only once
                        targetRotations = Quaternion.LookRotation(moveBackTo8 - transform.position);
                        Debug.Log("tar");
                    }

                    transform.rotation = targetRotations; // Set rotation
                    elapsedTime += Time.deltaTime;
                    yield return null;
                }

                // Reset targetRotations to Quaternion.identity
                targetRotations = Quaternion.identity;
                Debug.Log("finish fly");

                //transform.position = startPosition;

                // รอแปป
            }
            else
            {
                yield return new WaitForSeconds(3f);
            }

        }
    }

    private void LockYPosition()
    {
        Vector3 lockedPosition = transform.position;
        lockedPosition.y = targetPosition.y;
        transform.position = lockedPosition;
    }

    private void ranxz()
    {
        randomX = Random.Range(240f, 4.7f);
        randomZ = Random.Range(6.4f, -220f);
        targetPosition = new Vector3(randomX, 3.5f, randomZ);
    }

}
