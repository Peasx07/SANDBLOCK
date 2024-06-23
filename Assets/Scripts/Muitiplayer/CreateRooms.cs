using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace Project.Networking
{

    [RequireComponent(typeof(NetworkIdentity))]
    public class CreateRooms : MonoBehaviour
    {
        private userinfo userinfos;

           [SerializeField] private NetworkIdentity networkIdentity;

        // Start is called before the first frame update
        void Start()
        {
            networkIdentity = GetComponent<NetworkIdentity>();
            userinfos = new userinfo();
        }

        public void CreateRoom(int u_id)
        {
            userinfos.u_id = u_id;
            networkIdentity.GetSocket().Emit("createroom", new JSONObject(JsonUtility.ToJson(userinfos)));
        }
    }

    [Serializable]
    public class userinfo
    {
        public int u_id;

    }

}
