using BalancePuzzle.Generator;
using Helpers;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BalancePuzzle.EditorScripts
{
    [CustomEditor(typeof(MazeGenerator))]
    public class MazeGeneratorEditor : Editor
    {
        private MazeGenerator _mazeGenerator;
        private SerializedObject _serializedObject;

        private TextField _randomSeedTextField;
        private int _randomSeedValue;

        private void OnEnable()
        {
            _mazeGenerator = (MazeGenerator)target;
            _serializedObject = new SerializedObject(_mazeGenerator);
        }

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new();
            root.Add(new IMGUIContainer(() => DrawDefaultInspector()));


            _randomSeedTextField = new("Seed")
            {
                isReadOnly = true,
                value = _randomSeedValue.ToString(),
            };
            _randomSeedTextField.style.marginTop = 50;
            root.Add(_randomSeedTextField);

            Button randomSeedGenerateButton = new()
            {
                text = "Random Seed And Generate"
            };
            randomSeedGenerateButton.clicked += OnRandomSeedGenerateButtonClicked;
            root.Add(randomSeedGenerateButton);

            Button saveSeedButton = new()
            {
                text = "Save Seed"
            };
            saveSeedButton.clicked += SaveSeed;
            root.Add(saveSeedButton);

            return root;
        }

        private void OnRandomSeedGenerateButtonClicked()
        {
            _randomSeedValue = Random.Range(0, 100000);
            _randomSeedTextField.value = _randomSeedValue.ToString();
            DestroyMazeRingParentsImmidiate();
            _mazeGenerator.GenerateRing(_randomSeedValue);
            foreach (Transform mazeRingParent in _mazeGenerator.MazeRingParentTransform)
            {
                Undo.RegisterCreatedObjectUndo(mazeRingParent.gameObject, "Undo MazeRingParent Object");
            }
            foreach (Transform baserRing in _mazeGenerator.BaseRingParentTransform)
            {
                Undo.RegisterCreatedObjectUndo(baserRing.gameObject, "Undo BaseRing Object");
            }
        }

        private void SaveSeed()
        {
            Undo.RecordObject(_mazeGenerator.MazeLevelDataSO, "Undo Scriptable Object");
            _mazeGenerator.MazeLevelDataSO.levelSeed = _randomSeedValue;
            MazeJsonString mazeJsonString = CreateInstance<MazeJsonString>();
            mazeJsonString.levelJsonString = JsonUtility.ToJson(_mazeGenerator.MazeLevelData, true);
            AssetDatabase.CreateAsset(mazeJsonString, $"{GeneratorConstants.SaveLevelPath}/{_mazeGenerator.MazeLevelDataSO.name}.asset");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        public void DestroyMazeRingParentsImmidiate()
        {
            while(_mazeGenerator.MazeRingParentTransform.childCount > 0)
            {
                DestroyImmediate(_mazeGenerator.MazeRingParentTransform.GetChild(0).gameObject);
            }
            while(_mazeGenerator.BaseRingParentTransform.childCount > 0)
            {
                DestroyImmediate(_mazeGenerator.BaseRingParentTransform.GetChild(0).gameObject);
            }
        }
    }
}
