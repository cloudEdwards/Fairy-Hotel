using UnityEngine;

public class DraggableObject : MonoBehaviour
{
    private bool isDragging = false;
    private Vector3 offset;

    public void OnMouseDown()
    {
        if (GetComponent<DustableObject>()?.isClean == true) // Allow drag only when clean
        {
            isDragging = true;
            offset = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
    }

    public void OnMouseUp()
    {
        isDragging = false;
    }

    public void Update()
    {
        if (isDragging)
        {
            Vector3 newPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition) + offset;
            newPosition.z = 0; // Ensure object stays on the same plane
            transform.position = newPosition;
        }
    }
}
