using UnityEngine;
using UnityEngine.UI;

public class ColorChange : MonoBehaviour
{
    [SerializeField] private float timeToChange = 3f;
    [SerializeField] private float minAlpha = 0f;
    [SerializeField] private float maxAlpha = 1f;

    public bool isFadeActive;

    private Image image;
    private bool fadingIn = true;

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    private void Update()
    {
        if (isFadeActive)
        {
            float targetAlpha = fadingIn ? maxAlpha : minAlpha;

            Color color = image.color;

            color.a = Mathf.MoveTowards(
                color.a,
                targetAlpha,
                Time.deltaTime / timeToChange
            );

            image.color = color;

            if (Mathf.Approximately(color.a, targetAlpha))
            {
                fadingIn = !fadingIn;
            }
        }
    }
}
