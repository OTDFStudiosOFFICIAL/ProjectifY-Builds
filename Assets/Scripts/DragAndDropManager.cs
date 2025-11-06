using UnityEngine;

public class DragAndDropManager : MonoBehaviour
{
    private Vector3 offset;
    private Camera cam;
    private bool isDragging = false;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        // On mouse down: start dragging if we clicked this object
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos2D = cam.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePos2D, Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                isDragging = true;
                Vector3 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
                offset = transform.position - new Vector3(mousePos.x, mousePos.y, transform.position.z);
            }
        }

        // On mouse up: stop dragging
        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        // While dragging: move object
        if (isDragging)
        {
            Vector3 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
            transform.position = new Vector3(mousePos.x, mousePos.y, transform.position.z) + offset;
        }
    }
}
