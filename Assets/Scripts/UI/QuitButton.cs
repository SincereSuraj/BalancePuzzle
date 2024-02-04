using Helpers;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.InputSystem.InputAction;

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
            action.started += Quit;
            action.Enable();
        }

        private void Quit(CallbackContext ctx)
        {
            OnQuitButtonPressed();
        }

        private void Start()
        {
            quitButton.onClick.AddListener(OnQuitButtonPressed);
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
            action.started -= Quit;
            action.Disable();
        }

        private void OnDestroy()
        {
            quitButton.onClick.RemoveAllListeners();
        }
    }
}
