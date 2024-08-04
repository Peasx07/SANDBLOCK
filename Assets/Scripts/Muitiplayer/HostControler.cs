using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Project.Networking;
using UnityEngine.UI;
using SocketIO;
namespace Project.Networking
{

    public class HostControler : MonoBehaviour
    {
        [Header("SocketConponent")]
        [SerializeField] private SocketIOComponent socket;
        [SerializeField] private loadgame loadgame;
        [Header("OtherScript")]
        [SerializeField] private CheckItemSlot checkItemSlot;
        public CreateRooms createRooms;
        [SerializeField] private Toggle toggle;
        private craftother craftother = new craftother();

        public void HostRoom()
        {
            createRooms.CreateRoom(PlayerPrefs.GetInt("u_id"), PlayerPrefs.GetString("username"));

        }

        public void EditModeStatus()
        {
            Debug.Log(toggle.isOn);

            JSONObject data = new JSONObject();
            data.AddField("roomid", loadgame.RoomsID);

            if (toggle.isOn)
            {
                loadgame.EditBtn.SetActive(true);
                loadgame.ViewBtn.SetActive(false);
                data.AddField("stage", 1);
                socket.Emit("EditOnlineStage", data);
            }
            else
            {
                loadgame.EditBtn.SetActive(false);
                loadgame.ViewBtn.SetActive(false);
                data.AddField("stage", 0);
                socket.Emit("EditOnlineStage", data);

            }

        }

        public void EditModeOn()
        {
            checkItemSlot.OpenInventoryShortCut();
        }

        public void MoveItem(int ItemIndex)
        {
            JSONObject data = new JSONObject();
            data.AddField("roomid", loadgame.RoomsID);
            data.AddField("ItemIndex", ItemIndex);
            socket.Emit("moveitem", data);
            // Debug.Log(ItemIndex);
        }

        public void RecallItem(int ItemIndex)
        {
            JSONObject data = new JSONObject();
            data.AddField("roomid", loadgame.RoomsID);
            data.AddField("ItemIndex", ItemIndex);
            socket.Emit("recallitem", data);
            // Debug.Log(ItemIndex);
        }

        public void DestroyItem(int ItemIndex)
        {
            JSONObject data = new JSONObject();
            data.AddField("roomid", loadgame.RoomsID);
            data.AddField("ItemIndex", ItemIndex);
            socket.Emit("destroyitem", data);
            // Debug.Log(ItemIndex);
        }

        public void CreateItem(int tan_id, int i_id,TanGramValues tangramvalues)
        {


            craftother.roomid = loadgame.RoomsID;
            craftother.tan_id = tan_id;
            craftother.i_id = i_id;
            craftother.Color = tangramvalues.Color;
            craftother.SId = tangramvalues.SId;
            craftother.SDisX = tangramvalues.SDisX;
            craftother.SDisY = tangramvalues.SDisY;
            craftother.Sim = tangramvalues.Sim;
            craftother.Sn = tangramvalues.Sn;
            craftother.SRo = tangramvalues.SRo;
            craftother.SSc = tangramvalues.SSc;
            craftother.TanAction = tangramvalues.TanAction;
            craftother.BirdRotedStage = tangramvalues.BirdRotedStage;
            craftother.RabbitRotedStage = tangramvalues.RabbitRotedStage;
            craftother.BoatRotedStage = tangramvalues.BoatRotedStage;
            craftother.BoatStandPoint = tangramvalues.BoatStandPoint;
            socket.Emit("createitem", new JSONObject(JsonUtility.ToJson(craftother)));
        }

    }

    [System.Serializable]
    public class craftother
    {

        public string roomid;
        public int tan_id;
        public int i_id;
        public string[] Color = new string[7];
        public List<int> SId;
        public List<float> SDisX;
        public List<float> SDisY;
        public List<string> Sim;
        public List<string> Sn;
        public List<int> SRo;
        public List<float> SSc;
        public int TanAction = 0;
        public int BirdRotedStage = 0;
        public int RabbitRotedStage = 0;
        public int BoatRotedStage = 0;
        public int BoatStandPoint = 0;


    }




}
