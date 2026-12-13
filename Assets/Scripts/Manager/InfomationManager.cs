
using UnityEngine;

public class InformationManager : MonoBehaviour
{
    [Header("Values")]
    [SerializeField] private float powerMultiplier = 0.2f;
    [SerializeField] private float startingDemand = 10f;
    [SerializeField] private float temperatureDemandMultiplier = 0.15f;

    [Header("Referances")]
    public RotationUi valveUI;
    public float TemperatureDecrease = 0;

    private float TemperatureValue = 0;
    private float DemandValue = 1;
    private float PowerValue = 0;

    private float SliderPowerMaximum = 0.8845f;
    private float rotationPowerMaximum = 0.1155f;
    private float SliderPowerValue;
    private float RotationPowerValue;
    private float PowerCap = 0;

    private InfomationUI infomationUI;

    public static InformationManager Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        infomationUI = GetComponent<InfomationUI>();
    }

    private void Start()
    {
        TemperatureSet(0.8f);
        SliderPowerSet(0);
        RotationPowerSet(0);
        DemandSet(1);
        TemperatureDecrease = 1;
    }

    private void Update()
    {
        TemperatureValue = Mathf.Clamp01(TemperatureValue + (PowerGet() * TemperatureDecrease * Time.deltaTime * 0.8f));
        infomationUI.UpdateTempeture(TemperatureValue);

        DemandValue = Mathf.Clamp01(
            DemandValue + (
                -(PowerGet() + (PowerGet() > 0 ? TemperatureGet() * temperatureDemandMultiplier : 0f))
                * Time.deltaTime / startingDemand
            )
        );
        infomationUI.UpdateDemand(DemandValue);
    }

    public float PredictPowerAtMax(float seconds)
    {
        float maxDemandDecrease =
            (powerMultiplier + 0.9f * temperatureDemandMultiplier)
            * seconds / startingDemand;

        return Mathf.Clamp01(DemandValue - maxDemandDecrease);
    }

    // -- Temperature Functions --//
    public void TemperatureChange(float value)
    {
        TemperatureValue = Mathf.Clamp(TemperatureValue + value, 0, 1);
        InfomationEvent.Instance.TempetureEvent.Invoke(TemperatureValue);
    }
    public void TemperatureSet(float value)
    {
        TemperatureValue = Mathf.Clamp01(value);
        InfomationEvent.Instance.TempetureEvent.Invoke(TemperatureValue);
    }
    public float TemperatureGet()
    {
        return TemperatureValue;
    }

    // -- Demand Functions --//
    public void DemandChange(float value)
    {
        DemandValue = Mathf.Clamp01(DemandValue + value);
        InfomationEvent.Instance.DemandEvent.Invoke(DemandValue);
    }
    public void DemandSet(float value)
    {
        DemandValue = Mathf.Clamp01(value);
        InfomationEvent.Instance.DemandEvent.Invoke(DemandValue);
    }
    public float DemandGet()
    {
        return DemandValue;
    }

    // -- Power Functions --//
    public void SliderPowerSet(float value)
    {
        SliderPowerValue = Mathf.Clamp01(value) * SliderPowerMaximum - PowerCap;
        UpdatePowerValue();
    }
    public void RotationPowerSet(float value)
    {
        RotationPowerValue = Mathf.Clamp01(value) * rotationPowerMaximum;
        UpdatePowerValue();
    }
    public void UpdatePowerValue()
    {
        PowerValue = Mathf.Clamp01(SliderPowerValue + RotationPowerValue);
        InfomationEvent.Instance.PowerEvent.Invoke(PowerValue);
    }
    public void PowerOutputCap(float value)
    {
        PowerCap = value;
    }
    public float PowerGet()
    {
        return PowerValue * powerMultiplier;
    }
}
