using UnityEngine;

[CreateAssetMenu(fileName = "SwitchScriptableObjects/PowerDivert")]
public class PowerDivert : SwitchScriptableObject
{
    public float increaseAmount = 0.005f;

    public override void ActivateSwitch(bool isActive)
    {
        if (isActive)
        {
            GameObject.FindWithTag("Player").GetComponent<PlayerControls>().clickValue += increaseAmount;
            InformationManager.Instance.PowerOutputCap(increaseAmount * 20);
            InformationManager.Instance.UpdatePowerValue();
        }
        else
        {
            GameObject.FindWithTag("Player").GetComponent<PlayerControls>().clickValue = 0.01f;
            InformationManager.Instance.PowerOutputCap(0);
            InformationManager.Instance.UpdatePowerValue();
        }
        
    }
}
