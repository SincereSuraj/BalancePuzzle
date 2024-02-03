using System;
using UnityEngine;

namespace Reusables.ScriptableObjectScripts.EventSystemScripts
{
    [CreateAssetMenu(fileName = "Game Event", menuName = "Scriptable Objects/Event/Audio Game Event", order = 0)]
    public class AudioEventChannelSO : ScriptableObject
    {
        public Action<AudioClip> Event;

        public void Raise(AudioClip clip)
        {
            Event?.Invoke(clip);
        }
    }
}
