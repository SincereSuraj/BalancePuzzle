using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuSoundHandler : MonoBehaviour
{
    public AudioSource bgSource, audioSource;
    public AudioClip openSettingAudio, closeSettingAudio,selctAudio,clickAudio;

    public void PlayOpenSettingSound() => audioSource.PlayOneShot(openSettingAudio);
    public void PlayCloseSettingSound() => audioSource.PlayOneShot(closeSettingAudio);
    public void SelectSound() => audioSource.PlayOneShot(selctAudio);
    public void ClickSound() => audioSource.PlayOneShot(clickAudio);
}
