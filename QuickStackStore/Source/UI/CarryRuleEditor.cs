using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static ItemDrop;

namespace QuickStackStore
{
    /// <summary>
    /// In-game dialog to set the "always carry" range of one item. Opened for the hovered inventory item.
    /// Built from a copy of the game's own split stack dialog, so it has the game's panel, fonts, sliders and buttons.
    /// </summary>
    internal sealed class CarryRuleEditor : MonoBehaviour
    {
        // the split dialog panel is 368x260 with everything but the title and buttons anchored to its center
        private const float PanelHeight = 340f;
        private const float IconY = 98f;
        private const float NameY = 50f;
        private const float MinLabelY = 20f;
        private const float MinSliderY = -8f;
        private const float MaxLabelY = -40f;
        private const float MaxSliderY = -68f;
        private const float ButtonWidth = 112f;
        private const float ButtonSpacing = 120f;

        // sliders reach a few stacks, enough for ammo without making single steps impossible to hit
        private const int SliderStacks = 4;

        private static CarryRuleEditor instance;

        private GameObject dialog;
        private TMP_Text nameLabel;
        private TMP_Text minLabel;
        private TMP_Text maxLabel;
        private Slider minSlider;
        private Slider maxSlider;
        private Image icon;
        private Button removeButton;

        private ItemData item;

        internal static bool IsOpen => instance && instance.item != null;

        internal static void Create(GameObject host)
        {
            instance = host.AddComponent<CarryRuleEditor>();
        }

        /// <returns>true if the pointer was over an item of the player inventory</returns>
        internal static bool OpenForHoveredItem()
        {
            if (!instance || !InventoryGui.instance || !Player.m_localPlayer)
            {
                return false;
            }

            // the pointer can still be over the grid behind the open dialog
            if (IsOpen)
            {
                return true;
            }

            Vector3 pointer = Input.mousePosition;
            ItemData hovered = InventoryGui.instance.m_playerGrid.GetItem(new Vector2i((int)pointer.x, (int)pointer.y));

            if (hovered == null)
            {
                return false;
            }

            if (hovered.m_shared.m_maxStackSize <= 1)
            {
                Player.m_localPlayer.Message(MessageHud.MessageType.Center, CarryTexts.NotStackable);
                return true;
            }

            instance.Open(hovered);
            return true;
        }

        internal void Open(ItemData target)
        {
            // the dialog lives under the inventory screen and is destroyed with it on logout
            if (!dialog)
            {
                Build();
            }

            item = target;

            Inventory inventory = Player.m_localPlayer ? Player.m_localPlayer.GetInventory() : null;
            int carried = inventory != null ? CarryRules.CountCarried(inventory, target) : 0;
            bool hasRule = CarryRules.TryGetRule(target, out CarryRule rule);

            // without a rule, start from what is carried right now: the usual intent is "keep it like this"
            int min = hasRule ? rule.min : Mathf.Max(1, carried);
            int max = hasRule ? rule.max : Mathf.Max(1, carried);
            int limit = Mathf.Max(target.m_shared.m_maxStackSize * SliderStacks, max);

            icon.sprite = target.GetIcon();
            nameLabel.text = string.Format(CarryTexts.NameAndCarried, Localization.instance.Localize(target.m_shared.m_name), carried);
            removeButton.gameObject.SetActive(hasRule);

            minSlider.maxValue = limit;
            maxSlider.maxValue = limit;
            maxSlider.SetValueWithoutNotify(max);
            minSlider.SetValueWithoutNotify(min);
            UpdateLabels();

            dialog.SetActive(true);
        }

        internal static void Close()
        {
            if (!instance)
            {
                return;
            }

            instance.item = null;

            if (instance.dialog)
            {
                instance.dialog.SetActive(false);
            }
        }

        private void Update()
        {
            // closing the inventory hides the dialog with it, but would leave it open for the next time
            if (item != null && !InventoryGui.IsVisible())
            {
                Close();
            }
        }

