using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SocketIO;
using System;
using Newtonsoft.Json.Linq;
using TMPro;
using SimpleJSON;
using System.Linq;
using Newtonsoft.Json;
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
        [Header("OtherScripts")]
        [SerializeField] private CraftSystem CraftSystem;
        [Header("Room INFO")]
        
        [ReadOnly]public string RoomsID;
        [ReadOnly]public int HostUID;

        public static string clientID { get; private set; }
        public static Transform Cammera { get; private set; }
        public Transform CammeraIn;

        [SerializeField] private Build build;
        joindata joindatas;
        public Dictionary<string, NetworkIdentity> serverObjects;
        public List<GameObject> Players;
        public GameObject ThisPlayer, JoinMenu, MeetingUI;
        public List<CheckDestroyTangram> checkDestroyTangram;
        public bool MultiPlayerStage;
        public bool OtherBuild;
        private roominfo roomidss;
        [SerializeField] private TMP_Text RoomidTXT, StatusTxt, RoomName;
        [Header("EditOnline")]
        public GameObject EditBtn;
        public GameObject ViewBtn;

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

            int itemindex;
            Vector3 tantran;
            Quaternion tanroted;
            On("updateComponentPosition", (E) =>
            {


                if (E.data["RoomID"].ToString() == RoomsID)
                {
                    // Debug.Log(E.data["tancompo"]["obj_id"].ToString().Split("_")[1]);
                    itemindex = Int32.Parse(E.data["tancompo"]["obj_id"].ToString().Split("_")[1].ToString().Split('"')[0]);


                    tantran = new Vector3(E.data["tancompo"]["obj_X"].f, E.data["tancompo"]["obj_Y"].f, E.data["tancompo"]["obj_Z"].f);
                    tanroted = Quaternion.Euler(E.data["tancompo"]["obj_RX"].f, E.data["tancompo"]["obj_RY"].f, E.data["tancompo"]["obj_RZ"].f);
                    build.AllItems[itemindex].gameObject.transform.localPosition = tantran;
                    build.AllItems[itemindex].gameObject.transform.localRotation = tanroted;
                }
                // if(E.data["RoomsID"].)
                // string id = E.data["id"].ToString().Split('"')[1];
                // float x = E.data["position"]["x"].f;
                // float y = E.data["position"]["y"].f;
                // float z = E.data["position"]["z"].f;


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
                    HostUID = Int32.Parse(E.data["u_id"].ToString());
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


            On("EditOnlineStage", (E) =>
            {
                if (E.data["roomid"].ToString().Split('"')[1] == RoomsID)
                {
                    if (E.data["stage"].ToString() == "1")
                    {
                        ViewBtn.SetActive(false);
                        EditBtn.SetActive(true);
                    }
                    else
                    {
                        EditBtn.SetActive(false);
                        ViewBtn.SetActive(false);


                    }
                }

            });
            On("createitem", (E) =>
            {

                if (E.data["roomid"].ToString().Split('"')[1] == RoomsID)
                {

                    TanGramValues tanGramValues = this.GetComponent<TanGramValues>();

                    int tan_id = Int32.Parse(E.data["tan_id"].ToString());
                    int i_id = Int32.Parse(E.data["i_id"].ToString());
                    OtherBuild = true;
                    Debug.Log(E.data["Color"]);
                    Debug.Log(E.data["SId"]);
                    tanGramValues.Color = JsonConvert.DeserializeObject<string[]>(E.data["Color"].ToString());

                    tanGramValues.SId = JsonConvert.DeserializeObject<int[]>(E.data["SId"].ToString()).ToList();
                    tanGramValues.SDisX = JsonConvert.DeserializeObject<float[]>(E.data["SDisX"].ToString()).ToList();
                    tanGramValues.SDisY = JsonConvert.DeserializeObject<float[]>(E.data["SDisY"].ToString()).ToList();
                    tanGramValues.Sim = JsonConvert.DeserializeObject<string[]>(E.data["Sim"].ToString()).ToList();
                    tanGramValues.Sn = JsonConvert.DeserializeObject<string[]>(E.data["Sn"].ToString()).ToList();
                    tanGramValues.SRo = JsonConvert.DeserializeObject<int[]>(E.data["SRo"].ToString()).ToList();
                    tanGramValues.SSc = JsonConvert.DeserializeObject<float[]>(E.data["SSc"].ToString()).ToList();
                    tanGramValues.TanAction = Int32.Parse(E.data["TanAction"].ToString());
                    tanGramValues.BirdRotedStage = Int32.Parse(E.data["BirdRotedStage"].ToString());
                    tanGramValues.RabbitRotedStage = Int32.Parse(E.data["RabbitRotedStage"].ToString());
                    tanGramValues.BoatRotedStage = Int32.Parse(E.data["BoatRotedStage"].ToString());
                    tanGramValues.BoatStandPoint = Int32.Parse(E.data["BoatStandPoint"].ToString());
                    CraftSystem.LoadTanGramBlueprints(tan_id, 3, 0, 0, 0, 0, i_id, tanGramValues);

                }

            });

            On("moveitem", (E) =>
            {
                if (E.data["roomid"].ToString().Split('"')[1] == RoomsID)
                {

                    build.ItemIndex = Int32.Parse(E.data["ItemIndex"].ToString());
                    build.SelectObject(action: 5, 0, 0, 0, 0, 0);
                }
            });
            On("recallitem", (E) =>
            {
                if (E.data["roomid"].ToString().Split('"')[1] == RoomsID)
                {
                    Destroy(build.AllItems[Int32.Parse(E.data["ItemIndex"].ToString())]);
                }
            });
            On("destroyitem", (E) =>
           {
               if (E.data["roomid"].ToString().Split('"')[1] == RoomsID)
               {
                   Destroy(build.AllItems[Int32.Parse(E.data["ItemIndex"].ToString())]);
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
                Debug.Log(E.data);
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
        public string[] playername;

    }
    [Serializable]
    public class tangramvalues
    {
        public string id;
        public string roomId;
        public float x;
        public float y;
        public float z;
        public float rx;
        public float ry;
        public float rz;

    }



}
