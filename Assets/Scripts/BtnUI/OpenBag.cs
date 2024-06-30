using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OpenBag : MonoBehaviour
{
    [SerializeField] private SetInventory setInventory;
    [SerializeField] private List<Sprite> items;
    [SerializeField] private Image BtnImage;
    [SerializeField] private GameObject UiCam, MainCam, LightUI, LightMain;
    [SerializeField] private Canvas InvenCanvas;
    private void FixedUpdate()
    {

        if (setInventory.see)
        {
            InvenCanvas.renderMode = RenderMode.ScreenSpaceCamera;
            UiCam.SetActive(true);
            LightUI.SetActive(true);
            LightMain.SetActive(false);
            MainCam.SetActive(false);
            BtnImage.sprite = items[1];
        }
        else
        {
            InvenCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            MainCam.SetActive(true);
            LightUI.SetActive(false);
            LightMain.SetActive(true);
            UiCam.SetActive(false);

            BtnImage.sprite = items[0];

        }

    }
}
