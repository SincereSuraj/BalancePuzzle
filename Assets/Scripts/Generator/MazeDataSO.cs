using UnityEngine;

namespace BalancePuzzle.Generator
{
    [CreateAssetMenu(fileName = "Maze Data", menuName = "Data/Maze Data", order = 0)]
    public class MazeDataSO : ScriptableObject
    {
        public MazeData[] mazeData;
        public GameObject block;
    }
}
