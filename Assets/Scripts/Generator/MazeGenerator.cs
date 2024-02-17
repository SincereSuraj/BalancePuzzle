using Reusables.ScriptableObjectScripts.EventSystemScripts;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static BalancePuzzle.Generator.MazeLevel;

namespace BalancePuzzle.Generator
{
    public class MazeGenerator : MonoBehaviour
    {
        [field: Header("Maze Data")]
        [field: SerializeField]
        public MazeDataSO MazeDataSO { get; private set; }
        [field: SerializeField]
        public MazeLevelDataSO MazeLevelDataSO { get; private set; }
        [field: SerializeField]

        [field: Header("Maze Json")]
        public MazeJsonString[] MazeLevelJsonString { get; private set; }
        [field: SerializeField]

        [field: Header("Maze Rings")]
        public Transform MazeRingParentTransform { get; private set; }
        [field: SerializeField]
        public Transform BaseRingParentTransform { get; private set; }
        private List<GameObject> _spawnedRingList = new();

        [field: Header("Maze Blocks")]
        private int[] _listOfIndexesOfNonSpawningParts;
        private int[] _listOfIndexesOfBlocksToBeGenerated;

        [field: Header("Level Data")]
        [SerializeField]
        private bool isTestingLevel;
        [SerializeField]
        [Range(1, 6)]
        private int testLevel;

        [field: Header("Key Data")]
        [SerializeField]
        private GameObject key;
        [SerializeField]
        private GameObject keyParent;

        [field: Header("Key Data")]
        [SerializeField]
        private float ringGeneratationTime = 0.01f;
        [SerializeField]
        private float keyAndBallGenerationTime = 0.1f;
        private WaitForSeconds _ringGenerationWaitForSeconds;
        private WaitForSeconds _keyAndBallGenerationWaitForSeconds;

        [field: Header("Events")]
        [SerializeField]
        private IntEventChannelSO OnStartLevel;
        [SerializeField]
        private FloatEventChannelSO OnSpawnBall;

        public MazeLevel MazeLevelData { get; private set; }

        private void Awake()
        {
            _ringGenerationWaitForSeconds = new WaitForSeconds(ringGeneratationTime);
            _keyAndBallGenerationWaitForSeconds = new WaitForSeconds(keyAndBallGenerationTime);

            OnStartLevel.Event += DestroyPreviousRingAndGenerateRing;
        }

        private void Start()
        {
            if (!isTestingLevel) return;
            DestroyPreviousRingAndGenerateRing(testLevel);
        }

        private IEnumerator LoadRing(int level)
        {
            _spawnedRingList.Clear();
            MazeLevel mazeLevelData = JsonUtility.FromJson<MazeLevel>(MazeLevelJsonString[level].levelJsonString);

            for (int i = 0; i < mazeLevelData.rings.Length; i++)
            {
                Instantiate(MazeDataSO.mazeData[i].baseRingGameobject, BaseRingParentTransform);
            }

            for (int i = 0; i < mazeLevelData.rings.Length; i++)
            {
                int totalLoops = Mathf.CeilToInt(360 / MazeDataSO.mazeData[i].ringAngleOffset);
                GameObject mazeRingsParent = new($"MazeRingsParent {i}");
                mazeRingsParent.transform.SetParent(MazeRingParentTransform);
                mazeRingsParent.transform.localScale = Vector3.one;

                _listOfIndexesOfNonSpawningParts = mazeLevelData.rings[i].gaps;
                _listOfIndexesOfBlocksToBeGenerated = mazeLevelData.rings[i].blocks;

                for (int j = 0; j < totalLoops; j++)
                {
                    if (_listOfIndexesOfNonSpawningParts.ToList().FindIndex(value => value == j) != -1) continue;

                    GameObject mazeRing = Instantiate(MazeDataSO.mazeData[i].ringGameobject, mazeRingsParent.transform);
                    if (i < MazeLevelDataSO.mazeData.Length - 2 &&
                        _listOfIndexesOfBlocksToBeGenerated.ToList().FindIndex(value => value == j) != -1)
                    {
                        SpawnBlock(mazeRing.transform);
                    }
                    else if (i < mazeLevelData.rings.Length - 2) _spawnedRingList.Add(mazeRing);
                    mazeRing.transform.rotation = Quaternion.Euler(0, j * MazeDataSO.mazeData[i].ringAngleOffset, 0);
                    yield return _ringGenerationWaitForSeconds;
                }
            }

            yield return _keyAndBallGenerationWaitForSeconds;
            float spawnBallPositionOffset = 0.765f + ((mazeLevelData.rings.Length - 2) * .73f);

            yield return _keyAndBallGenerationWaitForSeconds;
            int randomKeyIndex = Random.Range(0, _spawnedRingList.Count);
            GenerateKeyPosition(_spawnedRingList[randomKeyIndex]);

            OnSpawnBall.Raise(spawnBallPositionOffset);
        }

        private void SpwanRing()
        {
            _spawnedRingList.Clear();
            int randomKeyDepthLevelSelection = Random.Range(0, MazeLevelDataSO.mazeData.Length - 1);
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
                _listOfIndexesOfNonSpawningParts = SelectRingGapAndBlockIndexes(totalLoops, gapCount,
                    out _listOfIndexesOfBlocksToBeGenerated);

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
                    if (i < MazeLevelDataSO.mazeData.Length - 2 &&
                        _listOfIndexesOfBlocksToBeGenerated.ToList().FindIndex(value => value == j) != -1)
                    {
                        SpawnBlock(mazeRing.transform);
                    }
                    else if (i < MazeLevelDataSO.mazeData.Length - 2) _spawnedRingList.Add(mazeRing);
                    mazeRing.transform.rotation = Quaternion.Euler(0, j * MazeDataSO.mazeData[i].ringAngleOffset, 0);
                }
            }
            int randomKeyIndex = Random.Range(0, _spawnedRingList.Count);
            GenerateKeyPosition(_spawnedRingList[randomKeyIndex]);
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

        private void GenerateKeyPosition(GameObject mazeRing)
        {
            Vector3 keyPosition = mazeRing.transform.localPosition;
            keyPosition.x = mazeRing.GetComponent<MeshRenderer>().localBounds.center.x - 0.365f;
            GameObject spawnedKey = Instantiate(key, keyPosition, Quaternion.identity, mazeRing.transform);
            spawnedKey.transform.localPosition = keyPosition;
            spawnedKey.transform.localRotation = Quaternion.identity;
        }

        private void DestroyPreviousRingAndGenerateRing(int level)
        {
            DestroyIfRingAlreadyExist();
            StartCoroutine(LoadRing((level - 1) % MazeLevelJsonString.Length));
        }

        public void GenerateRing()
        {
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
            OnStartLevel.Event -= DestroyPreviousRingAndGenerateRing;

            StopAllCoroutines();
        }
    }
}
