using UnityEngine;
using UnityEngine.UI;

public class InformationManager : MonoBehaviour
{
    [SerializeField] private float powerMultiplier = 0.2f;
    [SerializeField] private float startingDemand = 10f;
    [SerializeField] private float temperatureDemandMultiplier = 0.15f;

    [Header("UI Objects")]
    [SerializeField] private GameObject temperatureObject;
    [SerializeField] private GameObject demandObject;
    [SerializeField] private GameObject powerObject;

    private Image temperatureImage;
    private Image demandImage;
    private Image powerImage;

    private void Start()
    {
        temperatureImage = GetChildImage(temperatureObject);
        demandImage = GetChildImage(demandObject);
        powerImage = GetChildImage(powerObject);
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


    private Image GetChildImage(GameObject item)
    {
        if (item == null || item.transform.childCount == 0)
        {
            Debug.LogError("UI Object is missing or has no child!", this);
            return null;
        }

        Image image = item.transform.GetChild(0).GetComponent<Image>();

        if (image == null)
        {
            Debug.LogError("Child object does not contain an Image component!", item);
        }

        return image;
    }

    public void TemperatureChange(float value)
    {
        if (temperatureImage != null)
            temperatureImage.fillAmount = Mathf.Clamp(temperatureImage.fillAmount + value, 0, 1);
    }
    public void TemperatureSet(float value)
    {
        temperatureImage.fillAmount = Mathf.Clamp(value, 0, 1);
    }
    public float TemperatureGet()
    {
        return temperatureImage.fillAmount;
    }

    public void DemandChange(float value)
    {
        if (demandImage != null)
            demandImage.fillAmount = Mathf.Clamp(demandImage.fillAmount + value, 0, 1);
    }
    public void DemandSet(float value)
    {
        demandImage.fillAmount = Mathf.Clamp(value, 0, 1);
    }
    public float DemandGet()
    {
        return demandImage.fillAmount;
    }

    public void PowerChange(float value)
    {
        if (powerImage != null)
            powerImage.fillAmount = Mathf.Clamp(powerImage.fillAmount + value, 0, 1);
    }
    public void PowerSet(float value)
    {
        powerImage.fillAmount = Mathf.Clamp(value, 0, 1);
    }
    public float PowerGet()
    {
        return powerImage.fillAmount * powerMultiplier;
    }
}
