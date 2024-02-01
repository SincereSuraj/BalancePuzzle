using BalancePuzzle.Generator;
using Helpers;
using System.Drawing;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BalancePuzzle.EditorScripts
{
    [CustomEditor(typeof(MazeGenerator))]
    public class MazeGeneratorEditor : Editor
    {
        private MazeGenerator _mazeGenerator;

        private void OnEnable()
        {
            _mazeGenerator = (MazeGenerator)target;
        }

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new();
            root.Add(new IMGUIContainer(() => DrawDefaultInspector()));


            Button generateMazeButton = new()
            {
                text = "Generate Maze",
                style =
                {
                    marginTop = 50,
                }
            };
            generateMazeButton.clicked += OnRandomSeedGenerateButtonClicked;
            root.Add(generateMazeButton);

            Button saveMazeButton = new()
            {
                text = "Save Maze"
            };
            saveMazeButton.clicked += SaveSeed;
            root.Add(saveMazeButton);

            return root;
        }

        private void OnRandomSeedGenerateButtonClicked()
        {
            DestroyMazeRingParentsImmidiate();
            _mazeGenerator.GenerateRing();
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
