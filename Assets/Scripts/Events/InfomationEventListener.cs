using UnityEngine;
using UnityEngine.Events;

public class InfomationEventListener : MonoBehaviour
{
    public InfomationEvent infomationEvent;
    public UnityEvent<float> onEventTriggered;

    void OnEnable()
    {
        infomationEvent.AddListener(this);
    }

    void OnDisable()
    {
        infomationEvent.RemoveListener(this);
    }

    public void OnEventTrigger(float value)
    {
        onEventTriggered.Invoke(value);
    }
}
