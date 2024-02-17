using BalancePuzzle.UIAnimationScripts;
using Reusables.ScriptableObjectScripts.EventSystemScripts;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BalancePuzzle.UI
{
    public class ButtonClick : MonoBehaviour, IPointerClickHandler, IPointerUpHandler
    {
        [Header("Audio Clips")]
        [SerializeField]
        private AudioClip clickAudioClip;

        [Header("Events")]
        [SerializeField]
        private AudioEventChannelSO OnSfxAudioPlay;

        [Header("Animation")]
        [SerializeField]
        private UIAnimation uiAnimation;

        private bool _canBeClicked = true;

        public void OnPointerClick(PointerEventData eventData)
        {

        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!_canBeClicked) return;
            _canBeClicked = false;
            OnSfxAudioPlay.Raise(clickAudioClip);
            uiAnimation.BounceEffect(transform, new Vector3(0.2f, 0.2f, 0.2f), new Vector3(0.2f, 0.2f, 0.2f), () =>
            {
                _canBeClicked = true;
            });
        }
    }
}
