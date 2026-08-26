namespace PixeLadder.EasyTooltip.Demo
{
    using UnityEngine;
    using UnityEngine.UI;

    public class MouseParallax : MonoBehaviour
    {
        [Header("Material Settings")]
        public Shader targetShader;
        public Texture2D depthMap;

        [Header("Parallax Settings")]
        public float strength = 1.0f;
        public float pivotDepth = 1.0f;

        [Header("Light Settings")]
        public Texture2D lightOverlayTexture;
        public Vector2 lightIntensityRange = Vector2.up;
        public float lightChangeSpeed = 1.0f;

        private Material materialInstance;

        void Start()
        {
            if (targetShader == null)
            {
                Debug.LogWarning("No Shader assigned to MouseParallax script on " + gameObject.name);
                return;
            }

            materialInstance = new Material(targetShader);

            if (depthMap != null)
            {
                materialInstance.SetTexture("_DepthMap", depthMap);
            }

            if (lightOverlayTexture != null)
            {
                materialInstance.SetTexture("_LightOverlayTex", lightOverlayTexture);
            }

            Renderer rend = GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material = materialInstance;
            }
            else
            {
                Graphic uiGraphic = GetComponent<Graphic>();
                if (uiGraphic != null)
                {
                    uiGraphic.material = materialInstance;
                }
                else
                {
                    Debug.LogWarning("No Renderer or UI Graphic found on " + gameObject.name + " to apply the material to.");
                }
            }
        }

        void Update()
        {
            if (materialInstance == null) return;

            float clampedX = Mathf.Clamp(Input.mousePosition.x, 0f, Screen.width);
            float clampedY = Mathf.Clamp(Input.mousePosition.y, 0f, Screen.height);

            float mouseX = (clampedX / Screen.width) * 2f - 1f;
            float mouseY = (clampedY / Screen.height) * 2f - 1f;

            materialInstance.SetVector("_SimulatedCameraMove", new Vector2(mouseX, mouseY) * strength);
            materialInstance.SetFloat("_PivotDepth", pivotDepth);

            if(lightOverlayTexture != null)
            {
                float lightIntensity = Mathf.Lerp(lightIntensityRange.x, lightIntensityRange.y, Mathf.PerlinNoise(Time.time * lightChangeSpeed, 0.0f));
                materialInstance.SetFloat("_LightIntensity", lightIntensity);
            }
        }

        void OnDestroy()
        {
            if (materialInstance != null)
            {
                Destroy(materialInstance);
            }
        }
    }
}