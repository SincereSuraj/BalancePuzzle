using UnityEngine;

public class PinBall : MonoBehaviour
{
    private Inventory inventory;

    private void Start()
    {
        inventory = new Inventory { hasKey = false, levelCoinReward = 0, levelXpReward = 0 };
    }
    public Inventory GetInventory()
    {
        return inventory;
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Key"))
        {
            inventory.hasKey = true;
            UIHandler.UpdateKeyInventory(GameManager.Instance.Key + 1);
            collision.gameObject.SetActive(false); // Replace with key grab animation
        }
    }
}
public struct Inventory
{
    public bool hasKey;
    public int levelXpReward;
    public int levelCoinReward;
}

