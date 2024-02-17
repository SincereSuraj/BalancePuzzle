using BalancePuzzle.UI;
using DG.Tweening;
using Reusables.ScriptableObjectScripts.EventSystemScripts;
using UnityEngine;
using UnityEngine.UI;

namespace BalancePuzzle
{
    public class SettingPanel : MonoBehaviour
    {
        [Header("Animation Data")]
        [SerializeField]
        private float yHeightScaleMaximum = 450;
        [SerializeField]
        private float yHeightScaleMininum = 100;
        [SerializeField]
        private float timeToScale = 0.4f;
        private bool isSettingOpen;

        [Header("Components")]
        [SerializeField]
        private RectTransform settingRectTransform;
        [SerializeField]
        private Button settingButton;

        [Header("Sound Settings")]
        [SerializeField]
        private Button soundButton;
        [SerializeField]
        private UISpriteSwapper soundSpriteSwapper;

        [Header("Events")]
        [SerializeField]
        private VoidEventChannelSO OnMute;
        [SerializeField]
        private VoidEventChannelSO OnUnMute;

        private void Start()
        {
            settingButton.onClick.AddListener(ScaleAnimate);
            soundButton.onClick.AddListener(SoundControl);

            LoadSettings();
        }

        private void ScaleAnimate()
        {
            switch (isSettingOpen)
            {
                case false:
                    settingRectTransform.DOSizeDelta(new Vector2(settingRectTransform.sizeDelta.x, yHeightScaleMaximum), timeToScale).OnComplete(() =>
                    {
                        isSettingOpen = true;
                    });
                    break;
                case true:
                    settingRectTransform.DOSizeDelta(new Vector2(settingRectTransform.sizeDelta.x, yHeightScaleMininum), timeToScale).OnComplete(() =>
                    {
                        isSettingOpen = false;
                    });
                    break;
            }
        }

        private void LoadSettings()
        {
            LoadSound();
        }

        private void SoundControl()
        {
            if (GameManager.Instance.playerSettings.settings.soundState)
                OnMuteButtonPressed();
            else
                OnUnMuteButtonPressed();
        }

        private void LoadSound()
        {
            if (GameManager.Instance.playerSettings.settings.soundState)
                OnUnMuteButtonPressed();
            else
                OnMuteButtonPressed();
        }

        private void OnMuteButtonPressed()
        {
            OnMute.Raise();
            soundSpriteSwapper.SwapUI(soundButton.image, false);
        }

        private void OnUnMuteButtonPressed()
        {
            OnUnMute.Raise();
            soundSpriteSwapper.SwapUI(soundButton.image, true);
        }

        private void OnDestroy()
        {
            settingButton.onClick.RemoveAllListeners();
            soundButton.onClick.RemoveAllListeners();
        }
    }
}
