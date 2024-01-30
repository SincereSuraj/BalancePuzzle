using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class WinMenu : MonoBehaviour
{
    public static Action OnWinStateEnter; //Creating event here because this object doesnt destroy on load.

    public Sprite offStar, onStar;
    public Image[] stars;

    public TextMeshProUGUI coinValue, xpValue;

    private int ballCount = 1, currentLevel = 1;

    private void WinStateHandler()
    {
        gameObject.SetActive(true);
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
        coinValue.text = $"+{Random.Range(10, 25)}";
        xpValue.text = $"+{Random.Range(10, 20) * 10}";
    }
    private void Start()
    {
        OnWinStateEnter += WinStateHandler;
        GameManager.Instance.OnStartLevel += (value) => gameObject.SetActive(false);
        gameObject.SetActive(false);
    }
    public void PlayNextLevel()
    {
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
