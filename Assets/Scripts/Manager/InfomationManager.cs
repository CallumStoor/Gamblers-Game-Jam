using UnityEngine;

public class InformationManager : MonoBehaviour
{
    [Header("Values")]
    [SerializeField] private float powerMultiplier = 0.2f;
    [SerializeField] private float startingDemand = 10f;
    [SerializeField] private float temperatureDemandMultiplier = 0.15f;

    [Header("Referances")]
    [SerializeField] public RotationUi valveUI;
    public float TemperatureDecrease = 0;

    private float TemperatureValue = 0;
    private float DemandValue = 1;
    private float PowerValue = 0;

    private InfomationUI infomationUI;

    public static InformationManager Instance;

    private const float SliderPowerMaximum = 0.8845f;
    private const float rotationPowerMaximum = 0.1155f;

    private float SliderPowerValue;
    private float RotationPowerValue;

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
        TemperatureSet(0);
        SliderPowerSet(0);
        RotationPowerSet(0);
        DemandSet(1);
        TemperatureDecrease = 1;
    }


    private void Update()
    {
        TemperatureValue = Mathf.Clamp01(TemperatureValue + (PowerGet() * TemperatureDecrease * Time.deltaTime * 0.8f) );
        infomationUI.UpdateTempeture(TemperatureValue);

        DemandValue =Mathf.Clamp01
            (DemandValue + (
            -(PowerGet() + TemperatureGet() * temperatureDemandMultiplier) * Time.deltaTime / startingDemand
            ));
        infomationUI.UpdateDemand(DemandValue);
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
        SliderPowerValue = Mathf.Clamp01(value) * SliderPowerMaximum;
        UpdatePowerValue();
    }
    public void RotationPowerSet(float value)
    {
        RotationPowerValue = Mathf.Clamp01(value) * rotationPowerMaximum;
        UpdatePowerValue();
    }
    private void UpdatePowerValue()
    {
        PowerValue = Mathf.Clamp01(SliderPowerValue + RotationPowerValue);
        InfomationEvent.Instance.PowerEvent.Invoke(PowerValue);
    }
    public float PowerGet()
    {
        return PowerValue * powerMultiplier;
    }
}
