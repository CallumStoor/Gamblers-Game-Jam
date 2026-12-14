using UnityEngine;
using UnityEngine.SceneManagement;

public class _SceneManager : MonoBehaviour
{
    [SerializeField] private Scene endScene;

    private void Start()
    {
        InfomationEvent.Instance.GameEnded.AddListener(EndScene);
    }

    public void ChangeScene(string SceneName)
    {
        SceneManager.LoadScene(SceneName);
    }
    public void EndScene()
    {
        SceneManager.LoadScene(endScene.name);
    }
}
