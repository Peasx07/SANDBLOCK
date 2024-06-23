using System.Collections;
using System.Collections.Generic;

using UnityEditor;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;


public class CreateObj : MonoBehaviour
{
    public TMP_Text CortaText;
    public RectTransform Square;
    public int count;
    public List<GameObject> Clone;
    public List<float> DisX;
    public List<float> DisY;
    public List<float> Scale;
    public List<int> Roted;

    public List<int> us_id;
    public List<int> s_id;
    public List<int> s_type;

    public Transform Canvas;
    public GameObject Original;
    public StickerValue stickerValue;
    public Sprite StickerTexture;
    void Start()
    {
        //     Clone = new GameObject[Quota];
        //     DisX = new float[Quota];
        //     DisY = new float[Quota];
        CortaText.text = count.ToString();

    }

    public void CreateOriginal()
    {

        Clone.Add(Instantiate(Original, new Vector3(0, 0, 0), Quaternion.Euler(0, 0, 0), Canvas));
        if (Clone[count] != null)
        {


            Clone[count].GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 0, 0);
            Clone[count].GetComponent<StickerValue>().s_id = stickerValue.s_id;
            Clone[count].GetComponent<StickerValue>().s_name = stickerValue.s_name;
            Clone[count].GetComponent<StickerValue>().s_image = stickerValue.s_image;
            Clone[count].GetComponent<StickerValue>().us_id = stickerValue.us_id;
            Clone[count].GetComponent<StickerValue>().count = stickerValue.count;
            Clone[count].GetComponent<StickerValue>().type = stickerValue.type;
            Clone[count].GetComponent<Image>().sprite = StickerTexture;
            count++;
        }
        // number[index]--;
        CortaText.text = count.ToString();
        // countTextRED.text = number[1] + "Number";
        // countTextBLUE.text = number[0] + "Number";


    }

    public void SaveSticker()
    {
        DisX.Clear();
        DisY.Clear();
        Roted.Clear();
        Scale.Clear();
        s_id.Clear();
        us_id.Clear();
        s_type.Clear();
        for (int i = 0; i < count; i++)
        {
            if (Clone[i] != null)
            {
                DisX.Add(Clone[i].GetComponent<RectTransform>().anchoredPosition.x - Square.anchoredPosition.x);
                DisY.Add(Clone[i].GetComponent<RectTransform>().anchoredPosition.y - Square.anchoredPosition.y);
                Scale.Add(Clone[i].GetComponent<RectTransform>().localScale.x);
                Roted.Add((int)Clone[i].GetComponent<RectTransform>().eulerAngles.z);

                s_id.Add(Clone[i].GetComponent<StickerValue>().s_id);
                s_type.Add(Clone[i].GetComponent<StickerValue>().type);
                us_id.Add(Clone[i].GetComponent<StickerValue>().us_id);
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
