using Helpers;
using System.Linq;
using UnityEngine;
using static BalancePuzzle.Generator.MazeLevelData;

namespace BalancePuzzle.Generator
{
    public class MazeGenerator : MonoBehaviour
    {
        [field: SerializeField]
        public MazeDataSO MazeLevelDataSO { get; private set; }
        [SerializeField]
        private Transform mazeRingParentTransform;

        private int[] _listOfIndexesOfNonSpawningParts;
        private int[] _listOfIndexesOfBlocksToBeGenerated;

        public MazeLevelData MazeLevelData { get; private set; }

        private void Start()
        {
            DestroyPreviousRingAndGenerateRing();  
        }

        private void LoadRing()
        {
            MazeLevelData mazeLevelData = JsonSaveLoad<MazeLevelData>.Load($"{GeneratorConstants.SaveLevelPath}/{MazeLevelDataSO.name}.json");

            for (int i = 0; i < mazeLevelData.rings.Length; i++)
            {
                int totalLoops = Mathf.CeilToInt(360 / MazeLevelDataSO.mazeData[i].ringAngleOffset);
                GameObject mazeRingsParent = new($"MazeRingsParent {i}");
                mazeRingsParent.transform.SetParent(mazeRingParentTransform);
                mazeRingsParent.transform.localScale = Vector3.one;

                _listOfIndexesOfNonSpawningParts = mazeLevelData.rings[i].gaps;
                _listOfIndexesOfBlocksToBeGenerated = mazeLevelData.rings[i].blocks;

                for (int j = 0; j < totalLoops; j++)
                {
                    if (_listOfIndexesOfNonSpawningParts.ToList().FindIndex(value => value == j) != -1) continue;

                    GameObject mazeRing = Instantiate(MazeLevelDataSO.mazeData[i].ringGameobject, mazeRingsParent.transform);
                    if (i < MazeLevelDataSO.mazeData.Length - 2 &&
                        _listOfIndexesOfBlocksToBeGenerated.ToList().FindIndex(value => value == j) != -1)
                    {
                        SpawnBlock(mazeRing.transform);
                    }
                    mazeRing.transform.rotation = Quaternion.Euler(0, j * MazeLevelDataSO.mazeData[i].ringAngleOffset, 0);
                }
            }
        }

        private void SpwanRing()
        {
            MazeLevelData = new MazeLevelData()
            {
                rings = new Ring[MazeLevelDataSO.mazeData.Length]
            };

            for (int i = 0; i < MazeLevelDataSO.mazeData.Length; i++)
            {
                int totalLoops = Mathf.CeilToInt(360 / MazeLevelDataSO.mazeData[i].ringAngleOffset);
                GameObject mazeRingsParent = new($"MazeRingsParent {i}");
                mazeRingsParent.transform.SetParent(mazeRingParentTransform);
                mazeRingsParent.transform.localScale = Vector3.one;
                int howManyToDestroy = MazeLevelDataSO.mazeData[i].howManyToDestory;
                _listOfIndexesOfNonSpawningParts = SelectRingGapAndBlockIndexes(totalLoops, howManyToDestroy, out _listOfIndexesOfBlocksToBeGenerated);

                MazeLevelData.rings[i] = new Ring()
                {
                    gaps = _listOfIndexesOfNonSpawningParts,
                    blocks = _listOfIndexesOfBlocksToBeGenerated
                };

                for (int j = 0; j < totalLoops; j++)
                {
                    if (_listOfIndexesOfNonSpawningParts.ToList().FindIndex(value => value == j) != -1) continue;

                    GameObject mazeRing = Instantiate(MazeLevelDataSO.mazeData[i].ringGameobject, mazeRingsParent.transform);
                    if(i < MazeLevelDataSO.mazeData.Length - 2 &&
                        _listOfIndexesOfBlocksToBeGenerated.ToList().FindIndex(value => value == j) != -1)
                    {
                        SpawnBlock(mazeRing.transform);
                    }
                    mazeRing.transform.rotation = Quaternion.Euler(0, j * MazeLevelDataSO.mazeData[i].ringAngleOffset, 0);
                }
            }
        }

        private int[] SelectRingGapAndBlockIndexes(int numberOfPartsInRing, int howManyToDestroy, out int[] selectedBlockIndex)
        {
            if (howManyToDestroy <= 0)
            {
                selectedBlockIndex = new int[0];
                return new int[0];
            }
            int[] ringPartsToNotSpawn = new int[howManyToDestroy];
            int[] blockCount = new int[howManyToDestroy];

            int sectionDivision = numberOfPartsInRing / howManyToDestroy;
            int threshold = Mathf.RoundToInt(sectionDivision * Random.Range(0.2f, 0.5f));

            for (int i = 0; i < howManyToDestroy; i++)
            {
                int selectedPart = Random.Range((i * sectionDivision + threshold), (i + 1) * sectionDivision);
                int blockPart = Random.Range((i * sectionDivision), (i + 1) * sectionDivision);
                if (selectedPart == blockPart) blockPart = Mathf.Min(++blockPart, (i + 1) * sectionDivision - 1);
                blockCount[i] = blockPart;
                ringPartsToNotSpawn[i] = selectedPart;
            }

            selectedBlockIndex = blockCount;
            return ringPartsToNotSpawn;
        }

        private void DestroyPreviousRingAndGenerateRing()
        {
            Random.InitState(MazeLevelDataSO.levelSeed);
            DestroyMazeRingParents();
            //SpwanRing();
            LoadRing();
        }

        public void GenerateRing(int seed)
        {
            Random.InitState(seed);
            SpwanRing();
        }

        private void SpawnBlock(Transform ringTransform)
        {
            Vector3 center = ringTransform.GetComponent<MeshRenderer>().localBounds.center;
            center.y = center.z = 0;
            Instantiate(MazeLevelDataSO.block, center, Quaternion.identity, ringTransform);
        }

        private void DestroyMazeRingParents()
        {
            foreach (Transform mazeParentTransform in mazeRingParentTransform) Destroy(mazeParentTransform.gameObject);
        }

        public Transform GetMazeRingParentTransform() => mazeRingParentTransform;
    }
}
