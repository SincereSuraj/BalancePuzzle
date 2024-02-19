using ExtensionScripts;
using Reusables.ScriptableObjectScripts.EventSystemScripts;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BalancePuzzle.ScreenTransitionScripts
{
    public class ScreenTransition : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField]
        private Image fadeImage;

        [Header("Events")]
        [SerializeField]
        private FloatEventChannelSO OnScreenTransitionFadeIn;
        [SerializeField]
        private FloatEventChannelSO OnScreenTransitionFadeOut;

        private Coroutine _fadeCoroutine;

        private void Awake()
        {
            OnScreenTransitionFadeIn.Event += FadeIn;
            OnScreenTransitionFadeOut.Event += FadeOut;
        }

        private void FadeIn(float duration)
        {
            if (_fadeCoroutine != null) StopCoroutine(_fadeCoroutine);
            _fadeCoroutine = StartCoroutine(FadeInCoroutine(duration));
        }

        private void FadeOut(float duration)
        {
            if (_fadeCoroutine != null) StopCoroutine(_fadeCoroutine);
            _fadeCoroutine = StartCoroutine(FadeOutCoroutine(duration));
        }

        private IEnumerator FadeInCoroutine(float duration)
        {
            float startValue = 0;
            float time = 0;
            float targetValue = 1;

            while (time <= duration)
            {
                float currentValue = Mathf.Lerp(startValue, targetValue, time / duration);
                fadeImage.ChangeAlpha(currentValue);
                time += Time.deltaTime;
                yield return null;
            }
            fadeImage.ChangeAlpha(targetValue);
        }

        private IEnumerator FadeOutCoroutine(float duration)
        {
            float startValue = 1;
            float time = 0;
            float targetValue = 0;

            while (time <= duration)
            {
                float currentValue = Mathf.Lerp(startValue, targetValue, time / duration);
                fadeImage.ChangeAlpha(currentValue);
                time += Time.deltaTime;
                yield return null;
            }
            fadeImage.ChangeAlpha(targetValue);
        }

        private void OnDestroy()
        {
            OnScreenTransitionFadeIn.Event -= FadeIn;
            OnScreenTransitionFadeOut.Event -= FadeOut;

            StopAllCoroutines();
        }
    }
}
