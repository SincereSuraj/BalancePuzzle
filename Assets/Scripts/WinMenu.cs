using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WinMenu : MonoBehaviour
{
    public static Action<Inventory> OnWinStateEnter; //Creating event here because this object doesnt destroy on load <hasKey>
    public static Action<int, int> OnLevelRewardAdded; //<coin,xp>

    public GameObject ConclusionPanel, GiftPanel;
    public Sprite offStar, onStar;
    public Image[] stars;

    public TextMeshProUGUI coinValue, xpValue;

    private int ballCount = 1, currentLevel = 1;
    private Inventory winRewards;
    private void WinStateHandler(Inventory inv)
    {
        winRewards = inv;

        if (inv.hasKey) GameManager.Instance.AddKey();

        GiftPanel.SetActive(false);
        ConclusionPanel.SetActive(false);
        gameObject.SetActive(true);
        if (GameManager.Instance.Key >= 3)
        {
            GiftPanel.SetActive(true);
        }
        else
        {
            ConclusionPanel.SetActive(true);
        }
    }
    private void OnEnable()
    {
        if (GameManager.Instance)
        {
            currentLevel = GameManager.Instance.Level;
            ballCount = GameManager.Instance.BallCount;
        }

        FillStars();
        FillCoinAndXp();
    }
    private void FillStars()
    {
        int i;
        for (i = 0; i < ballCount; i++)
        {
            stars[i].sprite = onStar;
        }
        for (; i < stars.Length; i++)
        {
            stars[i].sprite = offStar;
        }
    }
    private void FillCoinAndXp()
    {
        coinValue.text = $"+{winRewards.levelCoinReward}";
        xpValue.text = $"+{winRewards.levelXpReward}";
    }
    private void Start()
    {
        OnWinStateEnter += WinStateHandler;
        GameManager.Instance.OnStartLevel += (value) => gameObject.SetActive(false);
        gameObject.SetActive(false);
    }
    public void PlayNextLevel()
    {
        OnLevelRewardAdded.Invoke(winRewards.levelCoinReward,winRewards.levelXpReward);
        GameManager.Instance.OnLevelComplete?.Invoke(++currentLevel);
    }
    public void PlaySameLevel()
    {
        GameManager.Instance.OnLevelComplete?.Invoke(currentLevel);
    }
    private void OnDestroy()
    {
        OnWinStateEnter -= WinStateHandler;
        GameManager.Instance.OnStartLevel -= (value) => gameObject.SetActive(false);
    }
}
