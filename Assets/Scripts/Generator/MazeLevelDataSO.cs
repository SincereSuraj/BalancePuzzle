using BalancePuzzle.Generator;
using UnityEngine;

namespace BalancePuzzle.Generator
{
    [CreateAssetMenu(fileName = "Maze Level", menuName = "Data/Maze Level", order = 0)]
    public class MazeLevelDataSO : ScriptableObject
    {
        public int levelSeed;
        public MazeLevelData[] mazeData;
    }
}
