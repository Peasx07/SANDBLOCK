using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SocketIO;
using System;
using TMPro;
using UnityEngine.UI;
namespace Project.Networking
{

    public class JoinRooms : MonoBehaviour
    {
        [SerializeField] private loadgame LoadGames;
        [SerializeField] private string[] s, usname;
        [SerializeField] private int playerindex;
        [SerializeField] private Material PlayerShirtColor;
        [SerializeField] private UseItem useitemscript;
        [SerializeField] private string[] PlayerShirtColorHEX = new string[4];
        [SerializeField] private Toggle CanEdit;

        [ReadOnly] public bool isHost;



        public void Createuser(joindata joindatas)
        {
            s = new string[0];
            s = joindatas.user;
            usname = joindatas.playername;
           
       

            for (int i = 0; i < s.Length; i++)
            {
                bool canadd = true;
                for (int n = 0; n < LoadGames.Players.Count; n++)
                {
                    if (s[i] == LoadGames.Players[n].GetComponent<NetworkIdentity>().id)
                    {
                        canadd = false;

                    }
                }

                // Debug.Log("User ID: " + s[i] + " Load");
                if (canadd)
                {
                    string id = s[i];
                    //Player Shirt Color
                    Color color;
                    ColorUtility.TryParseHtmlString(PlayerShirtColorHEX[playerindex], out color);


                    GameObject go = Instantiate(LoadGames.playerPrefab);
                    multiplayerplayer mlp = go.GetComponent<multiplayerplayer>();
                    mlp.useItem = useitemscript;
                    mlp.NurbsPath.materials[14].color = color;
                    mlp.NurbsPath.materials[15].color = color;
                    mlp.NurbsPath.materials[16].color = color;
                    mlp.Username.text = usname[i];

                    go.transform.SetParent(LoadGames.networkContainer);
                    LoadGames.Players.Add(go);
                    go.name = string.Format("Player ({0})", id);
                    Debug.Log(usname[i] + "CCCC");

                    if (i == 0)
                    {
                        isHost = loadgame.clientID == id;
                        CanEdit.interactable = isHost;
                    }

                    NetworkIdentity ni = go.GetComponent<NetworkIdentity>();
                    ni.SetControlID(id);

                    ni.SetScoketReference(LoadGames);
                    LoadGames.serverObjects.Add(id, ni);
                    if (loadgame.clientID == id)
                    {
                        LoadGames.ThisPlayer = go;
                    }
                    playerindex++;

                }
            }
        }
    }

}
