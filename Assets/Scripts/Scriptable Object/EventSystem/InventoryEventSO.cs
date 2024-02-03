using System;
using UnityEngine;

namespace Reusables.ScriptableObjectScripts.EventSystemScripts
{
    [CreateAssetMenu(fileName = "Game Event", menuName = "Scriptable Objects/Event/Inventory Event", order = 0)]
    public class InventoryEventSO : ScriptableObject
    {
        public Action<Inventory> Event;

        public void Raise(Inventory inventory)
        {
            Event?.Invoke(inventory);
        }
    }
}
