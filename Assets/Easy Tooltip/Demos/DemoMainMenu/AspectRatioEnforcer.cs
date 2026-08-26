using UnityEngine;

namespace PixeLadder.EasyTooltip.Demo
{
    [RequireComponent(typeof(Camera))]
    public class AspectRatioEnforcer : MonoBehaviour
    {
        public float targetRatioWidth = 16f;
        public float targetRatioHeight = 9f;

        private Camera cam;
        private Camera bgCam;

        void Awake()
        {
            cam = GetComponent<Camera>();
            CreateBackgroundCamera();
            ApplyLetterbox();
        }

        void Update()
        {
            ApplyLetterbox();
        }

        private void CreateBackgroundCamera()
        {
            GameObject bgCamObj = new GameObject("LetterboxBackground");
            bgCam = bgCamObj.AddComponent<Camera>();
            bgCam.depth = cam.depth - 1;
            bgCam.clearFlags = CameraClearFlags.SolidColor;
            bgCam.backgroundColor = Color.black;
            bgCam.cullingMask = 0;
        }

        private void ApplyLetterbox()
        {
            float targetAspect = targetRatioWidth / targetRatioHeight;
            float windowAspect = (float)Screen.width / (float)Screen.height;
            float scaleHeight = windowAspect / targetAspect;

            if (scaleHeight < 1.0f)
            {
                Rect rect = cam.rect;
                rect.width = 1.0f;
                rect.height = scaleHeight;
                rect.x = 0;
                rect.y = (1.0f - scaleHeight) / 2.0f;
                cam.rect = rect;
            }
            else
            {
                float scaleWidth = 1.0f / scaleHeight;
                Rect rect = cam.rect;
                rect.width = scaleWidth;
                rect.height = 1.0f;
                rect.x = (1.0f - scaleWidth) / 2.0f;
                rect.y = 0;
                cam.rect = rect;
            }
        }
    }
}