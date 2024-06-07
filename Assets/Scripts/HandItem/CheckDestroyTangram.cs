using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckDestroyTangram : MonoBehaviour
{
    public GameObject PlayerAnim;
    public GameObject MasterItem;
    [SerializeField] private Light lights;
    public BoatControl boatControl;
    [SerializeField] private GameObject SleepUI;
    [SerializeField] private GameObject Player;
    [SerializeField] private GameObject[] Inventory = new GameObject[4];
    [SerializeField] private GameObject[] MainUIComponent = new GameObject[3];
    [SerializeField] private Cubemap[] SkyBoxMaterial = new Cubemap[2];
    [SerializeField] private UseItem useItems;

    player player;
    private bool CanSleep = true;
    private void Start()
    {
        player = PlayerAnim.GetComponent<player>();


    }

    private void OnTriggerEnter(Collider other)
    {


        if (other.name.Split("_").Length > 1)
        {

            // Debug.Log(other.tag + "_" + name);
            if (other.name.Split("_")[1] == "hammer")
            {
                if (PlayerAnim.GetComponent<player>().isHitting)
                {
                    MasterItem.GetComponent<DestroyBuild>().Deeeeestroy();

                }

            }

        }
        if (other.CompareTag("Player") && name.Split("_")[1] == "boat" && !useItems.Clone)
        {
            if (player.CanDrive)
            {


                player.DriveBoat = true;
               
                boatControl.Drive = true;
            }

        }

        if (other.CompareTag("Player") && name.Split("_")[1] == "house" && player.CanSleep && !useItems.Clone)
        {
            player.CanSleep = false;


            lights.intensity = .3f;
            SleepUI.SetActive(true);
            Player.GetComponent<player>().CanHit = false;
            Player.GetComponent<player>().CanMove = false;
            Player.SetActive(false);
            for (int i = 0; i < 4; i++)
            {
                Inventory[i].SetActive(false);

                if (i < 3)
                {
                    MainUIComponent[i].SetActive(false);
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

        StartCoroutine(Sleep());


        lights.intensity = 1.5f;
        SleepUI.SetActive(false);
        Player.GetComponent<player>().CanHit = true;
        Player.GetComponent<player>().CanMove = transform;
        Player.SetActive(true);

        for (int i = 0; i < 4; i++)
        {
            Inventory[i].SetActive(true);

            if (i < 3)
            {
                MainUIComponent[i].SetActive(true);
            }
        }
    }
    public void UnDriveBoat()
    {

        StartCoroutine(DiveBoat());



        Player.GetComponent<player>().CanHit = true;
        Player.GetComponent<player>().CanMove = transform;
        Player.SetActive(true);

        for (int i = 0; i < 4; i++)
        {
            Inventory[i].SetActive(true);

            if (i < 3)
            {
                MainUIComponent[i].SetActive(true);
            }
        }
    }
    IEnumerator Sleep()
    {
        yield return new WaitForSeconds(2);
        player.CanSleep = true;

    }
    IEnumerator DiveBoat()
    {
        yield return new WaitForSeconds(2);
        player.CanDrive = true;

    }
}
