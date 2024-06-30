using System.Collections;
using System.Collections.Generic;
using Project.Networking;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FriendListControler : MonoBehaviour
{
    [Header("ShowComponent")]
    public TMP_Text RoomName;
    public Button Join;
    public CreateRooms createRooms;
    [Header("Values")]
    public int u_id;
    public void CreateRoomssss(){
        createRooms.CreateRoom(u_id, RoomName.text);
    }
}
