using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace PixeLadder.EasyTooltip.Demo
{
    public class DemoSceneLoader : MonoBehaviour
    {
        public Image fadeImage;
        public float duration = 1.0f;
        public bool fadeOnStart = true;

        private void Start()
        {
            if (fadeOnStart && fadeImage != null)
            {
                fadeImage.color = new Color(fadeImage.color.r, fadeImage.color.g, fadeImage.color.b, 1);
                FadeIn();
            }
            else if (fadeImage != null)
            {
                fadeImage.color = new Color(fadeImage.color.r, fadeImage.color.g, fadeImage.color.b, 0);
            }
        }

        public void FadeIn()
        {
            StartCoroutine(FadeRoutine(0f));
        }

        public void LoadSceneByName(string sceneName)
        {
            StartCoroutine(FadeAndLoad(sceneName));
        }

        private IEnumerator FadeAndLoad(string sceneName)
        {
            if (fadeImage != null) yield return StartCoroutine(FadeRoutine(1f));

#if UNITY_EDITOR
            string[] guids = AssetDatabase.FindAssets("t:Scene " + sceneName);
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                EditorSceneManager.LoadSceneInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Single));
                yield break;
            }
            else
            {
                Debug.LogError($"[Easy Tooltip] Demo scene '{sceneName}' not found in the project.");
                yield break;
            }
#else
            SceneManager.LoadScene(sceneName);
#endif
        }

        private IEnumerator FadeRoutine(float targetAlpha)
        {
            if (fadeImage == null) yield break;

            float startAlpha = fadeImage.color.a;
            float elapsed = 0;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                Color c = fadeImage.color;
                c.a = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
                fadeImage.color = c;
                yield return null;
            }

            Color final = fadeImage.color;
            final.a = targetAlpha;
            fadeImage.color = final;
        }
    }
}