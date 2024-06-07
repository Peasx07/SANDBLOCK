using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;

public class CraftTangram : MonoBehaviour
{
    public int[] i_id;
    public int Length;
    [SerializeField] private int TanVal;
    [SerializeField] private TMP_Text TanValText, TanValTextCraft;
    public GameObject Inventory, CraftUI, CheckButton, mainui, TangramUI, ColorUI, StickerUI, AdminMenu;
    [SerializeField] private ChekObject chekObject;
    [SerializeField] private UseHammer useHammer;
    [SerializeField] private CreateObj CreateSticker;

    public void init()
    {
        i_id = new int[Length];
        for (int i = 0; i < Length; i++)
        {
            i_id[i] = 0;
        }
    }

    public void AddItem(int i_idIn)
    {
        for (int i = 0; i < Length; i++)
        {
            if (i_id[i] == 0)
            {
                i_id[i] = i_idIn;
                break;
            }
        }
    }

    public void SetValsss()
    {
        TanVal = 0;
        for (int i = 0; i < Length; i++)
        {
            if (i_id[i] != 0)
            {
                TanVal += 1;

            }
        }
        TanValText.text = TanVal + " จำนวน";

    }

    public void CraftTanGramssss()
    {
        for (int i = 0; i < Length; i++)
        {
            if (i_id[i] != 0)
            {
                if (!useHammer.use)
                {
                    chekObject.LoadBlueprints();
                }
                // CheckButton.name = i_id[i].ToString();
                if (chekObject.i_id == 0)
                {
                    CreateSticker.count = 0;
                    CreateSticker.CortaText.text = CreateSticker.count + "/" + CreateSticker.Quota;

                    for (int j = 0; j < CreateSticker.Quota; j++)
                    {
                        if (CreateSticker.Clone[j] != null)
                        {
                            Destroy(CreateSticker.Clone[j].gameObject);
                            CreateSticker.DisX = new float[5];
                            CreateSticker.DisY = new float[5];
                            CreateSticker.s_id = new int[5];
                            CreateSticker.us_id = new int[5];
                        }
                    }
                    TangramUI.SetActive(true);
                    ColorUI.SetActive(false);
                    StickerUI.SetActive(false);
                    chekObject.ResetColor();
                    
                    for (int j = 0; j < 7; j++)
                    {
                        chekObject.ObObj[j].GetComponent<Triangle>().enabled = true;
                        chekObject.ObObj[j].GetComponent<SetColor>().CanSetColor = false;
                    }

                    chekObject.i_id = i_id[i];
                    i_id[i] = 0;
                    TanValTextCraft.text = TanVal + " จำนวน";
                    Inventory.SetActive(false);
                    mainui.SetActive(false);
                    CraftUI.SetActive(true);
                    chekObject.ResetTanGram();

                }
                Debug.Log(i);

                break;
            }
        }
        if (chekObject.i_id != 0)
        {
            TanValTextCraft.text = TanVal + " จำนวน";
            Inventory.SetActive(false);
            mainui.SetActive(false);
            CraftUI.SetActive(true);
        }
        if(PlayerPrefs.GetString("role") == "admin"){
            AdminMenu.SetActive(true);
        }else{
            AdminMenu.SetActive(false);
        
        }
    }


}
