using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UseItem : MonoBehaviour
{

    public GameObject CraftSystem3D;
    public GameObject BuildSystem;
    public GameObject HandTan;
    public GameObject Inventory, CraftUI, CheckButton;

    public GameObject playanim;

    //CraftHand
    public GameObject original;
    public Vector3 handpos;
    public Quaternion handrot;
    public Transform parent;
    public GameObject Refff;
    public GameObject Clone;

    public void Ueeee(int tan_id, int actions, int i_id, TanGramValues tanGramValues)
    {
        if (!Inventory.GetComponent<SetInventory>().see)
        {

            if (actions == 1)//การกดใช้Itemใน Inventory
            {
                CraftSystem3D.GetComponent<CraftSystem>().LoadTanGramBlueprints(tan_id, 1, 0, -2.5f,0, 0, i_id, tanGramValues);
            }
            else if (actions == 2)//WorldBuild
            {
                BuildSystem.GetComponent<Build>().SelectObject(1, 0, -2.5f,0, 0, i_id);
            }
            else if (actions == 3)//Hammer
            {
                handpos = Refff.GetComponent<Transform>().position;
                handrot = Refff.GetComponent<Transform>().rotation;
                if (Clone != null)
                {
                    Destroy(Clone);
                }
                else
                {
                    original.tag = "use";
                    Clone = Instantiate(original, handpos, handrot, parent);
                    Clone.GetComponent<SetTanGramColor>().SetColor();
                    Clone.transform.localScale = Refff.transform.localScale;
                    Clone.name = i_id.ToString();
                    Destroy(Clone.GetComponent<DestroyBuild>());
                    Destroy(Clone.GetComponent<Block>());
                    for (int i = 0; i <= 6; i++)
                    {
                        Destroy(Clone.gameObject.transform.GetChild(i).gameObject.GetComponent<CheckDestroyTangram>());

                    }


                }
                playanim.GetComponent<player>().isCraft = false;


            }
        }

    }

    public void BuildAuto(int tan_id, int actions, float PosX, float PosY,float PosZ, int Roted, int i_id, TanGramValues tanGramValues)
    {


        CraftSystem3D.GetComponent<CraftSystem>().LoadTanGramBlueprints(tan_id, 2, PosX, PosY, PosZ, Roted, i_id, tanGramValues);
       



    }

    public void bull(float PosX, float PosY, float PosZ, int Roted, int i_id)
    {


        BuildSystem.GetComponent<Build>().SelectObject(2, PosX, PosY, PosZ, Roted, i_id);
    }



}
