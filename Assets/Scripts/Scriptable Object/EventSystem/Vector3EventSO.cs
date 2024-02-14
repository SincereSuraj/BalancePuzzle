using System;
using UnityEngine;

namespace Reusables.ScriptableObjectScripts.EventSystemScripts
{
    [CreateAssetMenu(fileName = "Game Event", menuName = "Scriptable Objects/Event/Vector3 Event", order = 0)]
    public class Vector3EventSO : ScriptableObject
    {
        public Action<Inventory> Event;

        public void Raise(Inventory inventory)
        {
            Event?.Invoke(inventory);
        }
    }
}
