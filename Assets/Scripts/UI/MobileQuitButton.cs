using Helpers;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

namespace BalancePuzzle.UI
{
    public class MobileQuitButton : MonoBehaviour
    {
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

        private void OnQuitButtonPressed()
        {
            dialougeBoxPopup.ShowDialouge(
                new()
                {
                    {
                        "Yes",
                        () =>
                        {
                            #if UNITY_EDITOR
                            EditorApplication.isPlaying = false;
                            #endif

                            Application.Quit();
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
    }
}
