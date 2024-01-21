using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuHandler : MonoBehaviour
{
    public Color selectedColor, defaultColor;
    public GameObject mainPanel, settingPanel;
    public Button[] settingBtns;
    public GameObject[] settingAreas;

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
}
