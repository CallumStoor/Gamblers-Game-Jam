
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RotationUi : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    [Tooltip("You can do 360 * by the number of rotations you want in the input section")]
    [SerializeField] float fullRotationAngle = 360;

    [Header("Referances")]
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

    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;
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

        if (totalRotation > fullRotationAngle)
        {
            totalRotation = fullRotationAngle;
        }
        else if (totalRotation < 0)
        {
            totalRotation = 0;
        }

        previousAngle = currentAngle;

        _object.localRotation = Quaternion.Euler(0, 0, -totalRotation);

        turnAmount.fillAmount = Mathf.Clamp(Mathf.Abs(totalRotation) / fullRotationAngle, 0, 1);
    }
}
