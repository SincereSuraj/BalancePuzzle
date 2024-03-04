using Reusables.ScriptableObjectScripts.EventSystemScripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BalancePuzzle.UI
{
    public class CollectablesUI : MonoBehaviour
    {
        [Header("Events")]
        [SerializeField]
        private Image[] starImages;
        [SerializeField]
        private Sprite collectedStarSprite;
        [SerializeField]
        private Sprite unCollectedStarSprite;
        [SerializeField]
        private TMP_Text coinText;
        [SerializeField]
        private TMP_Text diamondText;

        [Header("Events")]
        [SerializeField]
        private IntEventChannelSO OnStarCollected;
        [SerializeField]
        private IntEventChannelSO OnCoinCollected;
        [SerializeField]
        private IntEventChannelSO OnDiamondCollected;

        private void Awake()
        {
            OnStarCollected.Event += StarCollectedUI;
            OnCoinCollected.Event += CoinCollectedUI;
            OnDiamondCollected.Event += DiamondCollectedUI;
        }

        private void StarCollectedUI(int stars)
        {
            print(stars);
            for(int i = 0; i < stars; i++)
            {
                starImages[i].sprite = collectedStarSprite;
            }
            for(int i = stars; i < starImages.Length; i++)
            {
                starImages[i].sprite = unCollectedStarSprite;
            }
        }

        private void CoinCollectedUI(int coins)
        {
            coinText.text = coins.ToString();
        }

        private void DiamondCollectedUI(int diamonds)
        {
            diamondText.text = diamonds.ToString();
        }

        private void OnDestroy()
        {
            OnStarCollected.Event -= StarCollectedUI;
            OnCoinCollected.Event -= CoinCollectedUI;
            OnDiamondCollected.Event -= DiamondCollectedUI;
        }
    }
}
