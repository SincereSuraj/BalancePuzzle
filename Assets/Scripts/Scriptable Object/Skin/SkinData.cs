using UnityEngine;

namespace BalancePuzzle.ScriptableObjectScripts.Skin
{
    [CreateAssetMenu(fileName = "Skin Data", menuName = "Scriptable Objects/Skin Data", order = 0)]
    public class SkinData : ScriptableObject
    {
        [field: SerializeField]
        public string SkinName { get; private set; }
        [field: SerializeField]
        public Material SkinMaterial { get; private set; }
        [field: SerializeField]
        public bool IsLocked {get; private set;}

        public void SetUnLocked()
        {
            IsLocked = false;
        }
    }
}
