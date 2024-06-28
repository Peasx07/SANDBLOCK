using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SocketIO;
using System;
using Newtonsoft.Json.Linq;

namespace Project.Networking
{

    public class loadgame : SocketIOComponent
    {

        [Header("NetWork Client")]
        [SerializeField]
        public Transform networkContainer;
        [SerializeField]
        public GameObject playerPrefab;
        [SerializeField] private JoinRooms joinRooms;
        [SerializeField] private CreateRooms createRooms;
        public static string clientID { get; private set; }
        public static Transform Cammera { get; private set; }
        public Transform CammeraIn;


        public string RoomsID;
        joindata joindatas;
        public Dictionary<string, NetworkIdentity> serverObjects;
        public List<GameObject> Players;
        public override void Start()
        {
            base.Start();
            initializen();
            setUpEvents();
        }

        // Update is called once per frame
        public override void Update()
        {
            base.Update();
            Loadss();
            Cammera = CammeraIn;


        }
        public void disconnected()
        {
            serverObjects = new Dictionary<string, NetworkIdentity>();

        }
        private void initializen()
        {
            serverObjects = new Dictionary<string, NetworkIdentity>();
        }
        public string[] s;
        private void setUpEvents()
        {
            On("open", (E) =>
            {
                Debug.Log("Connection To Server");
            });

            On("register", (E) =>
            {
                Debug.Log(E.data["id"]);
                clientID = E.data["id"].ToString().Split('"')[1];
                Debug.LogFormat("Client's ID ({0})", clientID);


            });

            On("disconnected", (E) =>
            {
                string id = E.data["id"].ToString().Split('"')[1];

                GameObject go = serverObjects[id].gameObject;
                Destroy(go);
                serverObjects.Remove(id);
            });

            On("updatePosition", (E) =>
            {
                string id = E.data["id"].ToString().Split('"')[1];
                float x = E.data["position"]["x"].f;
                float y = E.data["position"]["y"].f;
                float z = E.data["position"]["z"].f;
                // foreach (var key in serverObjects.Keys)
                // {
                //     Debug.Log(key);
                // }
                // Debug.Log(serverObjects[id]);
                NetworkIdentity ni = serverObjects[id];

                ni.gameObject.transform.localPosition = new Vector3(x, y, z);

            });


            On("createroomstatus", (E) =>
            {
                Debug.Log(E.data["roomid"]);

            });
            On("joinroomstatus", (E) =>
            {
                joindatas = JsonUtility.FromJson<joindata>(E.data.ToString());
                Debug.Log(E.data);
                createRooms.LoadMap("2", E.data["u_id"].ToString());
                // foreach (var user in joindatas.user)
                // {
                //     Debug.Log(user.ToString());
                // }

            });
        }

        private void Loadss()
        {
            On("spawn", (E) =>
            {
                var joinData = JsonUtility.FromJson<joindata>(E.data.ToString());
                string roomId = E.data["roomId"].ToString();
                if (roomId.Split('"')[1] == RoomsID)
                {
                    joinRooms.Createuser(joinData);

                }
            });
        }


    }
    [Serializable]
    public class playeerr
    {
        public string id;
        public positions position;

    }

    [Serializable]
    public class positions
    {
        public float x;
        public float y;
        public float z;

    }
    [Serializable]
    public class joindata
    {
        public int u_id;
        public string[] user;

    }

}
