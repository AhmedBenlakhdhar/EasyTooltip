namespace PixeLadder.EasyTooltip.Demo
{
    using UnityEngine;

    public class TransformMouseParallax : MonoBehaviour
    {
        [Header("Parallax Settings")]
        public Vector2 strength;

        private Vector3 startPosition;

        void Start()
        {
            startPosition = transform.localPosition;
        }

        void Update()
        {
            float clampedX = Mathf.Clamp(Input.mousePosition.x, 0f, Screen.width);
            float clampedY = Mathf.Clamp(Input.mousePosition.y, 0f, Screen.height);

            float mouseX = (clampedX / Screen.width) * 2f - 1f;
            float mouseY = (clampedY / Screen.height) * 2f - 1f;

            transform.localPosition = startPosition + new Vector3(mouseX * strength.x, mouseY * strength.y, 0f);
        }
    }
}