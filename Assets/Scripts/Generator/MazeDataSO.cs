using System;
using UnityEngine;

namespace BalancePuzzle.Generator
{
    [CreateAssetMenu(fileName = "Maze Level", menuName = "Data/Maze", order = 0)]
    public class MazeDataSO : ScriptableObject
    {
        public int levelSeed;
        public MazeData[] mazeData;
        public GameObject block;
    }
}
