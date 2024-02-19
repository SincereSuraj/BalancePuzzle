using Helpers;
using Reusables.ScriptableObjectScripts.EventSystemScripts;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BalancePuzzle
{
    public class SceneLoadManager : Singleton<SceneLoadManager>
    {
        [Header("Events")]
        [SerializeField]
        private FloatEventChannelSO OnScreenTransitionFadeIn;
        [SerializeField]
        private float fadeInTime = 1;

        private WaitForSeconds _waitForFadeInTime;

        protected override void Awake()
        {
            base.Awake();
            _waitForFadeInTime = new WaitForSeconds(fadeInTime);
        }

        public void LoadScene(int sceneIndex)
        {
            StartCoroutine(LoadSceneCoroutine(sceneIndex));
        }

        private IEnumerator LoadSceneCoroutine(int sceneIndex)
        {
            OnScreenTransitionFadeIn.Raise(fadeInTime);
            yield return _waitForFadeInTime;
            SceneManager.LoadScene(sceneIndex);
        }

        private void OnDestroy()
        {
            StopAllCoroutines();
        }
    }
}
