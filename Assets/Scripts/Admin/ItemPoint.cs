using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class ItemPoint : MonoBehaviour, IPointerDownHandler
{
    public int TanIndex;
    [SerializeField] private ConfrimTangram confrimTangram;
    [SerializeField] private Color Select;
    [SerializeField] private Color UnSelect;
    public void OnPointerDown(PointerEventData eventData)
    {
        confrimTangram.TanIndex = TanIndex;
    }

    private void FixedUpdate()
    {
        if (TanIndex == confrimTangram.TanIndex)
        {
            this.GetComponent<RawImage>().color = Select;
        }
        else
        {
            this.GetComponent<RawImage>().color = UnSelect;
        }

    }
}
