using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerControls : MonoBehaviour
{
    public float clickValue = 0.01f;
    [SerializeField] private Animator animator;


    public void OnJump(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }

        InformationManager.Instance.TemperatureChange(-clickValue);
        animator.SetTrigger("click");
    }
}
