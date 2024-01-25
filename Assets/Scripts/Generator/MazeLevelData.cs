using System;

namespace BalancePuzzle.Generator
{
    [Serializable]
    public class MazeLevelData
    {
        public Ring[] rings;

        [Serializable]
        public class Ring
        {
            public int[] gaps;
            public int[] blocks;
        }
    }
}
