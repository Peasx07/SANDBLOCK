using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class CraftTangramPreview : MonoBehaviour
{
    public ItemData itemData;
    public GameObject TanGramMaster;
    [SerializeField] private GameObject[] TanGramMasterComponent = new GameObject[7];
    public float dviX = 15;
    public float dviY = 15;
    public float[] DisX = new float[7];
    public float[] DisY = new float[7];
    public float SX, SY, DMaX, DMaY, DMiX, DMiY;


    private void Awake()
    {
        for (int i = 0; i < TanGramMaster.transform.childCount; i++)
        {
            TanGramMasterComponent[i] = TanGramMaster.transform.GetChild(i).gameObject;
        }
        TanGramMaster.SetActive(false);
    }
    public void CraftPreview(ItemValue itemData)
    {

        TanGramMaster.GetComponent<Animator>().enabled = false;
        TanGramMaster.SetActive(true);

        TanGramMaster.transform.localRotation = Quaternion.identity;
        for (int i = 0; i <= 6; i++)
        {

            // rectTransforms[i].anchoredPosition = new Vector2(itemData.DistanceX[i], itemData.DistanceY[i]);
            // Vector2 anchoredPosition = rectTransforms[i].anchoredPosition;
            // Vector3 worldPosition;
            // RectTransformUtility.ScreenPointToWorldPointInRectangle(rectTransforms[i], anchoredPosition, Camera.main, out worldPosition);
            // Debug.Log("World Position: " + worldPosition);
            if (i == 6)
            {
                TanGramMasterComponent[i].transform.rotation = Quaternion.Euler(itemData.Roted[i], 270, 90);
                break;
            }

            TanGramMasterComponent[i].transform.localPosition = new Vector3(TanGramMasterComponent[6].transform.localPosition.x + (itemData.DistanceX[i] / dviX), TanGramMasterComponent[6].transform.localPosition.y + (itemData.DistanceY[i] / dviY), 0);
            TanGramMasterComponent[i].transform.rotation = Quaternion.Euler(itemData.Roted[i], 270, 90);
            // Debug.Log(AllS_id[])
        }
        TanGramMaster.GetComponent<Animator>().enabled = true;
        TanGramMaster.GetComponent<Animator>().Play("TanGramUI");


        for (int i = 0; i <= 6; i++)
        {
            if (i != itemData.point - 1)
            {
                DisX[i] = TanGramMasterComponent[i].transform.localPosition.x - TanGramMasterComponent[itemData.point - 1].transform.localPosition.x;
                DisY[i] = TanGramMasterComponent[i].transform.localPosition.y - TanGramMasterComponent[itemData.point - 1].transform.localPosition.y;
            }

        }
        DMaX = DisX.Max();
        DMaY = DisY.Max();
        DMiX = DisX.Min();
        DMiY = DisY.Min();
        TanGramMasterComponent[itemData.point - 1].transform.localPosition = new Vector3(SX, SY, 0);
        for (int i = 0; i <= 6; i++)
        {
            if (i != itemData.point - 1)
            {
                TanGramMasterComponent[i].transform.localPosition = new Vector3(TanGramMasterComponent[itemData.point - 1].transform.localPosition.x + DisX[i], TanGramMasterComponent[itemData.point - 1].transform.localPosition.y + DisY[i], 0);
            }
        }
    }

}
