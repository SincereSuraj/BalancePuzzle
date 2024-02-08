using Reusables.ScriptableObjectScripts.EventSystemScripts;
using System;
using System.Collections;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;
using Random = UnityEngine.Random;

public class WinStateTrigger : MonoBehaviour
{
    [SerializeField] private float radiusOfWinSpace = 0.3f;
    [SerializeField] private LayerMask collidingLayer;

    private int activeBallCount = 1, currentLevel = 1;
    private GameManager gameManager;
    private Coroutine counterCoroutine = null;

    [SerializeField]
    private InventoryEventSO OnWinStateEnter;

    [SerializeField]
    private AudioEventChannelSO OnSfxPlay;
    [SerializeField]
    private AudioClip keyTakeAudioClip;

    void Start()
    {
        gameManager = GameManager.Instance;

        if (gameManager != null)
        {
            activeBallCount = gameManager.BallCount;
            currentLevel = gameManager.Level;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (counterCoroutine == null)
        {
            counterCoroutine = StartCoroutine(CountScoredBalls());
        }
    }
    private IEnumerator CountScoredBalls()
    {
        yield return new WaitForSeconds(1);
        Collider[] col = Physics.OverlapSphere(transform.position, radiusOfWinSpace, collidingLayer);
        Inventory inventory = new Inventory();
        foreach (Collider c in col)
        {
            inventory.hasKey = inventory.hasKey || c.GetComponent<PinBall>().GetInventory().hasKey;
        }
        int pottedCount = col.Length;
        if (pottedCount == activeBallCount)
        {
            inventory.levelCoinReward = Random.Range(10, 20 + currentLevel);
            inventory.levelXpReward = Random.Range(1, 3) * currentLevel * 10;
            OnWinStateEnter.Raise(inventory);
            OnSfxPlay.Raise(keyTakeAudioClip);
        }
        counterCoroutine = null;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(transform.position, radiusOfWinSpace);
    }
}
