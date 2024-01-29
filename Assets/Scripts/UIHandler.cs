using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class UIHandler : MonoBehaviour
{
    public Button gyroButton, joyStickButton;
    //public ControlHandler levelController;

    public RectTransform joyStickRect;

    private GameObject gyroButtonObject, joyStickButtonObject;

    private bool joyStick_GyroButton = false;

    private InputHandlingSystem touchInput;
    private void Awake()
    {
        touchInput = new InputHandlingSystem();
    }
    private void OnEnable()
    {
        touchInput.Enable();
    }
    private void OnDisable()
    {
        touchInput.Disable();
    }
    void Start()
    {
        gyroButtonObject = gyroButton.gameObject;
        joyStickButtonObject = joyStickButton.gameObject;
        touchInput.FindAction("ScreenTouch").performed += SetJoyStickPosition;
#if !UNITY_EDITOR
        InputSystem.EnableDevice(Accelerometer.current);
#endif
    }
    private void SetJoyStickPosition(InputAction.CallbackContext obj)
    {
        TouchState state = obj.ReadValue<TouchState>();
        if (joyStick_GyroButton)
        {
            switch (state.phase)
            {
                case TouchPhase.Began:
                    if (!IsPointerOverUIObject(state.position))
                        joyStickRect.position = state.startPosition;
                    break;
                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    joyStickRect.position = new Vector3(-555, 350, 0);
                    break;
            }
        }
    }
    private bool IsPointerOverUIObject(Vector2 touchPosition)
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = touchPosition;

        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);
        return results.Count > 0;
    }
    public void GyroButtonPressed()
    {
        if (joyStick_GyroButton)
        {
            joyStick_GyroButton = false;
            JoyStickEnableHandler(false);
        }
    }
    public void JoyStickButtonPressed()
    {
        if (!joyStick_GyroButton)
        {
            joyStick_GyroButton = true;
            JoyStickEnableHandler(joyStick_GyroButton);
        }
    }
    private void JoyStickEnableHandler(bool state)
    {
        //levelController.ChangeJoyStickState(state);
        gyroButtonObject.SetActive(state);
        if (state) joyStickRect.position = new Vector3(Screen.width * 0.5f, 350, 0);
        joyStickButtonObject.SetActive(!state);
#if !UNITY_EDITOR
        if (state)
        {
            InputSystem.EnableDevice(Accelerometer.current);
        }
        else
        {
            InputSystem.EnableDevice(Accelerometer.current);
        }
#endif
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
#if !UNITY_EDITOR
        InputSystem.EnableDevice(Accelerometer.current);
#endif
    }
}
