using UnityEngine;
using UnityEngine.Events;

namespace Reusables.ScriptableObjectScripts.EventSystemScripts
{
    [CreateAssetMenu(fileName = "Game Event", menuName = "Scriptable Objects/Event/Void Game Event", order = 0)]
    public class VoidEventChannelSO : ScriptableObject
    {
        public UnityAction Event;

        public void Raise()
        {
            Event?.Invoke();
        }
    }
}
