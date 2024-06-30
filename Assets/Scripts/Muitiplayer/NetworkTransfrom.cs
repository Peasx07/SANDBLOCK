using System.Collections;
using System.Collections.Generic;
using Project.Utility.Attributes;
using UnityEngine;


namespace Project.Networking
{
    [RequireComponent(typeof(NetworkIdentity))]
    public class NetworkTransfrom : MonoBehaviour
    {
        [SerializeField][GreyOut] private Vector3 oldPosition;
        [SerializeField][GreyOut] private Quaternion oldRotation;

        private NetworkIdentity networkIdentity;
        private playeerr player;

        private float stillCounter = 0;

        private void Start()
        {
            networkIdentity = GetComponent<NetworkIdentity>();
            oldPosition = transform.position;
            oldRotation = transform.rotation;
            player = new playeerr();
            player.position = new positions();
            player.Anims = new animations();
            player.position.x = 0;
            player.position.y = 0;
            player.position.z = 0;
            player.position.r = 0;
            player.position.s = 0;

            if (!networkIdentity.IsControl())
            {
                enabled = false;
            }
        }

        private void Update()
        {
            if (networkIdentity.IsControl())
            {



                if (oldPosition != transform.position)
                {
                    oldPosition = transform.position;
                    stillCounter = 0;
                    player.position.s = 1;

                    SendData();
                }
                else
                {
                    // player.position.s = 0;
                    // SendData();

                    stillCounter += Time.deltaTime;

                    if (stillCounter >= 1)
                    {

                        player.position.s = 0;

                        stillCounter = 0;
                        SendData();
                    }
                }
                if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D))
                {
                    player.position.s = 1;
                    SendData();

                }
                else
                {
                    player.position.s = 0;
                    SendData();

                }

            }
        }

        private void SendData()
        {
            player.position.x = this.transform.localPosition.x;
            player.position.y = this.transform.localPosition.y;
            player.position.z = this.transform.localPosition.z;
            player.position.r = this.transform.localEulerAngles.y;

            networkIdentity.GetSocket().Emit("updatePosition", new JSONObject(JsonUtility.ToJson(player)));
        }

    }
}
