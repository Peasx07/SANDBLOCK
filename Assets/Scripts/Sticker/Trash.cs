using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Trash : MonoBehaviour, IDropHandler
{
    public CreateObj createObj;
    public List<StickerValue> stickerValue;
    public void OnDrop(PointerEventData eventData)
    {
        Debug.Log("DropSlot");
        if (eventData.pointerDrag != null)
        {
            print("rrrrsdsd");

        }
        else
        {
            Debug.Log("Can't Drop");
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("DDDDDDD");

    }

    public void Deleats()
    {
        var cl = createObj.Clone;
        foreach (var c in cl)
        {
            foreach (var st in stickerValue)
            {
                if (c.GetComponent<StickerValue>().type == 1)
                {

                    if (c.GetComponent<StickerValue>().us_id == st.us_id)
                    {
                        st.count += 1;

                        continue;
                    }
                }
            }
            Destroy(c);
        }
        createObj.Clone.Clear();

    }

}