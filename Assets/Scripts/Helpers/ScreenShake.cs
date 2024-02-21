using Reusables.ScriptableObjectScripts.EventSystemScripts;
using System.Collections;
using UnityEngine;

namespace Helpers
{
    public class ScreenShake : MonoBehaviour
    {
        [Header("Shake Value")]
        [SerializeField]
        private AnimationCurve shakeCurve;

        [Header("Events")]
        [SerializeField]
        private FloatEventChannelSO OnCameraShake;

        private Coroutine _shakeCoroutine;

        private void Start()
        {
            OnCameraShake.Event += Shake;
        }

        public void Shake(float duration)
        {
            if (_shakeCoroutine != null) StopCoroutine(_shakeCoroutine);
            _shakeCoroutine = StartCoroutine(ShakeCoroutine(duration));
        }

        private IEnumerator ShakeCoroutine(float duration)
        {
            float time = 0;
            Vector3 startPosition = transform.position;

            while(time <= duration)
            {
                Vector3 randomValue =  startPosition + Random.insideUnitSphere * shakeCurve.Evaluate(time / duration);
                transform.position = randomValue;
                time += Time.deltaTime;
                yield return null;
            }

            transform.position = startPosition;
        }

        private void OnDestroy()
        {
            StopAllCoroutines();

            OnCameraShake.Event -= Shake;
        }
    }
}
