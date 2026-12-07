
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RotationUi : MonoBehaviour, IDragHandler, IPointerDownHandler
{
    [SerializeField] Image turnAmount;
    [SerializeField] RectTransform _object;
    [SerializeField] Canvas canvas;

    private float previousAngle;
    private float totalRotation;
    private bool isDragging;

    public void OnDrag(PointerEventData eventData)
    {
        RotateObject(eventData);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        RotateObject(eventData);
    }

    private void RotateObject(PointerEventData eventData)
    {
        Vector2 localPointerPosition;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _object.parent as RectTransform,
            eventData.position,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : canvas.worldCamera,
            out localPointerPosition
        );

        Vector2 direction = localPointerPosition - _object.anchoredPosition;

        float currentAngle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;

        if (!isDragging)
        {
            previousAngle = currentAngle;
            isDragging = true;
            return;
        }

        float angleDifference = Mathf.DeltaAngle(previousAngle, currentAngle);

        totalRotation += angleDifference;

        previousAngle = currentAngle;

        _object.localRotation = Quaternion.Euler(0, 0, -totalRotation);

        turnAmount.fillAmount = Mathf.Clamp01(Mathf.Abs(totalRotation) / 360f);
    }
}
