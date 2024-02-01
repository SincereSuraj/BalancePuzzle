using UnityEngine;
using UnityEngine.Events;

namespace Reusables.ScriptableObjectScripts.EventSystemScripts
{
    [CreateAssetMenu(fileName = "Game Event", menuName = "Scriptable Objects/Event/Audio Game Event", order = 0)]
    public class AudioEventChannelSO : ScriptableObject
    {
        public UnityAction<AudioClip> Event;

        public void Raise(AudioClip clip)
        {
            Event?.Invoke(clip);
        }
    }
}
