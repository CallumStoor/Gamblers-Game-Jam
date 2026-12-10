using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu (menuName = "Infomation Event")]
public class InfomationEvent : ScriptableObject
{
    List<InfomationEventListener> listeners = new List<InfomationEventListener>();
    public void TriggerEvent(float value)
    {
        for (int i = 0; i < listeners.Count; i++)
        {
            listeners[i].OnEventTrigger(value);
        }
    }

    public void AddListener(InfomationEventListener listener)
    {
        listeners.Add(listener);
    }

    public void RemoveListener(InfomationEventListener listener)
    {
        listeners.Remove(listener);
    }

}
