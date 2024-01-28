using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WinMenu : MonoBehaviour
{
    public GameObject MenuPanel;
    public Sprite offStar, onStar;
    public Slider ballCountPicker;
    public TextMeshProUGUI ballCountText;
    public Image[] stars;

    private int ballCount = 1;

    private void EnableWinMenu()
    {
        gameObject.SetActive(true);
    }
    private void OnEnable()
    {
        MenuPanel.SetActive(true);

        if(GameManager.Instance) 
            ballCount = GameManager.Instance.LevelBallCount;

        int i;
        for (i = 0; i < ballCount; i++)
        {
            stars[i].sprite = onStar;
        }
        for (;i < stars.Length; i++)
        {
            stars[i].sprite = offStar;
        }
        ballCountPicker.value = ballCount;
        ballCountText.text = ballCount.ToString();
    }
    private void Start()
    {
        GameManager.Instance.LevelComplete.AddListener(EnableWinMenu);
        ballCountPicker.onValueChanged.AddListener(OnSliderValueUpdate);
        gameObject.SetActive(false);
    }
    public void PlayLevel()
    {
        GameManager.Instance.StartLevel?.Invoke(ballCount);
    }
    public void OnSliderValueUpdate(float value)
    {
        ballCount = (int)value;
        ballCountText.text = value.ToString("f0");
    }
    private void OnDisable()
    {
        MenuPanel.SetActive(false);
    }
    private void OnDestroy()
    {
        ballCountPicker.onValueChanged.RemoveListener(OnSliderValueUpdate);
    }
}
