using System.Collections;
using System.Collections.Generic;
using Project.Networking;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OpenMultiplayer : MonoBehaviour
{

    public GameObject MainUI, MultiplayerUI, MultiInGameUI, PlayerObj, InvenBg;
    [SerializeField] private CheckItemSlot checkItemSlot;
    [SerializeField] private player Players;
    [SerializeField] private SetInventory SetInventory;
    [SerializeField] private loadgame loadgames;
    [SerializeField] private CreateRooms createRooms;
    public void OpenPlayerList()
    {
        createRooms.ListFrienddd();
        PlayerObj.SetActive(false);
        InvenBg.SetActive(false);
        SetInventory.CanOpen = false;
        Players.MoveMultiplayer = true;
        MainUI.SetActive(false);
        MultiplayerUI.SetActive(true);

        foreach (var inve in checkItemSlot.ItemInShortCut)
        {
            if (inve != null)
            {
                inve.SetActive(false);
            }
        }
    }

    public void ClosePlayerList()
    {
        for (int i = 0; i < loadgames.networkContainer.transform.childCount; i++)
        {
            Destroy(loadgames.networkContainer.transform.GetChild(i).gameObject);
        }
        PlayerObj.SetActive(true);
        InvenBg.SetActive(true);
        SetInventory.CanOpen = true;
        Players.MoveMultiplayer = false;
        MainUI.SetActive(true);
        MultiplayerUI.SetActive(false);

       
        foreach (var inve in checkItemSlot.ItemInShortCut)
        {
            if (inve != null)
            {
                inve.SetActive(true);
            }
        }
        SceneManager.LoadScene("craft");

    }


}
