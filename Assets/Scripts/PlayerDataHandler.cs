using System;
using UnityEngine;

public class PlayerDataHandler
{
    private MazeBalancerPlayerData CurrentStat;
    public MazeBalancerPlayerData GetCurrentStat() { return CurrentStat; }
    public void UpdatePlayerData(MazeBalancerPlayerData newValue)
    {
        CurrentStat = newValue;
        SavePlayerPref();
    }
    public void UpdateLevel(int newLevel)
    {
        CurrentStat.activeLevel = newLevel;
        SavePlayerPref();
    }
    public void AddGiftCollection(int coins, int diamonds)
    {
        CurrentStat.coins += coins;
        CurrentStat.diamonds += diamonds;
        CurrentStat.keys = 0;
        SavePlayerPref();
    }
    public void AddLevelCollection(int coins, int xp)
    {
        CurrentStat.coins += coins;
        CurrentStat.levelXp += xp;
        EvaluatePlayerLevel();
        SavePlayerPref();
    }
    private void EvaluatePlayerLevel()
    {
        if (CurrentStat.levelXp > (CurrentStat.playerLevel * 50))
        {
            CurrentStat.levelXp %= CurrentStat.playerLevel;
            CurrentStat.playerLevel++;
        }
    }
    public void UpdateKeys(int newCount)
    {
        CurrentStat.keys = newCount;
        SavePlayerPref();
    }
    public void UpdateCoins(int newCount)
    {
        CurrentStat.coins = newCount;
        SavePlayerPref();
    }
    public void UpdateDiamonds(int newCount)
    {
        CurrentStat.diamonds = newCount;
        SavePlayerPref();
    }
    public PlayerDataHandler()
    {
        ReadPlayerPref();
    }
    private void ReadPlayerPref()
    {
        CurrentStat = JsonUtility.FromJson<MazeBalancerPlayerData>(PlayerPrefs.GetString("PlayerDataOfMazeBalance",
            JsonUtility.ToJson(new MazeBalancerPlayerData
            {
                activeLevel = 1,
                playerLevel = 1,
                levelXp = 0,
                coins = 0,
                diamonds = 0,
                keys = 0
            })));

        //Error handling for development phase
        if (CurrentStat.keys > 3) { CurrentStat.keys = 0; }
        if (CurrentStat.playerLevel < 1) { CurrentStat.playerLevel = 1; }
        SavePlayerPref();
    }
    private void SavePlayerPref()
    {
        PlayerPrefs.SetString("PlayerDataOfMazeBalance", JsonUtility.ToJson(CurrentStat));
    }
}

[Serializable]
public struct MazeBalancerPlayerData
{
    public int activeLevel;
    public int playerLevel;
    public int levelXp;
    public int coins;
    public int diamonds;
    public int keys;
}
