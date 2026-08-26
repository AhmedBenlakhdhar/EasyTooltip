namespace PixeLadder.EasyTooltip.Demo
{
    using UnityEngine;
    using UnityEngine.Events;
    using UnityEngine.EventSystems;

    public class LeftClickTrigger : MonoBehaviour, IPointerClickHandler
    {
        public UnityEvent onRightClick;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                onRightClick.Invoke();
            }
        }
    }
}