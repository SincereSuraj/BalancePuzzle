using UnityEngine;
using UnityEngine.EventSystems;

namespace BalancePuzzle
{
    public class SkinButton : MonoBehaviour, IPointerClickHandler, IPointerUpHandler
    {
        [SerializeField]
        private GameObject skinPanel;

        public void OnPointerClick(PointerEventData eventData)
        {

        }

        public void OnPointerUp(PointerEventData eventData)
        {
            skinPanel.SetActive(true);
        }
    }
}
