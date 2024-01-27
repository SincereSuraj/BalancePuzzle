using UnityEngine;

namespace BalancePuzzle.Generator
{
    public class MazeJsonString : ScriptableObject
    {
        [TextArea(10, 1000)]
        public string levelJsonString;
    }
}
