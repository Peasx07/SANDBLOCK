using System.Collections;
using System.Collections.Generic;
using Project.Networking;
using UnityEngine;

public class CheckDestroyTangram : MonoBehaviour
{
    public GameObject PlayerAnim;
    public GameObject MasterItem;
    [SerializeField] private Light lights;
    public DriveBoat boatControl;
    [SerializeField] private GameObject SleepUI;
    public GameObject Player;
    [SerializeField] private GameObject[] Inventory = new GameObject[4];
    [SerializeField] private GameObject[] MainUIComponent = new GameObject[3];
    [SerializeField] private CheckItemSlot checkItemSlot;
    [SerializeField] private Cubemap[] SkyBoxMaterial = new Cubemap[2];
    [SerializeField] private UseItem useItems;
    [SerializeField] private loadgame Multiplayer;
    [SerializeField] private AchivementColtroler achivementColtroler;

    public player playersc;
    public multiplayerplayer muityplayersc;
    private bool CanSleep = true;
    public bool MultiplayerMode;
    private void Start()
    {
        if (this.CompareTag("build"))
        {
            if (Multiplayer.MultiPlayerStage)
            {
                muityplayersc = Multiplayer.ThisPlayer.GetComponent<multiplayerplayer>();
                PlayerAnim = Multiplayer.ThisPlayer;
                Player = Multiplayer.ThisPlayer;
                MultiplayerMode = true;
            }
            else
            {
                playersc = PlayerAnim.GetComponent<player>();

            }
        }
        else
        {
            playersc = PlayerAnim.GetComponent<player>();

        }




    }
    bool IsPlayer = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!MultiplayerMode)
        {
            if (Multiplayer.MultiPlayerStage)
            {
                MultiplayerMode = true;
            }
        }
        if (MultiplayerMode)
        {

            if (other.CompareTag("Player"))
            {
                IsPlayer = other.gameObject.GetComponent<NetworkIdentity>().isControl;

            }

        }
        if (other.name.Split("_").Length > 1)
        {

            // Debug.Log(other.tag + "_" + name);
            if (other.name.Split("_")[1] == "hammer")
            {
                if (MultiplayerMode)
                {
                    if (muityplayersc.isHitting)
                    {
                        MasterItem.GetComponent<DestroyBuild>().DestroyItemMultiplayer();

                    }
                }
                else
                {
                    if (playersc.isHitting)
                    {
                        MasterItem.GetComponent<DestroyBuild>().Deeeeestroy();

                    }
                }


            }

        }
        if (other.CompareTag("Player") && name.Split("_")[1] == "boat" && !useItems.Clone)
        {
            if (MultiplayerMode)
            {
                if (IsPlayer)
                {

                    muityplayersc.DriveBoat = true;
                    if (muityplayersc.DriveBoat)
                    {
                        if (muityplayersc.CanDrive)
                        {

                            muityplayersc.DriveBoatSc = boatControl;


                            boatControl.player = Multiplayer.ThisPlayer;

                            boatControl.Drive = true;
                        }
                    }
                }
            }

            else
            {
                if (playersc.CanDrive)
                {
                    achivementColtroler.SetUserAchivement(2);

                    playersc.DriveBoatSc = boatControl;

                    if (!playersc.DriveBoat)
                    {
                        int slt = PlayerPrefs.HasKey("DriveBoatTime") ? PlayerPrefs.GetInt("DriveBoatTime") : 0;
                        PlayerPrefs.SetInt("DriveBoatTime", slt += 1);
                        
                    }
                    playersc.DriveBoat = true;

                    boatControl.Drive = true;


                }
            }


        }

        if (other.CompareTag("Player") && name.Split("_")[1] == "house" && !useItems.Clone)
        {

            if (MultiplayerMode)
            {
                if (muityplayersc.CanSleep)
                {

                    if (IsPlayer)
                    {


                        muityplayersc.CanSleep = false;
                        lights.intensity = .3f;
                        SleepUI.SetActive(true);
                        muityplayersc.CanHit = false;
                        muityplayersc.CanMove = false;
                        Multiplayer.ThisPlayer.SetActive(false);
                    }


                }
            }
            else
            {
                if (playersc.CanSleep)
                {

                    achivementColtroler.SetUserAchivement(1);
                    playersc.PlayerAudio.Stop();
                    playersc.CanSleep = false;


                    lights.intensity = .3f;
                    SleepUI.SetActive(true);
                    playersc.CanHit = false;
                    playersc.CanMove = false;
                    Player.SetActive(false);
                    for (int i = 0; i < 4; i++)
                    {
                        Inventory[i].SetActive(false);

                        if (i < 3)
                        {
                            MainUIComponent[i].SetActive(false);
                        }
                    }
                    foreach (var inve in checkItemSlot.ItemInShortCut)
                    {
                        if (inve != null)
                        {
                            inve.SetActive(false);
                        }
                    }

                }
            }

        }

        // Debug.Log(other.tag);

        if (other.tag == "build")
        {
            // Debug.Log(other.tag);

        }

    }

    public void WakeUp()
    {

        int slt = PlayerPrefs.HasKey("SleepTime") ? PlayerPrefs.GetInt("SleepTime") : 0;
        PlayerPrefs.SetInt("SleepTime", slt += 1);


        StartCoroutine(Sleep());


        lights.intensity = 1.5f;
        SleepUI.SetActive(false);
        if (MultiplayerMode)
        {
            muityplayersc.CanHit = true;
            muityplayersc.CanMove = transform;
            Multiplayer.ThisPlayer.SetActive(true);
        }
        else
        {
            playersc.CanHit = true;
            playersc.CanMove = transform;
            Player.SetActive(true);

            for (int i = 0; i < 4; i++)
            {
                Inventory[i].SetActive(true);

                if (i < 3)
                {
                    MainUIComponent[i].SetActive(true);
                }

            }
            foreach (var inve in checkItemSlot.ItemInShortCut)
            {
                if (inve != null)
                {
                    inve.SetActive(true);
                }
            }
        }



    }
    public void UnDriveBoat()
    {

        StartCoroutine(DiveBoat());


        if (MultiplayerMode)
        {
            muityplayersc.CanHit = true;
            muityplayersc.CanMove = transform;
        }
        else
        {
            playersc.CanHit = true;
            playersc.CanMove = transform;
            for (int i = 0; i < 4; i++)
            {
                Inventory[i].SetActive(true);

                if (i < 3)
                {
                    MainUIComponent[i].SetActive(true);
                }
            }
        }

        Player.SetActive(true);


    }
    IEnumerator Sleep()
    {
        yield return new WaitForSeconds(2);
        if (MultiplayerMode)
        {
            muityplayersc.CanSleep = true;

        }
        else
        {
            playersc.CanSleep = true;

        }

    }
    IEnumerator DiveBoat()
    {
        yield return new WaitForSeconds(2);
        if (MultiplayerMode)
        {
            muityplayersc.CanDrive = true;

        }
        else
        {
            playersc.CanDrive = true;

        }

    }
}
