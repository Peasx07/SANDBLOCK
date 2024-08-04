using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SocketIO;

namespace Project.Networking
{


    public class TangramControler : MonoBehaviour
    {

        [SerializeField] private loadgame loadgame;
        [SerializeField] private JoinRooms joinRooms;
        [SerializeField] private SocketIOComponent socket;
        private tangramvalues tanval;
        [ReadOnly][SerializeField] private bool MultiPlayerMode;
        [ReadOnly][SerializeField] private bool isAnimal;
        [ReadOnly][SerializeField] private Vector3 oldpos;
        [ReadOnly][SerializeField] private Vector3 oldrod;


        // Start is called before the first frame update
        void Start()
        {
            tanval = new tangramvalues();

            oldpos = this.transform.localPosition;
            if (loadgame.RoomsID != "")
            {
                MultiPlayerMode = true;
            }
            int tanaction = this.gameObject.GetComponent<TanGramValues>().TanAction;
            if (tanaction == 5 || tanaction == 6)
            {
                isAnimal = true;
            }
        }

        // Update is called once per frame
        void Update()
        {
            if ((this.transform.localPosition != oldpos || this.transform.localEulerAngles != oldrod) && MultiPlayerMode)
            {
                if (isAnimal && joinRooms.isHost)
                {
                    SendData();

                }
                else if (!isAnimal)
                {
                    SendData();

                }
            }
        }
        private void SendData()
        {
            tanval.roomId = loadgame.RoomsID;
            tanval.id = this.gameObject.name;
            tanval.x = this.transform.localPosition.x;
            tanval.y = this.transform.localPosition.y;
            tanval.z = this.transform.localPosition.z;
            tanval.rx = this.transform.localEulerAngles.x;
            tanval.ry = this.transform.localEulerAngles.y;
            tanval.rz = this.transform.localEulerAngles.z;

            socket.Emit("updateComponentPosition", new JSONObject(JsonUtility.ToJson(tanval)));


            oldpos = this.transform.localPosition;
            oldrod = this.transform.localEulerAngles;
        }
    }
}
