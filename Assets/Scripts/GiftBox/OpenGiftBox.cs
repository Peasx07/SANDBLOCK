using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenGiftBox : MonoBehaviour
{
    [SerializeField] private Animator BoxAnim;
    private Renderer renderers;
    [SerializeField] private GameObject Bpinit, BpDis;
    [SerializeField] private float timer = 0f, animationDuration = .2f;
    [SerializeField] private bool showss;
    

    // Start is called before the first frame update
    void Start()
    {

        renderers = GetComponent<Renderer>();
    }

    private void OnMouseDown()
    {
        if (!showss)
        {
            Destroy(this.GetComponent<BoxCollider>());
            BoxAnim.Play("opengift");
            Invoke("ShowBp", 2);
        }
        Debug.Log("Click");


    }
    void Update()
    {
        if (showss)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / animationDuration);

            Bpinit.transform.position = Vector3.Lerp(Bpinit.transform.position, BpDis.transform.position, timer);
            Bpinit.transform.rotation = Quaternion.Lerp(Bpinit.transform.rotation, BpDis.transform.rotation, timer);
        }
        if (timer >= animationDuration)
        {
            showss = false;
            Destroy(this.gameObject);
        }
      
    }
    void ShowBp()
    {
        Bpinit.SetActive(true);

        showss = true;
    }

   
}
