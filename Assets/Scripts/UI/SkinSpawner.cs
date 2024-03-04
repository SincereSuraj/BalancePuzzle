using BalancePuzzle.ScriptableObjectScripts.Skin;
using UnityEngine;

namespace BalancePuzzle.UI
{
    public class SkinSpawner : MonoBehaviour
    {
        [Header("Skin Spawn Data")]
        [SerializeField]
        private SkinDataCollection skinDataCollection;
        [SerializeField]
        private Skin skinToSpawn;
        [SerializeField]
        private Transform skinParentContentTransform;

        private void Awake()
        {
            foreach (Transform skin in skinParentContentTransform) Destroy(skin.gameObject);

            foreach(SkinData skinData in skinDataCollection.skinDatas) 
            {
                Skin skin = Instantiate(skinToSpawn, skinParentContentTransform);
                skin.SetSkinData(skinData);
            }
        }
    }
}
