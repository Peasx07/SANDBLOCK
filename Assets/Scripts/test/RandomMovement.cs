using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI; //important
using AnimalAnimation;
using Project.Networking;

//if you use this code you are contractually obligated to like the YT video
public class RandomMovement : MonoBehaviour //don't forget to change the script name if you haven't
{
    public NavMeshAgent agent;
    public float range; //radius of sphere
    AnimalAnim animalAnim = new AnimalAnim();
    public int action = 1;
    public bool MoveAnim;
    Vector3 currentEulerAngles;
    Quaternion newLocalRotation;
    Transform AniTran;
    public float timer = 0f, animationDuration = .2f;
    public float actionDuration = .15f;
    [HideInInspector] public Transform RefTransFrom;
    bool a;
    public bool CanMove;
    public loadgame loadgame;
    public JoinRooms joinRooms;




    //public Transform centrePoint; //centre of the area the agent wants to move around in
    //instead of centrePoint you can set it as the transform of the agent if you don't care about a specific area

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        AniTran = RefTransFrom;
        if (loadgame.MultiPlayerStage)
        {
            if (!joinRooms.isHost)
            {
                CanMove = false;
            }
        }
    }

    void Update()
    {
        if (CanMove)
        {


            if (agent.remainingDistance <= agent.stoppingDistance) //done with path
            {
                Vector3 point;
                if (RandomPoint(transform.position, range, out point)) //pass in our centre point and radius of area
                {
                    agent.SetDestination(point);
                }
            }

        }

        if (MoveAnim)
        {

            currentEulerAngles = RefTransFrom.localRotation.eulerAngles;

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
            float t = Mathf.Clamp01(timer / actionDuration);
            AniTran.localRotation = Quaternion.Slerp(AniTran.localRotation, newLocalRotation, t);
        }
        if (RefTransFrom != null)
        {
            MoveAnim = true;
        }
    }


    bool RandomPoint(Vector3 center, float range, out Vector3 result)
    {

        Vector3 randomPoint = center + Random.insideUnitSphere * range; //random point in a sphere 
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, 10.0f, NavMesh.AllAreas)) //documentation: https://docs.unity3d.com/ScriptReference/AI.NavMesh.SamplePosition.html
        {
            //the 1.0f is the max distance from the random point to a point on the navmesh, might want to increase if range is big
            //or add a for loop like in the documentation

            result = hit.position;
            return true;
        }

        result = Vector3.zero;
        return false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
    }

}