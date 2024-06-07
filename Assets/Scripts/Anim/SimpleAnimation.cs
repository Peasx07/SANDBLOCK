using System.Collections;
using UnityEngine;

public class SimpleAnimation : MonoBehaviour
{
    public Transform targetObject, targetObject2;
    public Transform initialObject;
    public float animationDuration = 2f;
    [SerializeField] private Vector3[] targetPosition, targetPosition2;

    [SerializeField] private Vector3[] initialPosition;
    [SerializeField] private Quaternion[] initialRoted;
    [SerializeField] private Quaternion[] targetRoted, targetRoted2;
    private float timer = 0f;
    public bool a, transitioning;
    void Start()
    {
        targetObject.position = targetObject2.position;
        initialObject.position = targetObject2.position;

        transitioning = true;
        for (int i = 0; i <= 6; i++)
        {
            targetPosition[i] = targetObject.transform.GetChild(i).position;
            targetRoted[i] = targetObject.transform.GetChild(i).rotation;

            targetPosition2[i] = targetObject2.transform.GetChild(i).position;
            targetRoted2[i] = targetObject2.transform.GetChild(i).rotation;

            initialPosition[i] = initialObject.transform.GetChild(i).position;
            initialRoted[i] = initialObject.transform.GetChild(i).rotation;

        }

    }

    void Update()
    {

        if (transitioning)
        {
            timer += Time.deltaTime;


            float t = Mathf.Clamp01(timer / animationDuration);

            for (int i = 0; i <= 6; i++)
            {
                if (!a)
                {
                    targetObject2.transform.GetChild(i).position = Vector3.Lerp(initialPosition[i], targetPosition[i], t);
                    targetObject2.transform.GetChild(i).rotation = Quaternion.Lerp(initialRoted[i], targetRoted[i], t);

                }
                else
                {
                    targetObject2.transform.GetChild(i).position = Vector3.Lerp(targetPosition[i], targetPosition2[i], t);
                    targetObject2.transform.GetChild(i).rotation = Quaternion.Lerp(targetRoted[i], targetRoted2[i], t);

                }

            }


            if (timer >= animationDuration)
            {
                if (a)
                {
                    enabled = false;
                    timer = 0f;
                    a = false;

                }
                else
                {
                    transitioning = false;
                    StartCoroutine(CraftAnim());

                }

            }
        }
    }
    IEnumerator CraftAnim()
    {

        yield return new WaitForSeconds(.4f);
        a = true;
        timer = 0f;
        transitioning = true;

    }
}
