using Helpers;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace BalancePuzzle.UI
{
    public class QuitButton : MonoBehaviour
    {
        [SerializeField]
        private Button quitButton;

        [SerializeField]
        private DialougeBoxPopup dialougeBoxPopup;

        [SerializeField]
        private InputAction action;

        private void OnEnable()
        {
            print(Keyboard.current);
            action.Enable();
        }

        private void Start()
        {
            quitButton.onClick.AddListener(OnQuitButtonPressed);
        }

        private void Update()
        {
            if(action.WasPerformedThisFrame())
            {
                OnQuitButtonPressed();
            }
        }

        private void OnQuitButtonPressed()
        {
            dialougeBoxPopup.ShowDialouge(
                new()
                {
                    {
                        "Yes",
                        () =>
                        {
                            Debug.Log("Yes Clicked");
                            dialougeBoxPopup.HideDialugeBox();
                        }
                    }, {
                        "Cancel",
                        () =>
                        {
                            dialougeBoxPopup.HideDialugeBox();
                        }
                    },
                });
        }
        
        private void OnDisable()
        {
            action.Disable();
        }

        private void OnDestroy()
        {
            quitButton.onClick.RemoveAllListeners();
        }
    }
}
