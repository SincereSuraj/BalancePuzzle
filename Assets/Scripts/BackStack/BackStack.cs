using Helpers;
using System.Collections.Generic;
using UnityEngine;

namespace BalancePuzzle.BackStackScripts
{
    public class BackStack : Singleton<BackStack>
    {
        [SerializeField]
        private BackStackEventSO OnBackStackEvent;

        private Stack<GameObject> _backStack;

        protected override void Awake()
        {
            base.Awake();

            OnBackStackEvent.GameObjectEvent += BackStackPerform;
        }

        private void BackStackPerform(GameObject gameObject)
        {
            gameObject.SetActive(true);
            _backStack.Push(gameObject);
        }

        public void UndoBackStack()
        {
            GameObject popedObject = _backStack.Pop();
            popedObject.SetActive(false);
        }

        private void OnDestroy()
        {
            OnBackStackEvent.GameObjectEvent -= BackStackPerform;
        }
    }
}
