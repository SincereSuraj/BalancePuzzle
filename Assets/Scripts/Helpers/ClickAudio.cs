using Reusables.ScriptableObjectScripts.EventSystemScripts;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Helpers
{
    public class ClickAudio : MonoBehaviour, IPointerClickHandler, IPointerDownHandler
    {
        [Header("Audio Clips")]
        [SerializeField]
        private AudioClip clickAudioClip;

        [Header("Events")]
        [SerializeField]
        private AudioEventChannelSO OnSfxAudioPlay;

        public void OnPointerClick(PointerEventData eventData)
        {

        }

        public void OnPointerDown(PointerEventData eventData)
        {
            Play();
        }

        private void Play()
        {
            OnSfxAudioPlay.Raise(clickAudioClip);
        }
    }
}
