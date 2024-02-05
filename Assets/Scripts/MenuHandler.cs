using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuHandler : MonoBehaviour
{

    public Color selectedColor, defaultColor;
    public GameObject mainPanel, settingPanel, levelPanel, gameHUD;
    //setting toggle toggle
    public Sprite settingIcon, downIcon;
    public Sprite soundOnIcon, soundOffIcon, musicOnIcon, musicOffIcon, vibrateOnIcon, vibrateOffIcon;
    private bool isSoudnOn, isMusicOn, isVibrateOn;
    public string gameSceneName;

    public Button settingBtn,musicBtn,soundBtn,vibrateBtn;
    private Animator settingAnim;

    //SKIN BALL 
    public GameObject ballRef;

    public MenuSoundHandler menuSoundHandler;
    private void Start()
    {
        settingAnim = settingBtn.transform.parent.GetComponent<Animator>();
    }
    public void PlayBtn()
    {
        SceneManager.LoadScene(gameSceneName);
    }
    public void Exit()
    {
        Application.Quit();
    }
    public void SettingGameBtnToggle()
    {
        Image settingIconImage = settingBtn.GetComponent<Image>();
        if (settingAnim.GetBool("On"))
        {
            settingIconImage.sprite = settingIcon;
            settingAnim.SetBool("On", false);
            menuSoundHandler.PlayCloseSettingSound();
        }
        else
        {
            settingIconImage.sprite = downIcon;
            settingAnim.SetBool("On", true);
            menuSoundHandler.PlayOpenSettingSound();
        }
    }
    public void SettingBtn()
    {
        settingPanel.SetActive(true);
        mainPanel.SetActive(false);
    }
    public void SettingBackBtn()
    {
        settingPanel.SetActive(false);
        mainPanel.SetActive(true);
    }
    public void LevelBtn()
    {
        levelPanel.SetActive(true);
    }
    public void LevelBackBtn()
    {
        levelPanel.SetActive(false);
    }
    //setting toggle
    public void SoundToggle()
    { 
        isSoudnOn = !isSoudnOn;
        menuSoundHandler.SelectSound();
        if (isSoudnOn)
            soundBtn.GetComponent<Image>().sprite = soundOffIcon;
        else
        {
            soundBtn.GetComponent<Image>().sprite = soundOnIcon;
        }
    }
    public void MusicToggle()
    {
        isMusicOn = !isMusicOn;
        menuSoundHandler.SelectSound();
        if (isMusicOn)
            musicBtn.GetComponent<Image>().sprite = musicOffIcon;
        else
        {
            musicBtn.GetComponent<Image>().sprite = musicOnIcon;
        }
    }
    public void VibrateToggle()
    {
        isVibrateOn = !isVibrateOn;
        menuSoundHandler.SelectSound();
        if (isVibrateOn)
            vibrateBtn.GetComponent<Image>().sprite = vibrateOffIcon;
        else
        {
            vibrateBtn.GetComponent<Image>().sprite = vibrateOnIcon;
        }
    }

    //ball changes skin
    public void ChangeSkinDisplay(GameObject go)
    {
        Color Cgo = go.GetComponent<Image>().color;
        ballRef.GetComponent<Renderer>().material.color = Cgo;
    }
}
