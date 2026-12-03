using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PixeLadder.EasyTooltip.Demo
{
    public enum TransitionEase
    {
        Linear,
        SineIn,
        SineOut,
        SineInOut
    }

    public class ThemeTransitionController : MonoBehaviour
    {
        public Camera mainCamera;
        public RawImage transitionOverlay;
        public float transitionDuration = 1.0f;
        public TransitionEase transitionEase = TransitionEase.SineInOut;
        public GameObject[] themeRoots;
        public Material[] transitionMaterials;
        public GameObject[] transitionButtonBgs;
        public AudioSource[] transitionStartAudioSources;
        public AudioSource[] themeBgAudioSources;

        private Coroutine activeTransition;
        private Texture2D captureTex;
        private RenderTexture nextRT;
        private float[] themeBgAudioSourcePitches;
        private Material[] transitionMaterialInstances;

        private void Start()
        {
            transitionOverlay.gameObject.SetActive(false);

            themeBgAudioSourcePitches = new float[themeBgAudioSources.Length];
            for (int i = 0; i < themeBgAudioSources.Length; i++)
            {
                themeBgAudioSourcePitches[i] = themeBgAudioSources[i].pitch;
            }

            StartTransition(0);
        }

        public void StartTransition(int themeIndex)
        {
            if (activeTransition != null)
            {
                StopCoroutine(activeTransition);
                transitionOverlay.gameObject.SetActive(false);
                mainCamera.targetTexture = null;
                CleanUpTextures();
            }
            activeTransition = StartCoroutine(TransitionRoutine(themeIndex));
        }

        private IEnumerator TransitionRoutine(int themeIndex)
        {
            yield return new WaitForEndOfFrame();

            captureTex = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            captureTex.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
            captureTex.Apply();

            Material transitionMaterial = GetTransitionMaterial(themeIndex);
            transitionOverlay.material = transitionMaterial;

            transitionOverlay.texture = captureTex;
            transitionMaterial.SetFloat("_Progress", 0f);
            transitionOverlay.gameObject.SetActive(true);

            SwitchToTheme(themeIndex);

            nextRT = RenderTexture.GetTemporary(Screen.width, Screen.height, 24);
            mainCamera.targetTexture = nextRT;

            transitionMaterial.SetTexture("_NextTex", nextRT);
            transitionMaterial.SetFloat("_FlipNext", 0f);

            float elapsedTime = 0f;
            while (elapsedTime < transitionDuration)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / transitionDuration);
                transitionMaterial.SetFloat("_Progress", ApplyEase(t, transitionEase));
                yield return null;
            }

            transitionMaterial.SetFloat("_Progress", 1f);

            mainCamera.targetTexture = null;
            transitionOverlay.gameObject.SetActive(false);
            CleanUpTextures();
            activeTransition = null;
        }

        public void SwitchToTheme(int themeIndex)
        {
            for (int i = 0; i < themeRoots.Length; i++)
            {
                themeRoots[i].SetActive(i == themeIndex);
                transitionButtonBgs[i].SetActive(i == themeIndex);
                if (i == themeIndex)
                {
                    transitionStartAudioSources[i].Play();
                    themeBgAudioSources[i].pitch = themeBgAudioSourcePitches[i] + Random.Range(-0.05f, 0.05f);
                    themeBgAudioSources[i].Play();
                    themeBgAudioSources[i].time = Random.Range(0, themeBgAudioSources[i].clip.length);
                }
                else
                {
                    themeBgAudioSources[i].Stop();
                }
            }
        }

        /// <summary>
        /// Returns a runtime copy of the theme's transition material,
        /// so animating it never modifies the material asset on disk.
        /// </summary>
        private Material GetTransitionMaterial(int themeIndex)
        {
            if (transitionMaterialInstances == null) transitionMaterialInstances = new Material[transitionMaterials.Length];
            if (transitionMaterialInstances[themeIndex] == null)
            {
                transitionMaterialInstances[themeIndex] = new Material(transitionMaterials[themeIndex]);
            }
            return transitionMaterialInstances[themeIndex];
        }

        private void OnDestroy()
        {
            if (mainCamera != null) mainCamera.targetTexture = null;
            CleanUpTextures();

            if (transitionMaterialInstances != null)
            {
                foreach (Material instance in transitionMaterialInstances)
                {
                    if (instance != null) Destroy(instance);
                }
            }
        }

        private void CleanUpTextures()
        {
            if (captureTex != null)
            {
                Destroy(captureTex);
                captureTex = null;
            }
            if (nextRT != null)
            {
                RenderTexture.ReleaseTemporary(nextRT);
                nextRT = null;
            }
        }

        private float ApplyEase(float t, TransitionEase ease)
        {
            switch (ease)
            {
                case TransitionEase.SineIn:
                    return 1f - Mathf.Cos(t * Mathf.PI * 0.5f);
                case TransitionEase.SineOut:
                    return Mathf.Sin(t * Mathf.PI * 0.5f);
                case TransitionEase.SineInOut:
                    return -0.5f * (Mathf.Cos(Mathf.PI * t) - 1f);
                case TransitionEase.Linear:
                default:
                    return t;
            }
        }
    }
}