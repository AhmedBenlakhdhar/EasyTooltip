namespace PixeLadder.EasyTooltip.Demo
{
    using UnityEngine;
    using UnityEngine.Events;
    using UnityEngine.EventSystems;
    using UnityEngine.Serialization;

    public class LeftClickTrigger : MonoBehaviour, IPointerClickHandler
    {
        [FormerlySerializedAs("onRightClick")]
        public UnityEvent onLeftClick;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                onLeftClick.Invoke();
            }
        }
    }
}