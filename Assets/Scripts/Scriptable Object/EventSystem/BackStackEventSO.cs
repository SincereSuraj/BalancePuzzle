using System;
using UnityEngine;

namespace BalancePuzzle
{
    [CreateAssetMenu(fileName = "Back Stack Event", menuName = "Scriptable Objects/Event/Back Stack Event", order = 0)]
    public class BackStackEventSO : ScriptableObject
    {
        public Action<GameObject> GameObjectEvent;

        public void RaiseGameObjectEvent(GameObject gameObject)
        {
            GameObjectEvent?.Invoke(gameObject);
        }
    }
}
