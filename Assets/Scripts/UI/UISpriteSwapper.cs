using UnityEngine;
using UnityEngine.UI;

namespace BalancePuzzle.UI
{
    public class UISpriteSwapper : MonoBehaviour
    {
        private Button _button;

        [Header("Sprite Swap")]
        [SerializeField]
        private Sprite onSprite;
        [SerializeField]
        private Sprite offSprite;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(SwapUI);
        }

        private void SwapUI()
        {
            if (_button.image.sprite == offSprite)
                _button.image.sprite = onSprite;
            else
                _button.image.sprite = offSprite;
        }

        private void OnDisable()
        {
            _button.onClick.RemoveAllListeners();
        }
    }
}
