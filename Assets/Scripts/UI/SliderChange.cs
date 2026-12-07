using UnityEngine;
using UnityEngine.UI;

public class SliderChange : MonoBehaviour
{
    [SerializeField] private InformationManager infoManager;
    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }

    public void UpdateValue()
    {
        infoManager.PowerSet(slider.value / 10);
    }
}
