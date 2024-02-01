using UnityEngine;
using UnityEngine.Events;

namespace Reusables.ScriptableObjectScripts.EventSystemScripts
{
    [CreateAssetMenu(fileName = "Game Event", menuName = "Scriptable Objects/Event/Float Game Event", order = 0)]
    public class FloatEventChannelSO : ScriptableObject
    {
        public UnityAction<float> Event;

        public void Raise(float value)
        {
            Event?.Invoke(value);
        }
    }
}
