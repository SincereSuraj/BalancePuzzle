using System.Linq;
using UnityEngine;
using static BalancePuzzle.Generator.MazeLevel;

namespace BalancePuzzle.Generator
{
    public class MazeGenerator : MonoBehaviour
    {
        [field: SerializeField]
        public MazeDataSO MazeDataSO { get; private set; }
        [field: SerializeField]
        public MazeLevelDataSO MazeLevelDataSO { get; private set; }
        [field: SerializeField]
        public MazeJsonString[] MazeLevelJsonString { get; private set; }
        [field: SerializeField]
        public Transform MazeRingParentTransform {get; private set; }
        [field: SerializeField]
        public Transform BaseRingParentTransform { get; private set; }

        private int[] _listOfIndexesOfNonSpawningParts;
        private int[] _listOfIndexesOfBlocksToBeGenerated;

        [SerializeField]
        private bool isTestingLevel;
        [SerializeField]
        [Range(1, 6)]
        private int testLevel;

        public static event System.Action<float> OnSpawnBall;

        public MazeLevel MazeLevelData { get; private set; }

        private void Awake()
        {
            if(GameManager.Instance)
                GameManager.Instance.OnStartLevel += DestroyPreviousRingAndGenerateRing;
        }

        private void Start()
        {
            if (!isTestingLevel) return;
            DestroyPreviousRingAndGenerateRing(testLevel);
        }

        private void LoadRing(int level)
        {
            MazeLevel mazeLevelData = JsonUtility.FromJson<MazeLevel>(MazeLevelJsonString[level].levelJsonString);

            for (int i = 0; i < mazeLevelData.rings.Length; i++)
            {
                int totalLoops = Mathf.CeilToInt(360 / MazeDataSO.mazeData[i].ringAngleOffset);
                GameObject mazeRingsParent = new($"MazeRingsParent {i}");
                mazeRingsParent.transform.SetParent(MazeRingParentTransform);
                mazeRingsParent.transform.localScale = Vector3.one;

                _listOfIndexesOfNonSpawningParts = mazeLevelData.rings[i].gaps;
                _listOfIndexesOfBlocksToBeGenerated = mazeLevelData.rings[i].blocks;

                Instantiate(MazeDataSO.mazeData[i].baseRingGameobject, BaseRingParentTransform);
                for (int j = 0; j < totalLoops; j++)
                {
                    if (_listOfIndexesOfNonSpawningParts.ToList().FindIndex(value => value == j) != -1) continue;

                    GameObject mazeRing = Instantiate(MazeDataSO.mazeData[i].ringGameobject, mazeRingsParent.transform);
                    if (i < MazeLevelDataSO.mazeData.Length - 2 &&
                        _listOfIndexesOfBlocksToBeGenerated.ToList().FindIndex(value => value == j) != -1)
                    {
                        SpawnBlock(mazeRing.transform);
                    }
                    mazeRing.transform.rotation = Quaternion.Euler(0, j * MazeDataSO.mazeData[i].ringAngleOffset, 0);
                }
            }

            float spawnBallPositionOffset = 0.765f + ((mazeLevelData.rings.Length - 2) * .73f);
            OnSpawnBall?.Invoke(spawnBallPositionOffset);
        }

        private void SpwanRing()
        {
            MazeLevelData = new MazeLevel()
            {
                rings = new Ring[MazeLevelDataSO.mazeData.Length]
            };

            for (int i = 0; i < MazeLevelDataSO.mazeData.Length; i++)
            {
                int totalLoops = Mathf.CeilToInt(360 / MazeDataSO.mazeData[i].ringAngleOffset);
                GameObject mazeRingsParent = new($"MazeRingsParent {i}");
                mazeRingsParent.transform.SetParent(MazeRingParentTransform);
                mazeRingsParent.transform.localScale = Vector3.one;
                int gapCount = MazeLevelDataSO.mazeData[i].gapCount;
                _listOfIndexesOfNonSpawningParts = SelectRingGapAndBlockIndexes(totalLoops, gapCount, out _listOfIndexesOfBlocksToBeGenerated);

                MazeLevelData.rings[i] = new Ring()
                {
                    gaps = _listOfIndexesOfNonSpawningParts,
                    blocks = _listOfIndexesOfBlocksToBeGenerated
                };

                Instantiate(MazeDataSO.mazeData[i].baseRingGameobject, BaseRingParentTransform);
                for (int j = 0; j < totalLoops; j++)
                {
                    if (_listOfIndexesOfNonSpawningParts.ToList().FindIndex(value => value == j) != -1) continue;

                    GameObject mazeRing = Instantiate(MazeDataSO.mazeData[i].ringGameobject, mazeRingsParent.transform);
                    if(i < MazeLevelDataSO.mazeData.Length - 2 &&
                        _listOfIndexesOfBlocksToBeGenerated.ToList().FindIndex(value => value == j) != -1)
                    {
                        SpawnBlock(mazeRing.transform);
                    }
                    mazeRing.transform.rotation = Quaternion.Euler(0, j * MazeDataSO.mazeData[i].ringAngleOffset, 0);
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

        private void DestroyPreviousRingAndGenerateRing(int level)
        {
            Random.InitState(MazeLevelDataSO.levelSeed);
            DestroyIfRingAlreadyExist();
             
            LoadRing((level % MazeLevelJsonString.Length) - 1);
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
            Instantiate(MazeDataSO.block, center, Quaternion.identity, ringTransform);
        }

        private void DestroyIfRingAlreadyExist()
        {
            foreach (Transform mazeParentTransform in MazeRingParentTransform) Destroy(mazeParentTransform.gameObject);
            foreach (Transform baseRingTransform in BaseRingParentTransform) Destroy(baseRingTransform.gameObject);
        }

        private void OnDestroy()
        {
            if (GameManager.Instance)
                GameManager.Instance.OnStartLevel -= DestroyPreviousRingAndGenerateRing;
        }
    }
}
