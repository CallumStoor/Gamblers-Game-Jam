using UnityEngine;
using UnityEngine.UI;

public class InfomationUI : MonoBehaviour
{
    [Header("UI Objects")]
    [SerializeField] private GameObject temperatureObject;
    [SerializeField] private GameObject demandObject;
    [SerializeField] private GameObject powerObject;

    private Image tempertureImage;
    private Image demandImage;
    private Image powerImage;

    private void Start()
    {
        tempertureImage = GetChildImage(temperatureObject);
        demandImage = GetChildImage(demandObject);
        powerImage = GetChildImage(powerObject);
    }

    public void UpdateTempeture(float value)
    {
        tempertureImage.fillAmount = value;
    }
    public void UpdateDemand(float value)
    {
        demandImage.fillAmount = value;
    }
    public void UpdatePower(float value)
    {
        powerImage.fillAmount = value;
    }

    private Image GetChildImage(GameObject item)
    {
        return item.transform.GetChild(0).GetComponent<Image>();
    }
}
