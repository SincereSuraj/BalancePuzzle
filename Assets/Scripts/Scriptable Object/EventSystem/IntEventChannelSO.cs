using UnityEngine;
using UnityEngine.Events;

namespace Reusables.ScriptableObjectScripts.EventSystemScripts
{
    [CreateAssetMenu(fileName = "Game Event", menuName = "Scriptable Objects/Event/Int Game Event", order = 0)]
    public class IntEventChannelSO : ScriptableObject
    {
        public UnityAction<float> Event;

        public void Raise(float value)
        {
            Event?.Invoke(value);
        }
    }
}
