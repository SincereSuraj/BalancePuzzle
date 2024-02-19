using BalancePuzzle;
using Reusables.ScriptableObjectScripts.EventSystemScripts;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WinMenu : MonoBehaviour
{
    public GameObject ConclusionPanel, GiftPanel;
    public Image[] stars;

    public TextMeshProUGUI coinValue, xpValue;

    private int ballCount = 1, currentLevel = 1;
    private Inventory winRewards;


    [SerializeField]
    private IntEventChannelSO OnStartLevel;
    [SerializeField]
    private IntEventChannelSO OnLevelComplete;
    //Creating event here because this object doesnt destroy on load <Inventory>
    [SerializeField]
    private IntIntEventChangeSO OnLevelRewardAdded;
    //<coin,xp>
    [SerializeField]
    private InventoryEventSO OnWinStateEnter;       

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
            stars[i].color = Color.white;
        }
        for (; i < stars.Length; i++)
        {
            stars[i].color = Color.gray;
        }
    }
    private void FillCoinAndXp()
    {
        coinValue.text = $"+{winRewards.levelCoinReward}";
        xpValue.text = $"+{winRewards.levelXpReward}";
    }
    private void Start()
    {
        OnWinStateEnter.Event += WinStateHandler;
        OnStartLevel.Event += Deactivate;
        gameObject.SetActive(false);
    }
    public void PlayNextLevel()
    {
        OnLevelRewardAdded.Raise(winRewards.levelCoinReward,winRewards.levelXpReward);
        OnLevelComplete.Raise(++currentLevel);
    }

    private void Deactivate(int _)
    {
        gameObject.SetActive(false);
    }
    
    public void PlaySameLevel()
    {
        SceneLoadManager.Instance.LoadScene(0);
        //OnLevelComplete.Raise(currentLevel);
    }
    private void OnDestroy()
    {
        OnWinStateEnter.Event -= WinStateHandler;
        OnStartLevel.Event -= Deactivate;
    }
}
