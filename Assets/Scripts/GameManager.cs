using Helpers;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    public SceneField gameScene;

    public Action<int> OnLevelComplete;
    public Action<int> OnStartLevel;

    public int Level { get; private set; } = 1;
    public int BallCount { get; private set; } = 1;
    
    private void Start()
    {
        SceneManager.sceneLoaded += SceneManager_sceneLoaded;
        OnLevelComplete += StartNextLevel;
        //Level = PlayerPrefs.GetInt("MazeBalancerActiveLevel", 1);
        LoadSceneWithConfig();
    }

    private void SceneManager_sceneLoaded(Scene scene, LoadSceneMode sceneMode)
    {
        if (scene.name.Equals(gameScene.SceneName)) OnStartLevel?.Invoke(Level);
    }

    private void StartNextLevel(int newLevel)           // Pass Level that Needs to be Loaded
    {
        Level = newLevel;
        //PlayerPrefs.SetInt("MazeBalancerActiveLevel", Level);
        LoadSceneWithConfig();
    }
    private void LoadSceneWithConfig()
    {
        StartCoroutine(IESceneChangeCoroutine());
    }

    private IEnumerator IESceneChangeCoroutine()
    {
        if (SceneManager.GetSceneByName(gameScene.SceneName).IsValid())
        {
            var result = SceneManager.UnloadSceneAsync(gameScene.SceneName);
            yield return new WaitUntil(() => result.isDone);
        }
        SceneManager.LoadScene(gameScene, LoadSceneMode.Additive);
        yield break;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= SceneManager_sceneLoaded;
        OnLevelComplete -= StartNextLevel;
    }
}
