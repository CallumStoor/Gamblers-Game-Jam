using UnityEngine;
using UnityEngine.UI;

public class InfomationUI : MonoBehaviour
{
    [Header("UI Objects")]
    [SerializeField] private GameObject temperatureObject;
    [SerializeField] private GameObject demandObject;
    [SerializeField] private GameObject powerObject;

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        
    }

    private void Start()
    {
        GetChildImage(temperatureObject);
        GetChildImage(demandObject);
        GetChildImage(powerObject);
    }

    public void UpdateTempeture()
    {
        Debug.Log("UI Updated");
    }

    private Image GetChildImage(GameObject item)
    {
        Image image = item.transform.GetChild(0).GetComponent<Image>();
        return image;
    }
}
