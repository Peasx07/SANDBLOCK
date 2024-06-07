using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetInventory : MonoBehaviour
{
    [HideInInspector] public bool see;
    public GameObject ItemSlots;
    CheckItemSlot ItS;
    public GameObject BG;
    RectTransform rec;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {

            OpenBag();
        }
    }

    public void OpenBag()
    {
        see = !see;
        ItS = ItemSlots.GetComponent<CheckItemSlot>();
        BG.SetActive(!BG.activeSelf);
        for (int i = 0; i < ItS.Slot.Length; i++)
        {

            if (i >= 3)
            {
                ItS.Slot[i].SetActive(!ItS.Slot[i].activeSelf);
            }
            if (ItS.Itemes[i] != null)
            {
                rec = ItS.Itemes[i].GetComponent<RectTransform>();
                // Debug.Log(Itemes[i].GetComponent<RectTransform>());

                for (int n = 3; n < ItS.Slot.Length; n++)
                {
                    if (rec.anchoredPosition == ItS.Slot[n].GetComponent<RectTransform>().anchoredPosition)
                    {
                        ItS.Itemes[i].SetActive(!ItS.Itemes[i].activeSelf);
                    }
                }
            }
        }
    }

}
