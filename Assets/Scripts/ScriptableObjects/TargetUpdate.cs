using UnityEngine;

[CreateAssetMenu(fileName = "SwitchScriptableObjects/TargetUpdate")]
public class TargetUpdate : SwitchScriptableObject
{

    public override void ActivateSwitch(bool isActive)
    {
        InfomationEvent.Instance.GoalReached.Invoke();
    }

}
