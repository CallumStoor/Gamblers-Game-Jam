using UnityEngine;
using UnityEngine.Events;

public class InformationManager : MonoBehaviour
{
    [SerializeField] private float powerMultiplier = 0.2f;
    [SerializeField] private float startingDemand = 10f;
    [SerializeField] private float temperatureDemandMultiplier = 0.15f;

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
        TemperatureChange(PowerGet() * Time.deltaTime * 0.8f);

        DemandChange
        (
            -(PowerGet() + TemperatureGet() * temperatureDemandMultiplier)
            * Time.deltaTime / startingDemand
        );
    }

    public void TemperatureChange(float value)
    {        
        TemperatureValue = Mathf.Clamp(TemperatureValue + value, 0, 1);
    }
    public void TemperatureSet(float value)
    {
        TemperatureValue = Mathf.Clamp(value, 0, 1);
    }
    public float TemperatureGet()
    {
        return TemperatureValue;
    }

    public void DemandChange(float value)
    {
        DemandValue = Mathf.Clamp(DemandValue + value, 0, 1);
    }
    public void DemandSet(float value)
    {
        DemandValue = Mathf.Clamp(value, 0, 1);
    }
    public float DemandGet()
    {
        return DemandValue;
    }

    public void PowerChange(float value)
    {
        PowerValue = Mathf.Clamp(PowerValue + value, 0, 1);
    }
    public void PowerSet(float value)
    {
        PowerValue = Mathf.Clamp(value, 0, 1);
    }
    public float PowerGet()
    {
        return PowerValue * powerMultiplier;
    }
}
