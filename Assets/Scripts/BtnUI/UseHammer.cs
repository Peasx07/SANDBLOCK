using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class UseHammer : MonoBehaviour
{
    [SerializeField] private UseItem UseHammers;
    [SerializeField] private CraftSystem CraftSystem;
    [SerializeField] private SetInventory SetInventory;

    [SerializeField] private List<Sprite> items;
    [SerializeField] private Image BtnImage;
    public string[] Colors = { "#A1662F", "#5e5e5e", "#5e5e5e", "#A1662F", "#A1662F", "#A1662F", "#A1662F" };
    public int i_id;
    [HideInInspector] public bool use;
    private void FixedUpdate()
    {

        if (UseHammers.Clone != null)
        {
            BtnImage.sprite = items[1];
        }
        else
        {
            BtnImage.sprite = items[0];

        }
        if (use)
        {
            this.GetComponent<Button>().interactable = true;

        }
        else
        {
            this.GetComponent<Button>().interactable = false;

        }

    }

    public void SetUseHammers()
    {
        if (use)
        {


            if (!SetInventory.see)
            {
                CraftSystem.CraftHammer(i_id, GetComponent<TanGramValues>());

            }
        }

    }
}
