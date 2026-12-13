using UnityEngine;
using UnityEngine.UI;

public class InfomationUI : MonoBehaviour
{
    [Header("UI Objects")]
    [SerializeField] private Image tempertureImage;
    [SerializeField] private Image demandImage;
    [SerializeField] private Image powerImage;

    private void Start()
    {
        InfomationEvent.Instance.TempetureEvent.AddListener(UpdateTempeture);
        InfomationEvent.Instance.DemandEvent.AddListener(UpdateDemand);
        InfomationEvent.Instance.PowerEvent.AddListener(UpdatePower);
    }

    private void OnDisable()
    {
        InfomationEvent.Instance.TempetureEvent.RemoveListener(UpdateTempeture);
        InfomationEvent.Instance.DemandEvent.RemoveListener(UpdateDemand);
        InfomationEvent.Instance.PowerEvent.RemoveListener(UpdatePower);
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
}
