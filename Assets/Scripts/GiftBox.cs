using Reusables.ScriptableObjectScripts.EventSystemScripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class GiftBox : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image lockImg;
    [SerializeField] private TextMeshProUGUI value;

    // <coin, diamond>
    [SerializeField]
    private IntIntEventChangeSO OnBoxOpen;
    private void OnEnable()
    {
        button.interactable = true;
        value.text = string.Empty;
    }
    public void GiftButtonPressed()
    {
        button.interactable = false;
        if (Random.Range(0, 10) > 1)
        {
            int coins = Random.Range(20, 50);
            value.text = coins.ToString() + " Coins";
            OnBoxOpen.Raise(coins, 0);
        }
        else
        {
            int diamonds = Random.Range(1, 2);
            value.text = diamonds.ToString() + " Diamonds";
            OnBoxOpen.Raise(0, diamonds);
        }
    }
}
