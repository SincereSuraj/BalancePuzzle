using System.Linq;
using UnityEngine;

namespace BalancePuzzle.Generator
{
    public class MazeGenerator : MonoBehaviour
    {
        [SerializeField]
        private MazeDataSO mazeLevelDataSO;
        [SerializeField]
        private Transform mazeRingParentTransform;

        private void Start()
        {
            DestroyPreviousRingAndGenerateRing();  
        }

        private void SpwanRing()
        {
            for (int i = 0; i < mazeLevelDataSO.mazeData.Length; i++)
            {
                int totalLoops = Mathf.CeilToInt(360 / mazeLevelDataSO.mazeData[i].ringAngleOffset);
                GameObject mazeRingsParent = new($"MazeRingsParent {i}");
                mazeRingsParent.transform.SetParent(mazeRingParentTransform);
                mazeRingsParent.transform.localScale = Vector3.one;
                int howManyToDestroy = mazeLevelDataSO.mazeData[i].howManyToDestory;
                int[] listOfIndexesOfNonSpawningParts = SelectUnspawnableRingParts(totalLoops, howManyToDestroy);

                for (int j = 0; j < totalLoops; j++)
                {
                    if (listOfIndexesOfNonSpawningParts.ToList().FindIndex(value => value == j) != -1) continue;

                    GameObject mazeRing = Instantiate(mazeLevelDataSO.mazeData[i].ringGameobject, mazeRingsParent.transform);
                    mazeRing.transform.rotation = Quaternion.Euler(0, j * mazeLevelDataSO.mazeData[i].ringAngleOffset, 0);
                }
            }
        }

        private int[] SelectUnspawnableRingParts(int numberOfPartsInRing, int howManyToDestroy)
        {
            int[] ringPartsToNotSpawn = new int[howManyToDestroy];

            for(int i = 0; i < ringPartsToNotSpawn.Length; i++)
            {
                int selectedPart = Random.Range(0, numberOfPartsInRing);
                ringPartsToNotSpawn[i] = selectedPart;
            }

            return ringPartsToNotSpawn;
        }

        private void DestroyPreviousRingAndGenerateRing()
        {
            Random.InitState(mazeLevelDataSO.levelSeed);
            DestroyMazeRingParents();
            SpwanRing();
        }

        public void GenerateRing(int seed)
        {
            Random.InitState(seed);
            SpwanRing();
        }

        private void DestroyMazeRingParents()
        {
            foreach (Transform mazeParentTransform in mazeRingParentTransform) Destroy(mazeParentTransform.gameObject);
        }

        public Transform GetMazeRingParentTransform() => mazeRingParentTransform;
        public MazeDataSO GetMazeDataSO() => mazeLevelDataSO;
    }
}
