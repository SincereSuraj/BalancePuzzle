using Reusables.ScriptableObjectScripts.EventSystemScripts;
using UnityEngine;

namespace BalancePuzzle.ScreenTransitionScripts
{
    public class FadeOutAtStart : MonoBehaviour
    {
        [Header("Events")]
        [SerializeField]
        private FloatEventChannelSO OnScreenTransitionFadeOut;

        private void Start()
        {
            OnScreenTransitionFadeOut.Raise(2);
        }
    }
}
