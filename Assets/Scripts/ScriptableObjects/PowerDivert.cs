using UnityEngine;

[CreateAssetMenu(fileName = "SwitchScriptableObjects/PowerDivert")]
public class PowerDivert : SwitchScriptableObject
{
    public float DecreaseValue = 0.1f;

    public override void ActivateSwitch(bool isActive)
    {
        if (isActive)
        {
            InformationManager.Instance.valveUI.decreasePerSecond = DecreaseValue;
            InformationManager.Instance.TemperatureDecrease = 1 - DecreaseValue;
        }
        else
        {
            InformationManager.Instance.valveUI.decreasePerSecond = 0;
            InformationManager.Instance.TemperatureDecrease = 1;
        }       
    }
}
