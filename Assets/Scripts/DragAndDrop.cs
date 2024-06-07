using UnityEngine;
using UnityEngine.EventSystems;

public interface ICustomDrag
{
    void OnCurrentDrag(PointerEventData eventData);
}

public class DragAndDrop : MonoBehaviour, IDragHandler
{
    [SerializeField] GameObject objectToInteractWith;
    private ICustomDrag onDrag;

    void Start()
    {
        onDrag = objectToInteractWith.GetComponent<ICustomDrag>();
    }

    public void OnDrag(PointerEventData eventData)
    {
        onDrag.OnCurrentDrag(eventData);
    }
}
