using UnityEngine;

public class ColorChange : MonoBehaviour
{
    [SerializeField] private Color color;
    public bool doesChange = false;

    private Color originalColor = Color.black;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (doesChange)
        {
            //spriteRenderer
        }
    }
}
