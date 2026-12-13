using UnityEngine;
using UnityEngine.UI;

public class GameLoopManager : MonoBehaviour
{
    [SerializeField] Slider indicator;

    public float timeForNextGoal = 5f;
    public float currentGoal { get; private set; }
    public int lives = 3;

    private void Start()
    {
        InfomationEvent.Instance.GoalReached.AddListener(NewGoal);
        InfomationEvent.Instance.TimerEnd.AddListener(CheckGameEnd);

        NewGoal();
    }

    private void Update()
    {
        if (currentGoal >= InformationManager.Instance.DemandGet())
        {
            InfomationEvent.Instance.GoalReached.Invoke();
        }
    }

    private void OnDisable()
    {
        InfomationEvent.Instance.GoalReached.RemoveListener(NewGoal);
        InfomationEvent.Instance.TimerEnd.RemoveListener(CheckGameEnd);
    }

    private void NewGoal()
    { 
        currentGoal = Random.Range(
            InformationManager.Instance.PredictPowerAtMax(timeForNextGoal), 
            InformationManager.Instance.PredictPowerAtMax(timeForNextGoal * 0.9f)
            );

        indicator.value = currentGoal;
    }

    private void CheckGameEnd()
    {
        if (currentGoal < InformationManager.Instance.DemandGet())
        {
            lives--;

            if (lives <= 0)
            {
                InfomationEvent.Instance.GameEnded.Invoke();
                EndGame();
            }
        }
    }

    private void EndGame()
    {

    }
}
