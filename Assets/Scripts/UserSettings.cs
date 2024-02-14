using System;
using UnityEngine;

public class UserSettings
{
    public SettingsParameter settings;
    public UserSettings() 
    {
        ReadPlayerSettings();
    }
    private void ReadPlayerSettings()            // Call when setting panel is opened
    {
        settings = JsonUtility.FromJson<SettingsParameter>(PlayerPrefs.GetString("UserSettings",
           JsonUtility.ToJson(
               new SettingsParameter
               {
                   JoyStick_TiltController = true,
                   tiltSensitivity = Vector3.zero,
                   soundState = true,
                   vibration = true
               })));
    }
    public void WritePlayerSettings()              // Called when Game scene is loaded
    {
        PlayerPrefs.SetString("UserSettings", JsonUtility.ToJson(settings));
    }
}

[Serializable]
public struct SettingsParameter
{
    public bool JoyStick_TiltController;
    public Vector3 tiltSensitivity;
    public bool soundState;
    public bool vibration;
}
