using UnityEngine;

[CreateAssetMenu(fileName = "SwitchScriptableObjects/ValveBlock")]
public class ValveBlock : SwitchScriptableObject
{
    public float DecreaseValue = 0.1f;

    public override void ActivateSwitch(bool isActive)
    {
        if (isActive)
        {
            InformationManager.Instance.valveUI.decreasePerSecond = DecreaseValue;
            InformationManager.Instance.TemperatureDecrease -= DecreaseValue;
        }
        else
        {
            InformationManager.Instance.valveUI.decreasePerSecond = 0;
            InformationManager.Instance.TemperatureDecrease += DecreaseValue;
        }       
    }
}
