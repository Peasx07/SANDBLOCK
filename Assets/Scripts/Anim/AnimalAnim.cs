using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AnimalAnimation
{
    public class AnimalAnim : MonoBehaviour
    {
        // // Transform transform;
        // public float animationDuration = 2f;
        // private float timer = 0f;
        // bool Side;

        // private void Start()
        // {
        //     // transform = this.transform;
        // }
        // private void Update()
        // {
        //     if (Side)
        //     {

        //     }
        // }
        // public Transform Trans;

        public Quaternion moveNext(Transform Trans)
        {
            // Trans.position = new Vector2(Random.Range(1, 20), Random.Range(1, 2));
            Trans.localRotation = Quaternion.Euler(Random.Range(1, 20), 0, 0);
            return Trans.localRotation;
        }
    }

}