using System.Collections;
using UnityEngine;

public class WinStateTrigger : MonoBehaviour
{
    [SerializeField] private float radiusOfWinSpace = 0.3f;
    [SerializeField] private LayerMask collidingLayer;


    private int activeBallCount = 1;
    private GameManager gameManager;
    private Coroutine counterCoroutine = null;
    void Start()
    {
        gameManager = GameManager.Instance;
        activeBallCount = gameManager.LevelBallCount;
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger Enter in WinState Trigger");
        if(counterCoroutine == null)
        {
            counterCoroutine = StartCoroutine(CountScoredBalls());
        }
    }
    private IEnumerator CountScoredBalls()
    {
        yield return new WaitForSeconds(0.2f);
        int pottedCount = Physics.OverlapSphere(transform.position, radiusOfWinSpace, collidingLayer).Length;
        Debug.Log("Counting Potted Balls : "+ pottedCount + activeBallCount);
        if (pottedCount == activeBallCount)
        {
            gameManager.LevelComplete?.Invoke();
        }
        counterCoroutine = null;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(transform.position, radiusOfWinSpace);
    }
}
