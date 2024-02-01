using UnityEngine;

namespace Reusables.ScriptableObjectScripts
{
    [CreateAssetMenu(fileName = "Audio Data", menuName = "Scriptable Objects/Audio Data", order = 0)]
    public class AudioData : ScriptableObject
    {
        [SerializeField]
        private bool mute;

        public bool GetMute() => mute;
        public void SetMute(bool mute) => this.mute = mute;
    }
}
