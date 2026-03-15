using UnityEngine;

public class SmoothMouseCamera : MonoBehaviour
{
    public float moveSpeed = 5f; // Speed at which the camera moves
    public float edgeThreshold = 50f; // Distance from the screen edge to start moving the camera
    public Transform room; // The room the camera should stay within

    private Vector3 roomMinBounds;
    private Vector3 roomMaxBounds;
    private Camera mainCamera;

    public void Start()
    {
        // Get the Camera component
        mainCamera = Camera.main;

        // Calculate the room bounds from the SpriteRenderer
        if (room.TryGetComponent(out SpriteRenderer roomSpriteRenderer))
        {
            Bounds roomBounds = roomSpriteRenderer.bounds;
            roomMinBounds = roomBounds.min;
            roomMaxBounds = roomBounds.max;
        }
        else
        {
            Debug.LogError("The room must have a SpriteRenderer component.");
        }
    }

    public void Update()
    {
        Vector3 mousePosition = Input.mousePosition;

        // Get the movement direction based on mouse position near screen edges
        Vector3 moveDirection = Vector3.zero;

        if (mousePosition.x < edgeThreshold)
            moveDirection.x = -1;
        else if (mousePosition.x > Screen.width - edgeThreshold)
            moveDirection.x = 1;

        if (mousePosition.y < edgeThreshold)
            moveDirection.y = -1;
        else if (mousePosition.y > Screen.height - edgeThreshold)
            moveDirection.y = 1;

        // Move the camera smoothly in the calculated direction
        Vector3 targetPosition = transform.position + moveDirection * moveSpeed * Time.deltaTime;

        // Constrain the camera within the room bounds
        Vector3 cameraHalfSize = GetCameraHalfSize();
        targetPosition.x = Mathf.Clamp(targetPosition.x, roomMinBounds.x + cameraHalfSize.x, roomMaxBounds.x - cameraHalfSize.x);
        targetPosition.y = Mathf.Clamp(targetPosition.y, roomMinBounds.y + cameraHalfSize.y, roomMaxBounds.y - cameraHalfSize.y);

        // Apply the new position
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * moveSpeed);
    }

    private Vector3 GetCameraHalfSize()
    {
        float cameraHeight = mainCamera.orthographicSize;
        float cameraWidth = cameraHeight * mainCamera.aspect;

        return new Vector3(cameraWidth, cameraHeight, 0);
    }

    // Draw the room bounds for debugging
    public void OnDrawGizmos()
    {
        if (room != null && room.TryGetComponent(out SpriteRenderer roomSpriteRenderer))
        {
            Gizmos.color = new Color(0, 0, 1, 0.03f); // Transparent blue
            Gizmos.DrawCube(roomSpriteRenderer.bounds.center, roomSpriteRenderer.bounds.size);
        }
    }
}
