using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using SocketIO;
using TMPro;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using CheckServer;
using Newtonsoft.Json;

namespace Project.Networking
{


    public class CreateRooms : MonoBehaviour
    {


        [SerializeField] private TMP_InputField roominfos;
        [Header("Scripts")]
        [SerializeField] private loadgame loadgames;
        [SerializeField] private SocketIOComponent socket;
        [SerializeField] private CheckItemSlot checkItemSlot;
        private userinfo userinfos;
        private roominfo roomidss;
        private friendlist friendlist;
        public Build Builds;
        [Header("Component")]
        public GameObject[] Slot, Itemes;
        public GameObject FriendListPrefab, ListView;
        public RectTransform Content;
        public int[] SlotValue;

        CheckServerManager checkServerManager = new CheckServerManager();

        void Start()
        {

            userinfos = new userinfo();
            roomidss = new roominfo();

        }

        public void CreateRoom(int u_id, string roomname)
        {
            userinfos.u_id = u_id;
            userinfos.roomname = roomname;
            userinfos.username = PlayerPrefs.GetString("username");
            socket.Emit("createroom", new JSONObject(JsonUtility.ToJson(userinfos)));

            // socket.Emit("createroom", new JSONObject(JsonUtility.ToJson(userinfos)));
        }
        public void jjjee()
        {

            roomidss.roomid = roominfos.text;
            roomidss.username = PlayerPrefs.GetString("username");

            loadgames.RoomsID = roominfos.text;
            foreach (var play in loadgames.Players)
            {
                Destroy(play);
            }
            loadgames.Players.Clear();
            loadgames.serverObjects = new Dictionary<string, NetworkIdentity>();

            socket.Emit("joinroom", new JSONObject(JsonUtility.ToJson(roomidss)));


        }

        public void AutoJoin(string roomid)
        {
            
            roomidss.roomid = roomid;
            roomidss.username = PlayerPrefs.GetString("username");
            loadgames.RoomsID = roomid;
            foreach (var play in loadgames.Players)
            {
                Destroy(play);
            }
            loadgames.Players.Clear();
            loadgames.serverObjects = new Dictionary<string, NetworkIdentity>();

            socket.Emit("joinroom", new JSONObject(JsonUtility.ToJson(roomidss)));


        }
        public void ServerCheck()
        {
            StartCoroutine(checkServerManager.ServerCheck(ServerCallBack));

        }

        private void ServerCallBack(bool success)
        {

            if (!success)
            {
                SceneManager.LoadScene("start");
            }

        }

        public void LoadMap(string u_id)
        {
            foreach (var item in Builds.AllItems)
            {
                if (item != null)
                {
                    Destroy(item);
                }
            }
            Builds.AllItems.Clear();
            StartCoroutine(LoadValues(u_id));
        }
        IEnumerator LoadValues(string u_id)
        {
            ServerCheck();
            Builds.BuildSucess = true;
            SlotValue = new int[Slot.Length];
            Itemes = new GameObject[Slot.Length];

            WWWForm form = new WWWForm();
            form.AddField("u_id", u_id);


            // Send HTTP request
            using (UnityWebRequest www = UnityWebRequest.Post(ConnServer.host + "loaditem", form))
            {
                yield return www.SendWebRequest();

                if (www.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError(www.error);
                    www.Dispose();

                }
                else
                {

                    checkItemSlot.LoadItemsss(3, Int32.Parse(u_id));
                    www.Dispose();


                }
            }

        }

        public void ListFrienddd()
        {
            StartCoroutine(LoadFriendList());

        }
        IEnumerator LoadFriendList()
        {

            using (UnityWebRequest www = UnityWebRequest.Get(ConnServer.host + "loadfriend"))
            {
                yield return www.SendWebRequest();

                if (www.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError(www.error);
                    www.Dispose();

                }
                else
                {

                    friendlist = JsonConvert.DeserializeObject<friendlist>(www.downloadHandler.text);/////
                    for (int i = 0; i < friendlist.u_id.Length; i++)
                    {
                        GameObject li = Instantiate(FriendListPrefab);
                        li.transform.SetParent(ListView.transform);
                        FriendListControler fri = li.GetComponent<FriendListControler>();
                        fri.RoomName.text = string.Format(friendlist.username[i]);
                        fri.createRooms = this.GetComponent<CreateRooms>();
                        fri.u_id = friendlist.u_id[i];
                    }
                }
            }
        }

    }
    [Serializable]
    public class roominfo
    {
        public string roomid;
        public string username;

    }

    [Serializable]
    public class friendlist
    {
        public int[] u_id;
        public string[] username;

    }

    [Serializable]
    public class userinfo
    {
        public int u_id;
        public string roomname;
        public string username;


    }


}
