using Helpers;
using System;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    public SceneField gameScene;

    public Action<int> OnLevelComplete;
    public Action<int> OnStartLevel;


    public int Level { get; private set; } = 1;
    private void Start()
    {
        SceneManager.sceneLoaded += SceneManager_sceneLoaded;
        OnLevelComplete += StartNextLevel;
    }

    private void SceneManager_sceneLoaded(Scene scene, LoadSceneMode sceneMode)
    {
        if (scene.name.Equals(gameScene.SceneName)) OnStartLevel?.Invoke(Level);
    }

    private void StartNextLevel(int completedLevel)
    {
        Level = ++completedLevel;
        LoadSceneWithConfig();
    }
    private void LoadSceneWithConfig()
    {
        SceneManager.LoadScene(gameScene);
    }
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= SceneManager_sceneLoaded;
        OnLevelComplete -= StartNextLevel;
    }
}
