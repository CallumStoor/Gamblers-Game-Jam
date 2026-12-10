using UnityEngine;

public class InformationManager : MonoBehaviour
{
    [Header("Values")]
    [SerializeField] private float powerMultiplier = 0.2f;
    [SerializeField] private float startingDemand = 10f;
    [SerializeField] private float temperatureDemandMultiplier = 0.15f;

    [Header("Event Referances")]
    [SerializeField] private InfomationEvent tempetureEvent;
    [SerializeField] private InfomationEvent powerEvent;
    [SerializeField] private InfomationEvent demandEvent;

    private float TemperatureValue;
    private float DemandValue = 1;
    private float PowerValue;


    public static InformationManager Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Update()
    {
        TemperatureValue = Mathf.Clamp(TemperatureValue + (PowerGet() * Time.deltaTime * 0.8f), 0, 1);

        DemandValue = Mathf.Clamp
            (DemandValue + (
            -(PowerGet() + TemperatureGet() * temperatureDemandMultiplier) * Time.deltaTime / startingDemand
            ), 0, 1);
    }

    public void TemperatureChange(float value)
    {
        TemperatureValue = Mathf.Clamp(TemperatureValue + value, 0, 1);
        tempetureEvent.TriggerEvent(TemperatureValue);
    }
    public void TemperatureSet(float value)
    {
        TemperatureValue = Mathf.Clamp(value, 0, 1);
        tempetureEvent.TriggerEvent(TemperatureValue);
    }
    public float TemperatureGet()
    {
        return TemperatureValue;
    }

    public void DemandChange(float value)
    {
        DemandValue = Mathf.Clamp(DemandValue + value, 0, 1);
        demandEvent.TriggerEvent(DemandValue);
    }
    public void DemandSet(float value)
    {
        DemandValue = Mathf.Clamp(value, 0, 1);
        demandEvent.TriggerEvent(DemandValue);
    }
    public float DemandGet()
    {
        return DemandValue;
    }

    public void PowerChange(float value)
    {
        PowerValue = Mathf.Clamp(PowerValue + value, 0, 1);
        powerEvent.TriggerEvent(PowerValue);
    }
    public void PowerSet(float value)
    {
        PowerValue = Mathf.Clamp(value, 0, 1);
        powerEvent.TriggerEvent(PowerValue);
    }
    public float PowerGet()
    {
        return PowerValue * powerMultiplier;
    }
}
