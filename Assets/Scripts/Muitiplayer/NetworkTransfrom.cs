using System.Collections;
using System.Collections.Generic;
using Project.Utility.Attributes;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;
namespace Project.Networking{
    [RequireComponent(typeof(NetworkIdentity))]
    public class NetworkTransfrom : MonoBehaviour
    {
        [SerializeField][GreyOut] private Vector3 oldPosition;

        private NetworkIdentity networkIdentity;
        private playeerr player;

        private float stillCounter = 0;

        private void Start() {
            networkIdentity = GetComponent<NetworkIdentity>();
            oldPosition = transform.position;
            player = new playeerr();
            player.position = new positions();
            player.position.x = 0;
            player.position.y = 0;
            player.position.z = 0;
            
            if(!networkIdentity.IsControl()){
                enabled = false;
            }
        }

        private void Update() {
            if(networkIdentity.IsControl()){
                if(oldPosition != transform.position) {
                    oldPosition = transform.position;
                    stillCounter = 0;
                    SendData();
                }else{
                    stillCounter += Time.deltaTime;

                    if(stillCounter >= 1){
                        stillCounter = 0;
                        SendData();
                    }
                }
            }
        }

        private void SendData() {
            player.position.x = this.transform.localPosition.x;
            player.position.y =  this.transform.localPosition.y;
            player.position.z =  this.transform.localPosition.z;

            networkIdentity.GetSocket().Emit("updatePosition", new JSONObject(JsonUtility.ToJson(player)));
        }  

    }
}
