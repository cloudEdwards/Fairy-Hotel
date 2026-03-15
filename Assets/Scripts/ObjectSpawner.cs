using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public GameObject[] objectPrefabs; // Array of object prefabs to spawn
    public int pilesToSpawn = 5;       // Number of piles to create
    public int objectsPerPile = 3;    // Number of objects per pile
    public float pileRadius = 0.5f;   // Radius of each pile

    private SpriteRenderer roomSpriteRenderer;

    public void Start()
    {
        Random.InitState(42); 
        // Random.InitState(System.DateTime.Now.Millisecond);

        roomSpriteRenderer = GetComponent<SpriteRenderer>();
        if (roomSpriteRenderer == null)
        {
            Debug.LogError("Room GameObject must have a SpriteRenderer to calculate bounds.");
            return;
        }

        SpawnObjectPiles();
    }

    public void SpawnObjectPiles()
    {
        Bounds roomBounds = roomSpriteRenderer.bounds;

        for (int i = 0; i < pilesToSpawn; i++)
        {
            // Randomly pick a center point for the pile within the room's bounds
            Vector2 pileCenter = new Vector2(
                Random.Range(roomBounds.min.x, roomBounds.max.x),
                Random.Range(roomBounds.min.y, roomBounds.max.y)
            );

            // Spawn objects in a circular pattern around the pile center
            for (int j = 0; j < objectsPerPile; j++)
            {
                Vector2 spawnPosition = pileCenter + Random.insideUnitCircle * pileRadius;
                int randomIndex = Random.Range(0, objectPrefabs.Length);

                Instantiate(objectPrefabs[randomIndex], spawnPosition, Quaternion.identity);
            }
        }
    }

    // Draw the spawn area as a gizmo
    public void OnDrawGizmos()
    {
        if (roomSpriteRenderer != null)
        {
            Gizmos.color = new Color(0, 1, 0, 0.3f); // Transparent green
            Gizmos.DrawCube(roomSpriteRenderer.bounds.center, roomSpriteRenderer.bounds.size);
        }
    }
}
