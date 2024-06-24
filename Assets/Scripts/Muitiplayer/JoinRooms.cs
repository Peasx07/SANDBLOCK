// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using SocketIO;
// using System;
// using TMPro;
// namespace Project.Networking
// {

//     public class JoinRooms : MonoBehaviour
//     {
//         [SerializeField] private SocketIOComponent socket;
//         [SerializeField] private TMP_InputField roomids;
//         roominfo roominfos;
//         private void Start()
//         {
//             roominfos = new roominfo();
//             socket.On("joinroomstatus", OnJoinRoomStatus);
//         }
//         public void JoinRoom()
//         {
//             roominfos.roomid = roomids.text;
//             socket.Emit("joinroom", new JSONObject(JsonUtility.ToJson(roominfos)));
//         }
//         void OnJoinRoomStatus(SocketIOEvent e)
//         {
//             Debug.Log("Received joinroomstatus: " + e.data);
//             Debug.Log("DDDD");
//         }
//     }

//     [Serializable]
//     public class roominfo
//     {
//         public string roomid;

//     }
    
// }
