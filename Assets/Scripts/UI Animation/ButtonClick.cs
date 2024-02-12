using UnityEngine;
using UnityEngine.EventSystems;

namespace BalancePuzzle
{
    public class ButtonClick : MonoBehaviour, IPointerClickHandler, IPointerUpHandler
    {
        [SerializeField]
        private UIAnimation uiAnimation;

        private bool _canBeClicked = true;

        public void OnPointerClick(PointerEventData eventData)
        {

        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!_canBeClicked) return;
            _canBeClicked = false;
            uiAnimation.BounceEffect(transform, () =>
            {
                _canBeClicked = true;
                print("Animation Completed!!!");
            });
        }
    }
}
