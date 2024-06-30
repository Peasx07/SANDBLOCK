using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetInventory : MonoBehaviour
{
    [HideInInspector] public bool see, DropOnSlot = false, CanOpen = true;
    [SerializeField] private CheckItemSlot ItemSlots;
    [SerializeField] private GameObject BG;
    RectTransform rec;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            if (CanOpen)
            {

                OpenBag();
            }
        }
    }

    public void OpenBag()
    {
        see = !see;
        ItemSlots = ItemSlots.GetComponent<CheckItemSlot>();
        BG.SetActive(!BG.activeSelf);
        for (int i = 0; i < ItemSlots.Slot.Length; i++)
        {

            if (i >= 3)
            {
                ItemSlots.Slot[i].SetActive(!ItemSlots.Slot[i].activeSelf);
            }
            if (ItemSlots.Itemes[i] != null)
            {
                rec = ItemSlots.Itemes[i].GetComponent<RectTransform>();
                // Debug.Log(Itemes[i].GetComponent<RectTransform>());

                for (int n = 3; n < ItemSlots.Slot.Length; n++)
                {
                    if (rec.anchoredPosition == ItemSlots.Slot[n].GetComponent<RectTransform>().anchoredPosition)
                    {
                        ItemSlots.Itemes[i].SetActive(!ItemSlots.Itemes[i].activeSelf);
                    }
                }
            }
        }
    }

}
