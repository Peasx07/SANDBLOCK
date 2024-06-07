using System.Collections;
using System.Collections.Generic;

using UnityEditor;
using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class CreateObj : MonoBehaviour
{
    public TMP_Text CortaText;
    public int Quota;
    public RectTransform Square;
    public int count;
    public GameObject[] Clone = new GameObject[5];
    public float[] DisX = new float[5];
    public float[] DisY = new float[5];

    public int[] s_id = new int[5];
    public int[] us_id = new int[5];

    public Transform Canvas;
    public GameObject Original;
    public StickerValue stickerValue;
    public Sprite StickerTexture;
    void Start()
    {
        Clone = new GameObject[Quota];
        DisX = new float[Quota];
        DisY = new float[Quota];
        CortaText.text = count + "/" + Quota;

    }

    public void CreateOriginal()
    {
        if (count < Quota)
        {

            Clone[count] = Instantiate(Original, new Vector3(0, 0, 0), Quaternion.Euler(0, 0, 0), Canvas);
            Clone[count].GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 0, 0);
            Clone[count].GetComponent<StickerValue>().s_id = stickerValue.s_id;
            Clone[count].GetComponent<StickerValue>().s_name = stickerValue.s_name;
            Clone[count].GetComponent<StickerValue>().s_image = stickerValue.s_image;
            Clone[count].GetComponent<StickerValue>().us_id = stickerValue.us_id;
            Clone[count].GetComponent<StickerValue>().count = stickerValue.count;
            Clone[count].GetComponent<Image>().sprite = StickerTexture;
            count++;
            // number[index]--;
            CortaText.text = count + "/" + Quota;
            // countTextRED.text = number[1] + "Number";
            // countTextBLUE.text = number[0] + "Number";

        }
    }

    public void SaveSticker()
    {
        for (int i = 0; i < count; i++)
        {
            if (Clone[i] != null)
            {
                DisX[i] = Clone[i].GetComponent<RectTransform>().anchoredPosition.x - Square.anchoredPosition.x;
                DisY[i] = Clone[i].GetComponent<RectTransform>().anchoredPosition.y - Square.anchoredPosition.y;
                s_id[i] = Clone[i].GetComponent<StickerValue>().s_id;
                us_id[i] = Clone[i].GetComponent<StickerValue>().us_id;
            }

            //Debug.Log(Square.GetComponent<RectTransform>().anchoredPosition);
            //Debug.Log(Clone[i].GetComponent<RectTransform>().anchoredPosition);
        }
    }
    public void LoadSticker()
    {
        for (int i = 0; i < count; i++)
        {
            Clone[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(Square.anchoredPosition.x + DisX[i], Square.anchoredPosition.y + DisY[i]);

        }
    }
}
