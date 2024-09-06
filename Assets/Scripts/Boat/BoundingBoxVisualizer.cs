using UnityEngine;

public class BoundingBoxVisualizer : MonoBehaviour
{
    private Bounds bounds;

    void Start()
    {
        // Check if the object has a Renderer (e.g., MeshRenderer)
        Renderer renderer = GetComponentInChildren<Renderer>();
        if (renderer != null)
        {
            bounds = renderer.bounds;
        }
        else
        {
            // Check if it has a Collider
            Collider collider = GetComponentInChildren<Collider>();
            if (collider != null)
            {
                bounds = collider.bounds;
            }
        }

        if (bounds != null)
        {
            Debug.Log("Bounds Center: " + bounds.center);
            Debug.Log("Bounds Size: " + bounds.size);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (bounds != null)
        {
            // Draw the bounding box for visualization in the editor
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(bounds.center, bounds.size);
        }
    }
}
