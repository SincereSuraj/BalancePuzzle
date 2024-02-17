using DG.Tweening;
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

        private void Start()
        {
            settingButton.onClick.AddListener(ScaleAnimate);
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

        private void OnDestroy()
        {
            settingButton.onClick.RemoveAllListeners();
        }
    }
}
