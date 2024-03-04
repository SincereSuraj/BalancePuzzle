using BalancePuzzle.ScriptableObjectScripts.Skin;
using Reusables.ScriptableObjectScripts.EventSystemScripts;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BalancePuzzle.UI
{
    public class Skin : MonoBehaviour, IPointerClickHandler, IPointerUpHandler
    {
        [field: Header("Skin Data")]
        public SkinData SkinData { get; private set; }
        [SerializeField]
        private Image imageColor;

        [Header("Events")]
        [SerializeField]
        private SkinEventChannelSO OnSkinChanged;

        public void OnPointerClick(PointerEventData eventData)
        {
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            ChangeSkin();
        }

        private void ChangeSkin()
        {
            OnSkinChanged.Raise(SkinData);
        }

        public void SetSkinData(SkinData skinData)
        {
            SkinData = skinData;
            imageColor.color = skinData.SkinMaterial.color;
        }
    }
}
