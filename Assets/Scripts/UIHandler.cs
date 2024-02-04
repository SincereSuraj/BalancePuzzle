using Reusables.ScriptableObjectScripts.EventSystemScripts;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class UIHandler : MonoBehaviour
{
    public Button tiltButton, joyStickButton, muteButton, umMuteButton;
    public RectTransform joyStickRect;

    public GameObject PauseMenu;

    public Image[] startCountImg;
    public TextMeshProUGUI coinValue, diamondValue;

    private GameObject tiltButtonObject, joyStickButtonObject;

    private bool joyStick_TiltButton = false;
    private InputHandlingSystem touchInput;

    [SerializeField]
    private IntEventChannelSO OnStartLevel;
    [SerializeField]
    private IntIntEventChangeSO OnGiftRewardAdded;
    [SerializeField]
    private VoidEventChannelSO OnMute;
    [SerializeField]
    private VoidEventChannelSO OnUnMute;

    private void Awake()
    {
        touchInput = new InputHandlingSystem();

        muteButton.onClick.AddListener(OnMuteButtonPressed);
        umMuteButton.onClick.AddListener(OnUnMuteButtonPressed);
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
        thisPointer = this;
        tiltButtonObject = tiltButton.gameObject;
        joyStickButtonObject = joyStickButton.gameObject;
        touchInput.FindAction("ScreenTouch").performed += SetJoyStickPosition;
        OnGiftRewardAdded.Event += GiftRewardUpdate;
        OnStartLevel.Event += LoadInventory;
#if !UNITY_EDITOR
        InputSystem.EnableDevice(Accelerometer.current);
#endif
    }
    private void GiftRewardUpdate(int coins, int diamonds) => Invoke(nameof(UpdateBalance), 0.1f);
    private void UpdateBalance()
    {
        coinValue.text = GameManager.Instance.Coin.ToString();
        diamondValue.text = GameManager.Instance.Diamond.ToString();
    }
    private void LoadInventory(int _)
    {
        coinValue.text = GameManager.Instance.Coin.ToString();
        diamondValue.text = GameManager.Instance.Diamond.ToString();

        UpdateKeyInventory(GameManager.Instance.Key);
        PauseMenu.SetActive(false);
    }

    private static UIHandler thisPointer;
    public static void UpdateKeyInventory(int keyCount)            //Using Static Method to access UpdateKeyMethod
    {
        int i;
        for (i = 0; i < keyCount; i++)
        {
            thisPointer.startCountImg[i].color = Color.white;
        }
        for (; i < thisPointer.startCountImg.Length; i++)
        {
            thisPointer.startCountImg[i].color = Color.gray;
        }
    }

    private void SetJoyStickPosition(InputAction.CallbackContext obj)
    {
        TouchState state = obj.ReadValue<TouchState>();
        if (joyStick_TiltButton)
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
    public void TiltButtonPressed()
    {
        if (joyStick_TiltButton)
        {
            joyStick_TiltButton = false;
            JoyStickEnableHandler(false);
        }
    }
    public void JoyStickButtonPressed()
    {
        if (!joyStick_TiltButton)
        {
            joyStick_TiltButton = true;
            JoyStickEnableHandler(joyStick_TiltButton);
        }
    }
    private void JoyStickEnableHandler(bool state)
    {
        //levelController.ChangeJoyStickState(state);
        tiltButtonObject.SetActive(state);
        if (state) joyStickRect.position = new Vector3(Screen.width * 0.5f, 350, 0);
        joyStickButtonObject.SetActive(!state);
#if !UNITY_EDITOR
        if (state)
        {
            InputSystem.DisableDevice(Accelerometer.current);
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

    private void OnMuteButtonPressed()
    {
        OnMute.Raise();
        umMuteButton.gameObject.SetActive(true);
        muteButton.gameObject.SetActive(false);
    }

    private void OnUnMuteButtonPressed()
    {
        OnUnMute.Raise();
        muteButton.gameObject.SetActive(true);
        umMuteButton.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        thisPointer = null;
        OnGiftRewardAdded.Event -= GiftRewardUpdate;
        OnStartLevel.Event -= LoadInventory;

        muteButton.onClick.RemoveAllListeners();
        umMuteButton.onClick.RemoveAllListeners();

#if !UNITY_EDITOR
        InputSystem.DisableDevice(Accelerometer.current);
#endif
    }
}
