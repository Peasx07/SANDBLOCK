using System.Collections;
using System.Collections.Generic;
using Project.Utility.Attributes;
using UnityEngine;
using SocketIO;

namespace Project.Networking
{
    public class NetworkIdentity : MonoBehaviour
    {
        [Header("Helpful Values")]

        [GreyOut] public string id;
        [GreyOut] public bool isControl;
    

        private SocketIOComponent socket;
        void Awake()
        {
            isControl = false;
        }

        public void SetControlID(string ID)
        {
            id = ID;
            isControl = (loadgame.clientID == ID) ? true : false;//Check incomming ID      

        }

        public void SetScoketReference(SocketIOComponent Socket)
        {
            socket = Socket;
        }

        public string GetID()
        {
            return id;
        }

        public bool IsControl()
        {
            return isControl;
        }

        public SocketIOComponent GetSocket()
        {
            return socket;
        }
    }
}