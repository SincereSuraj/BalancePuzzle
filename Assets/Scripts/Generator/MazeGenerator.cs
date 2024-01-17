using UnityEngine;

namespace BalancePuzzle.Generator
{
    public class MazeGenerator : MonoBehaviour
    {
        [SerializeField]
        private MazeData[] mazeData;

        private void Start()
        {
            SpwanRing();  
        }

        private void SpwanRing()
        {
            for(int i = 0; i < mazeData.Length; i++)
            {
                float totalLoops = 360 / mazeData[i].ringAngleOffset;
                GameObject mazeRingsParent = new GameObject($"MazeRingsParent {i}");
                mazeRingsParent.transform.SetParent(transform);
                mazeRingsParent.transform.localScale = Vector3.one;

                for (int j = 0; j < totalLoops; j++)
                {
                    GameObject mazeRing = Instantiate(mazeData[i].ringGameobject, mazeRingsParent.transform);
                    mazeRing.transform.rotation = Quaternion.Euler(0, j * mazeData[i].ringAngleOffset, 0);
                    //mazeRing.transform.localScale = Vector3.one;
                }
            }
        }
    }
}
