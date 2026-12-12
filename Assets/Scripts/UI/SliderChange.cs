using UnityEngine;
using UnityEngine.UI;

public class SliderChange : MonoBehaviour
{
    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }

    public void UpdateValue()
    {
        InformationManager.Instance.SliderPowerSet(slider.normalizedValue);
    }
}
