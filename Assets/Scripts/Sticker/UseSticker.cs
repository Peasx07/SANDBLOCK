using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class UseSticker : MonoBehaviour, IPointerDownHandler
{
    public StickerValue stickerValue;
    public CreateObj createObj;
    Image image;
    Sprite Sprite;
    TMP_Text CountTxt;
    private void Start()
    {
        stickerValue = this.GetComponent<StickerValue>();
        CountTxt = this.transform.GetChild(0).GetComponent<TMP_Text>();

    }
    private void FixedUpdate()
    {
        if (stickerValue.s_id != 0)
        {
            CountTxt.text = stickerValue.count.ToString();
        }


    }
    public void OnPointerDown(PointerEventData eventData)
    {
        if (stickerValue.s_id != 0)
        {
            if (stickerValue.count >= 1)
            {
                if (createObj.count < createObj.Quota)
                {
                    image = GetComponent<Image>();
                    Sprite = image.sprite;
                    createObj.stickerValue = stickerValue;
                    createObj.StickerTexture = Sprite;
                    createObj.CreateOriginal();
                    stickerValue.count--;
                }

                Debug.Log(stickerValue.s_name);
            }
        }
    }
}
