using UnityEngine;
using UnityEngine.UI;

namespace BalancePuzzle.UI
{
    public class UISpriteSwapper : MonoBehaviour
    {
        [Header("Sprite Swap")]
        [SerializeField]
        private Sprite onSprite;
        [SerializeField]
        private Sprite offSprite;

        public void SwapUI(Image image, bool on)
        {
            if (on)
                image.sprite = onSprite;
            else
                image.sprite = offSprite;
        }
    }
}
