namespace PixeLadder.EasyTooltip.Demo
{
    using UnityEngine;
    using UnityEngine.Events;
    using UnityEngine.EventSystems;

    public class RightClickTrigger : MonoBehaviour, IPointerClickHandler
    {
        public UnityEvent onRightClick;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                onRightClick.Invoke();
            }
        }
    }
}