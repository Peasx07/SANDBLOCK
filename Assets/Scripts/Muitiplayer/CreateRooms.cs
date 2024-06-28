using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using SocketIO;
using TMPro;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using CheckServer;

namespace Project.Networking
{


    public class CreateRooms : MonoBehaviour
    {
        private userinfo userinfos;
        private roominfo roomidss;

        [SerializeField] private SocketIOComponent socket;
        [SerializeField] private TMP_InputField roominfos;
        [SerializeField] private loadgame loadgames;
        [SerializeField] private CheckItemSlot checkItemSlot;
        public Build Builds;
        public GameObject[] Slot, Itemes;
        public int[] SlotValue;

        CheckServerManager checkServerManager = new CheckServerManager();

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

        public void LoadMap(string actions, string u_id)
        {
            foreach (var item in Builds.AllItems)
            {
                if (item != null)
                {
                    Destroy(item);
                }
            }
            Builds.AllItems.Clear();
            StartCoroutine(LoadValues(actions, u_id));
        }
        IEnumerator LoadValues(string actionsss, string u_id)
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
