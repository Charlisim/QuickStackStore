using UnityEngine;
using static ItemDrop;

namespace QuickStackStore
{
    /// <summary>
    /// In-game window to set the "always carry" range of one item. Opened for the hovered inventory item.
    /// Drawn with IMGUI so it does not depend on the layout of the game's own inventory prefabs.
    /// </summary>
    internal sealed class CarryRuleEditor : MonoBehaviour
    {
        private const int WindowId = 0x51535343;
        private const float ReferenceHeight = 1080f;
        private const float Width = 330f;
        private const float Height = 235f;

        private static CarryRuleEditor instance;

        private ItemData item;
        private string displayName;
        private bool hasExistingRule;
        private int min;
        private int max;
        private Rect windowRect;

        internal static bool IsOpen => instance && instance.item != null;

        internal static void Create(GameObject host)
        {
            instance = host.AddComponent<CarryRuleEditor>();
        }

        private static float Scale => Mathf.Max(1f, Screen.height / ReferenceHeight);

        /// <returns>true if the pointer was over an item of the player inventory</returns>
        internal static bool OpenForHoveredItem()
        {
            if (!instance || !InventoryGui.instance || !Player.m_localPlayer)
            {
                return false;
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

            instance.Open(hovered, pointer);
            return true;
        }

        private void Open(ItemData hovered, Vector3 pointer)
        {
            item = hovered;
            displayName = Localization.instance.Localize(hovered.m_shared.m_name);
            hasExistingRule = CarryRules.TryGetRule(hovered, out CarryRule rule);

            if (hasExistingRule)
            {
                min = rule.min;
                max = rule.max;
            }
            else
            {
                // start from what is carried right now, the usual intent is "keep it like this"
                max = Mathf.Max(1, CarryRules.CountCarried(Player.m_localPlayer.GetInventory(), hovered));
                min = max;
            }

            float scale = Scale;
            float x = Mathf.Clamp(pointer.x / scale + 20f, 0f, Screen.width / scale - Width);
            // IMGUI has its origin at the top, the pointer position at the bottom
            float y = Mathf.Clamp((Screen.height - pointer.y) / scale - Height / 2f, 0f, Screen.height / scale - Height);
            windowRect = new Rect(x, y, Width, Height);
        }

        internal static void Close()
        {
            if (instance)
            {
                instance.item = null;
            }
        }

        private void OnGUI()
        {
            if (item == null)
            {
                return;
            }

            if (!InventoryGui.IsVisible() || !Player.m_localPlayer)
            {
                Close();
                return;
            }

            float scale = Scale;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            windowRect = GUI.Window(WindowId, windowRect, DrawWindow, CarryTexts.Title);
        }

        private void DrawWindow(int id)
        {
            GUILayout.Label($"<b>{displayName}</b>");
            GUILayout.Label(string.Format(CarryTexts.CarriedNow, CarryRules.CountCarried(Player.m_localPlayer.GetInventory(), item)));

            int newMin = DrawAmountRow(CarryTexts.Minimum, min);
            int newMax = DrawAmountRow(CarryTexts.Maximum, max);

            // the row that was edited wins, the other one follows so that min never exceeds max
            if (newMax != max)
            {
                max = Mathf.Max(1, newMax);
                min = Mathf.Min(min, max);
            }
            else if (newMin != min)
            {
                min = Mathf.Max(1, newMin);
                max = Mathf.Max(max, min);
            }

            GUILayout.Label($"<size=11>{CarryTexts.Explanation}</size>");
            GUILayout.FlexibleSpace();

            GUILayout.BeginHorizontal();

            if (GUILayout.Button(CarryTexts.Save))
            {
                CarryRules.SetRule(item, min, max);
                Close();
            }

            if (hasExistingRule && GUILayout.Button(CarryTexts.Remove))
            {
                CarryRules.RemoveRule(item);
                Close();
            }

            if (GUILayout.Button(CarryTexts.Cancel))
            {
                Close();
            }

            GUILayout.EndHorizontal();

            GUI.DragWindow();
        }

        private static int DrawAmountRow(string label, int value)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, GUILayout.Width(80f));

            if (GUILayout.Button("-10", GUILayout.Width(40f))) value -= 10;
            if (GUILayout.Button("-1", GUILayout.Width(34f))) value -= 1;

            GUILayout.Label($"<b>{value}</b>", GUILayout.Width(46f));

            if (GUILayout.Button("+1", GUILayout.Width(34f))) value += 1;
            if (GUILayout.Button("+10", GUILayout.Width(40f))) value += 10;

            GUILayout.EndHorizontal();

            return value;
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
        internal static string CarriedNow => Spanish ? "Llevas ahora: {0}" : "Carried now: {0}";
        internal static string NotStackable => Spanish ? "Este objeto no se apila" : "This item does not stack";

        internal static string Explanation => Spanish
            ? "Reabastecer trae hasta el máximo cuando llevas menos del mínimo. El apilado rápido conserva el máximo."
            : "Restocking fills up to the maximum once you carry less than the minimum. Quick stacking keeps the maximum.";

        internal static string FormatRange(CarryRule rule)
        {
            return rule.min == rule.max ? rule.max.ToString() : $"{rule.min}-{rule.max}";
        }
    }
}
