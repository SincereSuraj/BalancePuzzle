using Reusables.ScriptableObjectScripts.EventSystemScripts;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GiftPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI keyCountText;
    [SerializeField] private Image[] keysImg;                              // change color to darker to show on keys
    [SerializeField] private GameObject GetMoreKeysButton;
    [SerializeField] private GameObject ButtonGroup;
    [SerializeField] private GameObject ConclusionPanel;

    // <coin, diamond>
    [SerializeField]
    private IntIntEventChangeSO OnGiftRewardAdded;
    [SerializeField]
    private IntIntEventChangeSO OnBoxOpen;

    private int keyCount = 3;

    private int rewardCoin = 0, rewardDiamond = 0;
    private void OnEnable()
    {
        GetMoreKeysButton.SetActive(true);
        ButtonGroup.SetActive(false);

        keyCount = 3;
        rewardCoin = rewardDiamond = 0;
    }
    private void Start()
    {
        OnBoxOpen.Event += CollectFromGift;
    }
    private void CollectFromGift(int coins, int diamonds)
    {
        keyCount--;
        UpdateKeyCount();
        rewardCoin += coins;
        rewardDiamond += diamonds;
        if (keyCount <= 0)
        {
            ButtonGroup.SetActive(true);
        }
    }
    public void GetMoreKey()        // Later convert to show rewarded adds and reward one key
    {
        keyCount += 2;
        UpdateKeyCount();
        GetMoreKeysButton.SetActive(false);
        ButtonGroup.SetActive(false);
    }
    public void TakeAndContinue()
    {
        OnGiftRewardAdded.Raise(rewardCoin, rewardDiamond);
        gameObject.SetActive(false);
        ConclusionPanel.SetActive(true);
    }

    private void UpdateKeyCount()
    {
        keyCountText.text = keyCount.ToString();
        int i;
        for (i = 0; i < keyCount; i++)
        {
            keysImg[i].color = Color.white;
        }
        for (; i < keysImg.Length; i++)
        {
            keysImg[i].color = Color.gray;
        }
    }
    private void OnDestroy()
    {
        OnBoxOpen.Event -= CollectFromGift;
    }
}
