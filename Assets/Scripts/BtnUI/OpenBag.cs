using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OpenBag : MonoBehaviour
{
    [SerializeField] private SetInventory setInventory;
    [SerializeField] private List<Sprite> items;
    [SerializeField] private Image BtnImage;
    private void FixedUpdate()
    {

        if (setInventory.see)
        {
            BtnImage.sprite = items[1];
        }
        else
        {
            BtnImage.sprite = items[0];

        }

    }
}
