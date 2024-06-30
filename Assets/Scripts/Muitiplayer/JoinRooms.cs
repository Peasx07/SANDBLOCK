using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SocketIO;
using System;
using TMPro;
namespace Project.Networking
{

    public class JoinRooms : MonoBehaviour
    {
        [SerializeField] private loadgame LoadGames;
        [SerializeField] private string[] s;
        [SerializeField] private int playerindex;
        [SerializeField] private Material PlayerShirtColor;
        [SerializeField] private string[] PlayerShirtColorHEX = new string[4];



        public void Createuser(joindata joindatas)
        {
            s = new string[0];
            s = joindatas.user;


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
                    mlp.NurbsPath.materials[14].color = color;
                    mlp.NurbsPath.materials[15].color = color;
                    mlp.NurbsPath.materials[16].color = color;
                    mlp.Username.text = string.Format("Player ({0})", playerindex+1);
                    go.transform.SetParent(LoadGames.networkContainer);
                    LoadGames.Players.Add(go);
                    go.name = string.Format("Player ({0})", id);
                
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