        private void Build()
        {
            SplitDialog template = InventoryGui.instance.m_splitDialog;

            dialog = Instantiate(template.gameObject, template.transform.parent);
            dialog.name = "QuickStackStore_CarryRuleDialog";
            dialog.SetActive(false);

            SplitDialog parts = dialog.GetComponent<SplitDialog>();
            RectTransform panel = parts.m_panel;
            Button saveButton = parts.m_splitOkButton;
            Button cancelButton = parts.m_splitCancelButton;
            minSlider = parts.m_splitSlider;
            minLabel = parts.m_splitAmount;
            icon = parts.m_splitIcon;

            // its OnEnable would wire the split stack behaviour to our controls
            DestroyImmediate(parts);

            panel.sizeDelta = new Vector2(panel.sizeDelta.x, PanelHeight);
            panel.Find("Text").GetComponent<TMP_Text>().text = CarryTexts.Title;

            SetY(icon.transform.parent, IconY);

            nameLabel = Instantiate(minLabel.gameObject, panel).GetComponent<TMP_Text>();
            nameLabel.name = "item_name";
            nameLabel.color = Color.white;
            nameLabel.enableAutoSizing = true;
            nameLabel.fontSizeMin = 12f;
            nameLabel.fontSizeMax = 20f;
            SetY(nameLabel.transform, NameY);

            maxLabel = Instantiate(minLabel.gameObject, panel).GetComponent<TMP_Text>();
            maxLabel.name = "amount_max";
            maxSlider = Instantiate(minSlider.gameObject, panel).GetComponent<Slider>();
            maxSlider.name = "Slider_max";

            SetY(minLabel.transform, MinLabelY);
            SetY(minSlider.transform, MinSliderY);
            SetY(maxLabel.transform, MaxLabelY);
            SetY(maxSlider.transform, MaxSliderY);

            foreach (Slider slider in new[] { minSlider, maxSlider })
            {
                slider.wholeNumbers = true;
                slider.minValue = 1f;
            }

            minSlider.onValueChanged.AddListener(OnMinChanged);
            maxSlider.onValueChanged.AddListener(OnMaxChanged);

            removeButton = Instantiate(cancelButton.gameObject, panel).GetComponent<Button>();
            removeButton.name = "Button_remove";

            SetupButton(cancelButton, CarryTexts.Cancel, -ButtonSpacing, Close);
            SetupButton(removeButton, CarryTexts.Remove, 0f, Remove);
            SetupButton(saveButton, CarryTexts.Save, ButtonSpacing, Save);
        }

        private static void SetY(Transform transform, float y)
        {
            var rect = (RectTransform)transform;
            rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, y);
        }

        private static void SetupButton(Button button, string text, float x, UnityEngine.Events.UnityAction onClick)
        {
            var rect = (RectTransform)button.transform;
            rect.sizeDelta = new Vector2(ButtonWidth, rect.sizeDelta.y);
            rect.anchoredPosition = new Vector2(x, rect.anchoredPosition.y);

            // the gamepad bindings of the split dialog would press these buttons from anywhere in the inventory
            foreach (UIGamePad gamepad in button.GetComponents<UIGamePad>())
            {
                DestroyImmediate(gamepad);
            }

            Transform hint = button.transform.Find("gamepad_hint");

            if (hint)
            {
                DestroyImmediate(hint.gameObject);
            }

            TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
            label.text = text;
            label.enableAutoSizing = true;
            label.fontSizeMin = 12f;
            label.fontSizeMax = 20f;

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(onClick);
        }

        // the slider that was moved wins, the other one follows so that the minimum never exceeds the maximum
        private void OnMinChanged(float value)
        {
            if (value > maxSlider.value)
            {
                maxSlider.SetValueWithoutNotify(value);
            }

            UpdateLabels();
        }

        private void OnMaxChanged(float value)
        {
            if (value < minSlider.value)
            {
                minSlider.SetValueWithoutNotify(value);
            }

            UpdateLabels();
        }

        private void UpdateLabels()
        {
            minLabel.text = $"{CarryTexts.Minimum}: {(int)minSlider.value}";
            maxLabel.text = $"{CarryTexts.Maximum}: {(int)maxSlider.value}";
        }

        private void Save()
        {
            if (item != null)
            {
                CarryRules.SetRule(item, (int)minSlider.value, (int)maxSlider.value);
            }

            Close();
        }

        private void Remove()
        {
            if (item != null)
            {
                CarryRules.RemoveRule(item);
            }

            Close();
        }
    }

    /// <summary>
    /// Texts of the always-carry feature. Spanish when the game runs in Spanish, English otherwise.
    /// </summary>
    internal static class CarryTexts
    {
        private static bool Spanish => Localization.instance != null && Localization.instance.GetSelectedLanguage() == "Spanish";

        internal static string Title => Spanish ? "Llevar siempre" : "Always carry";
        internal static string Minimum => Spanish ? "Mínimo" : "Minimum";
        internal static string Maximum => Spanish ? "Máximo" : "Maximum";
        internal static string Save => Spanish ? "Guardar" : "Save";
        internal static string Remove => Spanish ? "Quitar" : "Remove";
        internal static string Cancel => Spanish ? "Cancelar" : "Cancel";
        internal static string NameAndCarried => Spanish ? "{0} (llevas {1})" : "{0} (carrying {1})";
        internal static string NotStackable => Spanish ? "Este objeto no se apila" : "This item does not stack";

        internal static string FormatRange(CarryRule rule)
        {
            return rule.min == rule.max ? rule.max.ToString() : $"{rule.min}-{rule.max}";
        }
    }
}
