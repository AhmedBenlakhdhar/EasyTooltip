namespace PixeLadder.EasyTooltip.Demo
{
    using System.Collections.Generic;
    using UnityEngine;

    [System.Serializable]
    public struct ItemData
    {
        public string title;
        [TextArea(2, 4)] public string mainContent;
        [TextArea(2, 4)] public string advancedContent;
    }

    /// <summary>
    /// Simulates a real-world production data loop.
    /// Dynamically populates UI inventory slots with TooltipTriggers via code.
    /// </summary>
    public class InventoryTooltipPopulator : MonoBehaviour
    {
        [Header("Data & UI References")]
        [Tooltip("The 6 UI GameObjects representing the inventory slots.")]
        [SerializeField] private List<GameObject> inventorySlots;
        [Tooltip("The 6 items containing the text and icons to display.")]
        [SerializeField] private List<ItemData> inventoryData;

        [Header("Shared Configuration")]
        [SerializeField] private Tooltip customTooltipPrefab;
        [SerializeField] private float separatorHeight = 2f;

        [Header("Shared Colors")]
        [SerializeField] private Color titleColor = Color.white;
        [SerializeField] private Color iconColor = Color.white;
        [SerializeField] private Color panelColor = new Color(0.1f, 0.15f, 0.2f, 0.95f);
        [SerializeField] private Color headerColor = new Color(0, 0, 0, 0.5f);
        [SerializeField] private Color bodyColor = new Color(0, 0, 0, 0);
        [SerializeField] private Color outlineColor = new Color(0, 1f, 1f, 1f);
        [SerializeField] private Color separatorColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);

        private void Start()
        {
            PopulateInventoryTooltips();
        }

        /// <summary>
        /// Loops through the data arrays and generates fully customized tooltips.
        /// </summary>
        public void PopulateInventoryTooltips()
        {
            if (inventorySlots == null || inventoryData == null) return;

            int count = Mathf.Min(inventorySlots.Count, inventoryData.Count);

            for (int i = 0; i < count; i++)
            {
                GameObject slot = inventorySlots[i];
                ItemData data = inventoryData[i];

                List<string> textBlocks = new List<string> { data.mainContent, data.advancedContent };

                // ---------------------------------------------------------
                // 1-LINE SETUP: This is all you need to make it work!
                // ---------------------------------------------------------

                TooltipTrigger trigger = TooltipTrigger.AddTooltip(slot, textBlocks, data.title);

                // (Optional) Override the global settings for this specific item:

                // 1. Apply Shared Layout & Positioning overrides
                trigger.CustomPrefab = customTooltipPrefab;
                trigger.PositionMode = TooltipPositionMode.Fixed;
                trigger.AnchorPosition = TooltipAnchor.BottomLeft;

                // 2. Apply Shared Timing overrides
                trigger.HoverDelay = 0f;
                trigger.FadeDuration = 0f;

                // 3. Apply Shared Style & Color overrides
                trigger.TitleColor = titleColor;
                trigger.IconColor = iconColor;
                trigger.PanelColor = panelColor;
                trigger.HeaderColor = headerColor;
                trigger.BodyColor = bodyColor;
                trigger.ShowOutline = true;
                trigger.OutlineColor = outlineColor;

                // 4. Apply Shared Separator overrides
                trigger.SeparatorColor = separatorColor;
                trigger.SeparatorHeight = separatorHeight;
            }
        }
    }
}