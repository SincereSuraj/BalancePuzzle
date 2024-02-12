using Reusables.ScriptableObjectScripts.EventSystemScripts;
using Helpers;
using UnityEngine;
using UnityEngine.Audio;
using Reusables.ScriptableObjectScripts;

namespace BalancePuzzle.ManagerScripts
{
    public class SoundManager : MonoBehaviour
    {
        [Header("Audio Sources")]
        [SerializeField]
        private AudioSource backgroundMusicAudioSource;
        [SerializeField]
        private AudioSource musicAudioSource;
        [SerializeField]
        private AudioSource sfxAudioSource;

        [Header("Audio Mixer")]
        [SerializeField]
        private AudioMixer audioMixer;
        [SerializeField]
        private AudioMixerSnapshot muteSnapshot;
        [SerializeField]
        private AudioMixerSnapshot unmuteSnapshot;

        [Header("Data")]
        [SerializeField]
        private AudioData audioData;

        [Header("Audio Mixer Data")]
        [SerializeField]
        private float muteUnmuteTransitionTime = 0.3f;

        [Header("Events")]
        [SerializeField]
        private AudioEventChannelSO OnSfxAudioPlay;
        [SerializeField]
        private AudioEventChannelSO OnMusicAudioPlay;
        [SerializeField]
        private VoidEventChannelSO OnMute;
        [SerializeField]
        private VoidEventChannelSO OnUnMute;

        private void OnEnable()
        {
            OnSfxAudioPlay.Event += PlaySfxAudio;
            OnMusicAudioPlay.Event += PlayMusicAudio;
            OnMute.Event += Mute;
            OnUnMute.Event += UnMute;
        }

        private void PlayMusicAudio(AudioClip clip)
        {
            musicAudioSource.clip = clip;
            musicAudioSource.Play();
        }

        private void PlaySfxAudio(AudioClip clip)
        {
            sfxAudioSource.PlayOneShot(clip);
        }

        public void StopMusicAudio()
        {
            musicAudioSource.Stop();
        }

        private void Mute()
        {
            muteSnapshot.TransitionTo(muteUnmuteTransitionTime);
            audioData.SetMute(true);
            GameManager.Instance.playerSettings.settings.soundState = false;
            GameManager.Instance.playerSettings.WritePlayerSettings();
        }

        private void UnMute()
        {
            unmuteSnapshot.TransitionTo(muteUnmuteTransitionTime);
            audioData.SetMute(false);
            GameManager.Instance.playerSettings.settings.soundState = true;
            GameManager.Instance.playerSettings.WritePlayerSettings();
        }

        private void OnDisable()
        {
            OnSfxAudioPlay.Event -= PlaySfxAudio;
            OnMusicAudioPlay.Event -= PlayMusicAudio;
            OnMute.Event -= Mute;
            OnUnMute.Event -= UnMute;
        }
    }
}
