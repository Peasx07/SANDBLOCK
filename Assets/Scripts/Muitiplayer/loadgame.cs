using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SocketIO;
using System;
using Newtonsoft.Json.Linq;
using TMPro;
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
        [SerializeField] private OpenMultiplayer openMultiplayer;
        public static string clientID { get; private set; }
        public static Transform Cammera { get; private set; }
        public Transform CammeraIn;


        public string RoomsID;
        joindata joindatas;
        public Dictionary<string, NetworkIdentity> serverObjects;
        public List<GameObject> Players;
        public GameObject ThisPlayer, JoinMenu, MeetingUI;
        public List<CheckDestroyTangram> checkDestroyTangram;
        public bool MultiPlayerStage;
        private roominfo roomidss;
        [SerializeField] private TMP_Text RoomidTXT, StatusTxt, RoomName;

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
        int oldstage;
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
                int r = Int32.Parse(E.data["position"]["r"].ToString());
                int animstage = Int32.Parse(E.data["position"]["s"].ToString());

                NetworkIdentity ni = serverObjects[id];

                Debug.Log(animstage);

                // Update the animator parameters instead of directly playing animations
                Animator animator = ni.gameObject.GetComponent<Animator>();
                if (animstage == 1)
                {
                    ni.gameObject.GetComponent<multiplayerplayer>().isMoving = true;

                }
                else if (animstage == 0)
                {
                    ni.gameObject.GetComponent<multiplayerplayer>().isMoving = false;

                }

                ni.gameObject.transform.localPosition = new Vector3(x, y, z);
                ni.gameObject.transform.localRotation = Quaternion.Euler(0, r, 0);
            });


            On("createroomstatus", (E) =>
            {
                Debug.Log(E.data["status"]);
                if (E.data["status"].ToString().Split('"')[1] == "OK")
                {
                    openMultiplayer.MultiplayerUI.SetActive(true);
                    openMultiplayer.MultiInGameUI.SetActive(true);
                    createRooms.AutoJoin(E.data["roomid"].ToString());

                }

            });
            On("joinroomstatus", (E) =>
            {
                joindatas = JsonUtility.FromJson<joindata>(E.data.ToString());
                Debug.Log(E.data);
                if (E.data["status"].ToString().Split('"')[1] == "OK")
                {
                    MeetingUI.SetActive(true);
                    JoinMenu.SetActive(false);
                    MultiPlayerStage = true;
                    RoomName.text = E.data["roomname"].ToString().Split('"')[1];
                    createRooms.LoadMap(E.data["u_id"].ToString());
                    
                }
                else if (E.data["status"].ToString().Split('"')[1] == "RoomFull")
                {
                    StatusTxt.text = "Room Has Full";
                    StartCoroutine(SweetWarn());
                }
                else if (E.data["status"].ToString().Split('"')[1] == "Room Not Found")
                {
                    StatusTxt.text = "Room Not Found";
                    StartCoroutine(SweetWarn());


                }


            });
        }
        IEnumerator SweetWarn()
        {
            yield return new WaitForSeconds(3);
            StatusTxt.text = "";

        }


        // Coroutine to handle smooth transitions
        private IEnumerator WaitAnim(NetworkIdentity ni)
        {
            yield return new WaitForSeconds(0.1f); // Adjust the wait time as needed
            ni.gameObject.GetComponent<multiplayerplayer>().PlayersAnim.Play("idle");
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
                RoomidTXT.text = "ROOMID: " + RoomsID;
                foreach (var chd in checkDestroyTangram)
                {
                    chd.MultiplayerMode = true;
                    chd.muityplayersc = ThisPlayer.GetComponent<multiplayerplayer>();
                    chd.Player = ThisPlayer;
                    chd.PlayerAnim = ThisPlayer;
                }




            });
        }


    }
    [Serializable]
    public class playeerr
    {
        public string id;
        public positions position;
        public animations Anims;

    }

    [Serializable]
    public class positions
    {
        public float x;
        public float y;
        public float z;
        public float r;
        public int s;

    }
    public class animations
    {
        public int animstage;

    }
    [Serializable]
    public class joindata
    {
        public int u_id;
        public string[] user;

    }

}
