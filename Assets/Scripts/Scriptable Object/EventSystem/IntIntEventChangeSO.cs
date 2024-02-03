using System;
using UnityEngine;

namespace Reusables.ScriptableObjectScripts.EventSystemScripts
{
    [CreateAssetMenu(fileName = "Game Event", menuName = "Scriptable Objects/Event/Int Int Game Event", order = 0)]
    public class IntIntEventChangeSO : ScriptableObject
    {
        public Action<int, int> Event;

        public void Raise(int value1, int value2)
        {
            Event?.Invoke(value1, value2);
        }
    }
}
