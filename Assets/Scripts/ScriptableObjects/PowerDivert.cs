using UnityEngine;

[CreateAssetMenu(fileName = "SwitchScriptableObjects/PowerDivert")]
public class PowerDivert : SwitchScriptableObject
{
    public float increaseAmount = 0.005f;

    public override void ActivateSwitch(bool isActive)
    {
        PlayerControls playerControls = GameObject.FindWithTag("Player").GetComponent<PlayerControls>();

        if (isActive)
        {
            playerControls.clickValue += increaseAmount;
        }
        else
        {
            playerControls.clickValue = 0.01f;            
        }
        playerControls.doesReduce = isActive;
    }
}
