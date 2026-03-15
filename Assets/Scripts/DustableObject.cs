using UnityEngine;

public class DustableObject : MonoBehaviour
{
    public Sprite dustySprite; // The dusty sprite
    public Sprite cleanSprite; // The clean sprite
    private SpriteRenderer spriteRenderer;
    public bool isClean = false;

    public void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = dustySprite;
    }

    public void OnMouseDown()
    {
        if (!isClean)
        {
            CleanObject();
        }
    }

    public void CleanObject()
    {
        isClean = true;
        spriteRenderer.sprite = cleanSprite;
    }
}
