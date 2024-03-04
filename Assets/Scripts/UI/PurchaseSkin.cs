using BalancePuzzle.ScriptableObjectScripts.Skin;
using Helpers;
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

        [Header("Dialouge Box")]
        [SerializeField]
        private DialougeBoxPopup skinDialougeBox;

        private void OnEnable()
        {
            OnSkinChanged.Event += ChangeSkin;
        }

        private void ChangeSkin(Skin skin)
        {
            if (!skin.SkinData.IsLocked)
            {
                ballRenderer.material = skin.SkinData.SkinMaterial;
                return;
            };

            skinDialougeBox.ShowDialouge(new()
            {
                {
                    "No",
                    () =>
                    {
                        skinDialougeBox.HideDialugeBox();
                    }
                },
                {
                    "Yes",
                    () =>
                    {
                        skin.SkinData.SetUnLocked();
                        skin.UnLock();
                        skinDialougeBox.HideDialugeBox();
                    }
                },
            }, $"Are you sure to buy {skin.SkinData.SkinName} skin ?");

        }

        private void OnDisable()
        {
            OnSkinChanged.Event -= ChangeSkin;
        }
    }
}
