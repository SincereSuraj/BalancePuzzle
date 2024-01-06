using System.Collections;
using UnityEngine;

public class ColliderStarter : MonoBehaviour
{
    IEnumerator Start()
    {
        foreach(Transform child in transform)
        {
            child.gameObject.AddComponent<MeshCollider>().convex = true;
            child.GetComponent<MeshCollider>().sharedMesh = child.GetComponent<MeshFilter>().sharedMesh;
            yield return new WaitForSeconds(0.1f);
        }
    }
}
