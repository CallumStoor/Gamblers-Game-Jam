using UnityEngine;
using UnityEngine.UI;

public class ToggleImage : MonoBehaviour
{
    [SerializeField] private GameObject image1;
    [SerializeField] private GameObject image2;
    [SerializeField] private SwitchScriptableObject activation;

    public bool isToggled = false;

    private void Start()
    {
        GetComponent<Toggle>().isOn = isToggled;
        image1.SetActive(!isToggled);
        image2.SetActive(isToggled);
    }

    public void Toggle()
    {
        isToggled = !isToggled;

        image1.SetActive(!isToggled);
        image2.SetActive(isToggled);

        activation.ActivateSwitch(isToggled);
    }
}
