using Helpers;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BalancePuzzle.ManagerScripts
{
    public class LoadRequiredSceneManager : MonoBehaviour
    {
        [Header("Scenes To Be Loaded At First")]
        [SerializeField]
        private SceneField[] scenes;

        private void Awake()
        {
            for (int i = 0; i < scenes.Length; i++)
            {
                if (!SceneManager.GetSceneByName(scenes[i]).isLoaded)
                {
                    LoadScene(scenes[i]);
                }
            }
        }

        private void LoadScene(SceneField scene)
        {
            SceneManager.LoadSceneAsync(scene, LoadSceneMode.Additive);
        }
    }
}
