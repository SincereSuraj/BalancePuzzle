using System;
using UnityEngine;

namespace Reusables.ScriptableObjectScripts.EventSystemScripts
{
    [CreateAssetMenu(fileName = "Game Event", menuName = "Scriptable Objects/Event/Int Game Event", order = 0)]
    public class IntEventChannelSO : ScriptableObject
    {
        public Action<int> Event;

        public void Raise(int value)
        {
            Event?.Invoke(value);
        }
    }
}
