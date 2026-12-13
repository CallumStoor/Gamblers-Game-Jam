using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerControls : MonoBehaviour
{
    public float clickValue = 0.01f;
    [HideInInspector] public bool doesReduce = false;
    [SerializeField] private Animator animator;
    [SerializeField] private Slider slider;


    public void OnJump(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }

        InformationManager.Instance.TemperatureChange(-clickValue);

        if (doesReduce)
        {
            slider.value -= Mathf.Clamp01(clickValue * 2);
        }
        animator.SetTrigger("click");
    }
}
