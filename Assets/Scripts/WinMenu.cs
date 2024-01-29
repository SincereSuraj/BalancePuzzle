using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class WinMenu : MonoBehaviour
{
    public static Action OnWinStateEnter; //Creating event here because this object doesnt destroy on load.

    //public GameObject MenuPanel;
    public Sprite offStar, onStar;
    //public Slider ballCountPicker;
    //public TextMeshProUGUI ballCountText;
    public Image[] stars;

    public TextMeshProUGUI coinValue, xpValue;

    private int ballCount = 1, currentLevel = 1;

    private void WinStateHandler()
    {
        gameObject.SetActive(true);
    }
    private void OnEnable()
    {
        //MenuPanel.SetActive(true);

        if (GameManager.Instance)
        {
            currentLevel = GameManager.Instance.Level;
            ballCount = GameManager.Instance.BallCount;
        }

        FillStars();
        FillCoinAndXp();
        //ballCountPicker.value = ballCount;
        //ballCountText.text = ballCount.ToString();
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
        //ballCountPicker.onValueChanged.AddListener(OnSliderValueUpdate);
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
    //public void OnSliderValueUpdate(float value)
    //{
    //    ballCount = (int)value;
    //    ballCountText.text = value.ToString("f0");
    //}
    private void OnDisable()
    {
        //MenuPanel.SetActive(false);
    }
    private void OnDestroy()
    {
        OnWinStateEnter -= WinStateHandler;
        GameManager.Instance.OnStartLevel -= (value) => gameObject.SetActive(false);
        //    ballCountPicker.onValueChanged.RemoveListener(OnSliderValueUpdate);
    }
}
