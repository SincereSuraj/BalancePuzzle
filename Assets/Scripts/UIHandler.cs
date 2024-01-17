using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIHandler : MonoBehaviour
{
    public Button gyroButton, joyStickButton;
    public ControlHandler levelController;
    public GameObject joyPad;


    private GameObject gyroButtonObject, joyStickButtonObject;

    private bool joyStick_GyroButton = false;
    void Start()
    {
        gyroButtonObject = gyroButton.gameObject;
        joyStickButtonObject = joyStickButton.gameObject;
        InputSystem.EnableDevice(AttitudeSensor.current);
    }

    public void GyroButtonPressed()
    {
        if (joyStick_GyroButton)
        {
            joyStick_GyroButton = false;
            levelController.ChangeJoyStickState(false);
            gyroButtonObject.SetActive(false);
            joyStickButtonObject.SetActive(true);
            joyPad.SetActive(false);
            InputSystem.EnableDevice(AttitudeSensor.current);
        }
    }
    public void JoyStickButtonPressed()
    {
        if (!joyStick_GyroButton)
        {
            joyStick_GyroButton = true;
            levelController.ChangeJoyStickState(true);
            gyroButtonObject.SetActive(true);
            joyStickButtonObject.SetActive(false);
            joyPad.SetActive(true);
            InputSystem.DisableDevice(AttitudeSensor.current);
        }
    }
    public void ExitButtonPressed()
    {
        Application.Quit();
    }
    public void RestartButtonPressed()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    private void OnDestroy()
    {
        InputSystem.DisableDevice(AttitudeSensor.current);
    }
}
