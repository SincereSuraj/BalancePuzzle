
using Helpers;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    public UnityEvent<int> StartLevel = new UnityEvent<int>();
    public UnityEvent LevelComplete = new UnityEvent();
    public int LevelBallCount { get; private set; } = 1;
    private void Start()
    {
        StartLevel.AddListener(RestartMore);
    }
    private void RestartMore(int ballCount)
    {
        LevelBallCount = ballCount;
        LoadSceneWithConfig();
    }
    private void LoadSceneWithConfig()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    private void OnDestroy()
    {
        StartLevel.RemoveAllListeners();
    }
}
