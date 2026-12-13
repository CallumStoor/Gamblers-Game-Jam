using UnityEngine;
using UnityEngine.Events;

public class InfomationEvent : MonoBehaviour
{
    [HideInInspector] public UnityEvent<float> TempetureEvent = new();
    [HideInInspector] public UnityEvent<float> PowerEvent = new();
    [HideInInspector] public UnityEvent<float> DemandEvent = new();

    [HideInInspector] public UnityEvent GoalReached = new();
    [HideInInspector] public UnityEvent TimerEnd = new();
    [HideInInspector] public UnityEvent GameEnded = new();

    public static InfomationEvent Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
}
