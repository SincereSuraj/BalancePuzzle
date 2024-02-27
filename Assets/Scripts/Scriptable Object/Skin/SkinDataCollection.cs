using UnityEngine;

namespace BalancePuzzle.ScriptableObjectScripts.Skin
{
    [CreateAssetMenu(fileName = "Skin Data Collection", menuName = "Scriptable Objects/Skin Data Collection", order = 0)]
    public class SkinDataCollection : ScriptableObject
    {
        [field: Header("Skin")]
        [field: SerializeField]
        public SkinData[] skinDatas { get; private set; }
    }
}
