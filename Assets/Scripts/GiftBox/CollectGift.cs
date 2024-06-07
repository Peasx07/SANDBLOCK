using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CreateItem;

public class CollectGift : MonoBehaviour
{
    [SerializeField] private GameObject GiftBox;
    [SerializeField] private CheckItemSlot CheckItemSlot;
    [SerializeField] private CraftTangram CraftTangram;
    CraftItem craftItems = new CraftItem();

    bool Collect;

    private void OnTriggerEnter(Collider other)
    {
        if (!Collect)
        {
            Collect = true;
            StartCoroutine(craftItems.Insertss(8, 2, 0f, 0f, 0f, 0f, CraftingCallback));

        }



    }
    private void CraftingCallback(bool success)
    {
        if (success)
        {

            CheckItemSlot.LoadVallssss();
            Destroy(GiftBox);
          
        }
    }
}
