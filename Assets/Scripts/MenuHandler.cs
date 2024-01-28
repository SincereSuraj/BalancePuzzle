using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuHandler : MonoBehaviour
{

    public Color selectedColor, defaultColor;
    public GameObject mainPanel, settingPanel,levelPanel, gameHUD;
    public Button[] settingBtns;
    public GameObject[] settingAreas;
    //soundmusic toggle
    public GameObject soundOnToggle, soundOffToggle;
    public GameObject musicOnToggle, musicOffToggle;
    public string gameSceneName;

    public void PlayBtn()
    {
        SceneManager.LoadScene(gameSceneName);
    }
    public void Exit()
    {
        Application.Quit();
    }
    public void SettingGameBtn(int index)
    {
        for (int i = 0; i < settingBtns.Length; i++)
        {
            if (i == index)
            {
                settingBtns[i].GetComponent<Image>().color = selectedColor;
                settingAreas[i].SetActive(true);
            }
            else
            {
                settingBtns[i].GetComponent<Image>().color = defaultColor;
                settingAreas[i].SetActive(false);
            }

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
    public void ToggleSound(bool isOn)
    {
        if (isOn)
        {
            soundOnToggle.transform.GetChild(0).gameObject.SetActive(true);
            soundOffToggle.transform.GetChild(0).gameObject.SetActive(false);
        }
        else
        {
            soundOnToggle.transform.GetChild(0).gameObject.SetActive(false);
            soundOffToggle.transform.GetChild(0).gameObject.SetActive(true);
        }
    }
    public void ToggleMusic(bool isOn)
    {
        if (isOn)
        {
            musicOnToggle.transform.GetChild(0).gameObject.SetActive(true);
            musicOffToggle.transform.GetChild(0).gameObject.SetActive(false);
        }
        else
        {
            musicOnToggle.transform.GetChild(0).gameObject.SetActive(false);
            musicOffToggle.transform.GetChild(0).gameObject.SetActive(true);
        }

    }
}
