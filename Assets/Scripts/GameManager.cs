using Helpers;
using Reusables.ScriptableObjectScripts.EventSystemScripts;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    public SceneField gameScene;

    [SerializeField]
    private IntEventChannelSO OnLevelComplete;
    [SerializeField]
    private IntEventChannelSO OnStartLevel;
    [SerializeField]
    private IntIntEventChangeSO OnLevelRewardAdded;
    [SerializeField]
    private IntIntEventChangeSO OnGiftRewardAdded;

    [Header("Events")]
    [SerializeField]
    private IntEventChannelSO OnStarCollected;
    [SerializeField]
    private IntEventChannelSO OnCoinCollected;
    [SerializeField]
    private IntEventChannelSO OnDiamondCollected;

    public int Level
    {
        get
        {
            return playerStat.GetCurrentStat().activeLevel;
        }
        private set
        {
            playerStat.UpdateLevel(value);
        }
    }
    public int Coin
    {
        get
        {
            return playerStat.GetCurrentStat().coins;
        }
        private set
        {
            playerStat.UpdateCoins(value);
        }
    }
    public int Diamond
    {
        get
        {
            return playerStat.GetCurrentStat().diamonds;
        }
        private set
        {
            playerStat.UpdateDiamonds(value);
        }
    }
    public int Key
    {
        get
        {
            int x = playerStat.GetCurrentStat().keys;
            if (x > 3) return 3;
            else return x;
        }
        private set
        {
            playerStat.UpdateKeys(value);
        }
    }
    public int BallCount { get; private set; } = 1;

    public UserSettings playerSettings;

    private PlayerDataHandler playerStat;

    protected override void Awake()
    {
        base.Awake();
        playerStat = new PlayerDataHandler();
        playerSettings = new UserSettings();
    }
    private void Start()
    {
        SceneManager.sceneLoaded += SceneManager_sceneLoaded;
        OnLevelComplete.Event += StartNextLevel;
        OnLevelRewardAdded.Event += AddLevelReward;
        OnGiftRewardAdded.Event += AddGiftReward;

        OnCoinCollected.Raise(Coin);
        OnDiamondCollected.Raise(Diamond);
        OnStarCollected.Raise(Key);

        LoadSceneWithConfig();
    }
    private void SceneManager_sceneLoaded(Scene scene, LoadSceneMode sceneMode)
    {
        if (scene.name.Equals(gameScene.SceneName)) OnStartLevel.Raise(Level);
    }

    private void StartNextLevel(int newLevel)           // Pass Level that Needs to be Loaded
    {
        Level = newLevel;
        LoadSceneWithConfig();
    }
    private void LoadSceneWithConfig()
    {
        playerSettings.WritePlayerSettings();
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
    private void AddLevelReward(int coins, int xp)
    {
        playerStat.AddLevelCollection(coins, xp);
        OnCoinCollected.Raise(Coin);
    }

    public void AddKey()
    {
        Key++;
        OnStarCollected.Raise(Key);
    }
    private void AddGiftReward(int coins, int diamonds) => playerStat.AddGiftCollection(coins, diamonds);

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= SceneManager_sceneLoaded;
        OnLevelComplete.Event -= StartNextLevel;
        OnLevelRewardAdded.Event -= AddLevelReward;
        OnGiftRewardAdded.Event -= AddGiftReward;
    }
}
