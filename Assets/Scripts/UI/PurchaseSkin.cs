using BalancePuzzle.ScriptableObjectScripts.Skin;
using Reusables.ScriptableObjectScripts.EventSystemScripts;
using UnityEngine;

namespace BalancePuzzle.UI
{
    public class PurchaseSkin : MonoBehaviour
    {
        [Header("Events")]
        [SerializeField]
        private Renderer ballRenderer;

        [Header("Events")]
        [SerializeField]
        private SkinEventChannelSO OnSkinChanged;

        private void OnEnable()
        {
            OnSkinChanged.Event += ChangeSkin;
        }

        private void ChangeSkin(SkinData skinData)
        {
            ballRenderer.material = skinData.SkinMaterial;
        }

        private void OnDisable()
        {
            OnSkinChanged.Event -= ChangeSkin;
        }
    }
}
