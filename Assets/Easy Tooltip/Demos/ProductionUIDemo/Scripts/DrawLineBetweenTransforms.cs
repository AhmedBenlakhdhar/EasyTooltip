using UnityEngine;
using UnityEngine.UI;

namespace PixeLadder.EasyTooltip.Demo
{
    [ExecuteAlways]
    [RequireComponent(typeof(Image))]
    public class DrawLineBetweenTransforms : MonoBehaviour
    {
        [Header("Line Points")]
        [Tooltip("The starting transform of the line.")]
        public Transform startTransform;

        [Tooltip("The ending transform of the line.")]
        public Transform endTransform;

        [Header("Line Settings")]
        [Tooltip("How thick the line should be in pixels.")]
        public float lineThickness = 2f;

        private RectTransform rectTransform;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
        }

        private void Update()
        {
            if (startTransform != null && endTransform != null)
            {
                DrawLine();
            }
        }

        private void DrawLine()
        {
            Transform parent = transform.parent;
            if (parent == null) return;

            Vector3 localStart = parent.InverseTransformPoint(startTransform.position);
            Vector3 localEnd = parent.InverseTransformPoint(endTransform.position);

            Vector3 direction = localEnd - localStart;
            float distance = direction.magnitude;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            rectTransform.localPosition = localStart + direction / 2f;
            rectTransform.localRotation = Quaternion.Euler(0, 0, angle);
            rectTransform.sizeDelta = new Vector2(distance, lineThickness);
        }

        private void OnDrawGizmos()
        {
            if (startTransform != null && endTransform != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(startTransform.position, endTransform.position);
            }
        }
    }
}