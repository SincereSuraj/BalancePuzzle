using UnityEngine;

namespace BalancePuzzle.ScriptableObjectScripts.Skin
{
    [CreateAssetMenu(fileName = "Skin Data", menuName = "Scriptable Objects/Skin Data", order = 0)]
    public class SkinData : ScriptableObject
    {
        [field: SerializeField]
        public Material SkinMaterial { get; private set; }
    }
}
