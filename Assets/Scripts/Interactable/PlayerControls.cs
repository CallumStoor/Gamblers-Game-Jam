using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControls : MonoBehaviour
{
    [SerializeField] private float clickValue = 0.01f;
    [SerializeField] private InformationManager infoManger;

    public void OnJump(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }

        infoManger.TemperatureChange(-clickValue);
    }
}
