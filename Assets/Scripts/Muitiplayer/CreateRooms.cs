using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using SocketIO;
using TMPro;

namespace Project.Networking
{


    public class CreateRooms : MonoBehaviour
    {
        private userinfo userinfos;
        private roominfo roomidss;

        [SerializeField] private SocketIOComponent socket;
        [SerializeField] private TMP_InputField roominfos;
        [SerializeField] private loadgame loadgames;

        // Start is called before the first frame update
        void Start()
        {

            userinfos = new userinfo();
            roomidss = new roominfo();
        }

        public void CreateRoom(int u_id)
        {
            userinfos.u_id = u_id;
            socket.Emit("createroom", new JSONObject(JsonUtility.ToJson(userinfos)));

            // socket.Emit("createroom", new JSONObject(JsonUtility.ToJson(userinfos)));
        }
        public void jjjee()
        {

            roomidss.roomid = roominfos.text;
            loadgames.RoomsID = roominfos.text;
            foreach (var play in loadgames.Players)
            {
                Destroy(play);
            }
            loadgames.Players.Clear();
            loadgames.serverObjects = new Dictionary<string, NetworkIdentity>();
            socket.Emit("joinroom", new JSONObject(JsonUtility.ToJson(roomidss)));

        }

    }
    [Serializable]
    public class roominfo
    {
        public string roomid;

    }

    [Serializable]
    public class userinfo
    {
        public int u_id;

    }


}
