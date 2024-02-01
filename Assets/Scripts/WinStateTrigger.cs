using System;
using System.Collections;
using UnityEngine;

public class WinStateTrigger : MonoBehaviour
{
    [SerializeField] private float radiusOfWinSpace = 0.3f;
    [SerializeField] private LayerMask collidingLayer;
    //[SerializeField] private GameObject winMenu;

    private int activeBallCount = 1;
    private GameManager gameManager;
    private Coroutine counterCoroutine = null;
    void Start()
    {
        gameManager = GameManager.Instance;

        if(gameManager != null ) 
        {
            activeBallCount = gameManager.BallCount;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if(counterCoroutine == null)
        {
            counterCoroutine = StartCoroutine(CountScoredBalls());
        }
    }
    private IEnumerator CountScoredBalls()
    {
        yield return new WaitForSeconds(1);
        int pottedCount = Physics.OverlapSphere(transform.position, radiusOfWinSpace, collidingLayer).Length;
        if (pottedCount == activeBallCount)
        {
            //winMenu.SetActive(true);
            WinMenu.OnWinStateEnter?.Invoke();
        }
        counterCoroutine = null;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(transform.position, radiusOfWinSpace);
    }
}
