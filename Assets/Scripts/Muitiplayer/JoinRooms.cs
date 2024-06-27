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


        public void Createuser(joindata joindatas)
        {
            s = new string[0];
            s = joindatas.user;
            for (int i = 0; i < s.Length; i++)
            {
                Debug.Log(i);
            }
            

            for (int i = 0; i < s.Length; i++)
            {
                bool canadd = false;
                for (int n = 0; n < LoadGames.Players.Count; n++)
                {
                    if (s[i] == LoadGames.Players[n].GetComponent<NetworkIdentity>().id)
                    {
                        canadd = true;

                    }
                }

                Debug.Log("User ID: " + s[i] + " Load");
                if (!canadd)
                {
                    string id = s[i];
                    GameObject go = Instantiate(LoadGames.playerPrefab, LoadGames.networkContainer);
                    LoadGames.Players.Add(go);
                    go.name = string.Format("Player ({0})", id);
                    NetworkIdentity ni = go.GetComponent<NetworkIdentity>();
                    ni.SetControlID(id);
                    
                    ni.SetScoketReference(LoadGames);
                    LoadGames.serverObjects.Add(id, ni);
                }
            }
        }
    }

}
