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

        private int[] _listOfIndexesOfNonSpawningParts;
        private int[] _listOfIndexesOfBlocksToBeGenerated;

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
                _listOfIndexesOfNonSpawningParts = SelectRandomIndexesForNonSpawningParts(totalLoops, howManyToDestroy);
                _listOfIndexesOfBlocksToBeGenerated = SelectRandomIndexesForBlocks(totalLoops, howManyToDestroy);

                for (int j = 0; j < totalLoops; j++)
                {
                    if (_listOfIndexesOfNonSpawningParts.ToList().FindIndex(value => value == j) != -1) continue;

                    GameObject mazeRing = Instantiate(mazeLevelDataSO.mazeData[i].ringGameobject, mazeRingsParent.transform);
                    if(i < mazeLevelDataSO.mazeData.Length - 2 &&
                        _listOfIndexesOfBlocksToBeGenerated.ToList().FindIndex(value => value == j) != -1)
                    {
                        SpawnBlock(mazeRing.transform);
                    }
                    mazeRing.transform.rotation = Quaternion.Euler(0, j * mazeLevelDataSO.mazeData[i].ringAngleOffset, 0);
                }
            }
        }

        private void SpawnBlock(Transform ringTransform)
        {
            Vector3 center = ringTransform.GetComponent<MeshRenderer>().localBounds.center;
            center.y = center.z = 0;
            Instantiate(mazeLevelDataSO.block, center, Quaternion.identity, ringTransform);
        }

        private int[] SelectRandomIndexesForNonSpawningParts(int numberOfPartsInRing, int howManyToDestroy)
        {
            int[] ringPartsToNotSpawn = new int[howManyToDestroy];

            for(int i = 0; i < ringPartsToNotSpawn.Length; i++)
            {
                int selectedPart = Random.Range(0, numberOfPartsInRing);
                ringPartsToNotSpawn[i] = selectedPart;
            }

            return ringPartsToNotSpawn;
        }

        private int[] SelectRandomIndexesForBlocks(int numberOfPartsInRing, int howManyBlocks)
        {
            int[] blockCount = new int[howManyBlocks];

            for(int i = 0; i < blockCount.Length; i++)
            {
                int selectedPart = Random.Range(0, numberOfPartsInRing);
                blockCount[i] = selectedPart;
            }

            return blockCount;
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
