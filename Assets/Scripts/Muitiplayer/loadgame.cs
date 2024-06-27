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
        private Transform networkContainer;
        [SerializeField]
        private GameObject playerPrefab;

        public static string clientID { get; private set; }
        public string RoomsID;
        joindata joindatas;
        private Dictionary<string, NetworkIdentity> serverObjects;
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

        }

        private void initializen()
        {
            serverObjects = new Dictionary<string, NetworkIdentity>();
        }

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
            On("spawn", (E) =>
            {
                Debug.Log(E.data["roomId"].ToString());
                Debug.LogWarning(E.data);
                if (E.data["roomId"].ToString().Split('"')[1] == RoomsID)
                {
                    foreach (var user in JObject.Parse(E.data.ToString())["user"])
                    {
                        Debug.Log(user.ToString() + " Load");
                        
                        string id = user.ToString();
                        GameObject go = Instantiate(playerPrefab, networkContainer);
                        Players.Add(go);
                        go.name = string.Format("Player ({0})", id);
                        NetworkIdentity ni = go.GetComponent<NetworkIdentity>();
                        ni.SetControlID(id);
                        ni.SetScoketReference(this);
                        serverObjects.Add(id, ni);
                        
                    }
                }
                // string id = E.data["id"].ToString().Split('"')[1];
                // GameObject go = Instantiate(playerPrefab, networkContainer);
                // go.name = string.Format("Player ({0})", id);
                // NetworkIdentity ni = go.GetComponent<NetworkIdentity>();
                // ni.SetControlID(id);
                // ni.SetScoketReference(this);
                // serverObjects.Add(id, ni);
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
                foreach (var user in joindatas.user)
                {
                    Debug.Log(user.ToString());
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
