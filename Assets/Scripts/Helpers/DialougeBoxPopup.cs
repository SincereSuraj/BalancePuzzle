using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Helpers
{
    public class DialougeBoxPopup : MonoBehaviour
    {
        [SerializeField]
        private GameObject dialougeBox;

        [SerializeField]
        private TMP_Text questionText;
        [SerializeField]
        private Button[] buttons;

        public void ShowDialouge(Dictionary<string, Action> buttonProps, string question = null)
        {
            if(question != null) questionText.text = question;
            dialougeBox.SetActive(true);

            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].GetComponentInChildren<TMP_Text>().text = buttonProps.ElementAt(i).Key;
                buttons[i].onClick.AddListener(new UnityAction(buttonProps.ElementAt(i).Value));
            }
        }

        public void HideDialugeBox()
        {
            RemoveButtonListeners();
            dialougeBox.SetActive(false);
        }

        private void RemoveButtonListeners()
        {
            foreach (Button button in buttons)
            {
                button.onClick.RemoveAllListeners();
            }
        }

        private void OnDisable()
        {
            RemoveButtonListeners();
        }
    }
}
