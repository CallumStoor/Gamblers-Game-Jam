using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private float timeLength = 10;
    [SerializeField] private TextMeshProUGUI text;

    private float timer;

    private void Start()
    {
        InfomationEvent.Instance.GoalReached.AddListener(TimerReset);

        timer = timeLength;
    }

    private void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            text.text = timer.ToString("F1");
        }
        else if (timer <= 0)
        {
            timer = timeLength;
            InfomationEvent.Instance.TimerEnd.Invoke();
        }
    }

    private void TimerReset()
    {
        timer = timeLength;
    }
}