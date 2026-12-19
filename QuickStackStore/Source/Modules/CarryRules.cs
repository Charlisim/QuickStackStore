using System.Collections.Generic;
using static ItemDrop;

namespace QuickStackStore
{
    /// <summary>
    /// "Always carry" amounts per item, from the CarryAlways config entry.
    /// Restocking fetches these items even when none are carried, and quick stacking leaves the amount behind.
    /// </summary>
    internal static class CarryRules
    {
        private static Dictionary<string, CarryRule> rules = new Dictionary<string, CarryRule>();

        // rules that were below their minimum when the current restock started; they fill to their maximum across all containers of that restock
        private static readonly HashSet<CarryRule> restocking = new HashSet<CarryRule>();

        internal static void Load(string configText)
        {
            var rejected = new List<string>();
            rules = CarryRuleParser.Parse(configText, rejected);
            restocking.Clear();

            foreach (string entry in rejected)
            {
                Helper.LogO($"CarryAlways: ignoring '{entry}', expected 'Name:amount' or 'Name:min-max'", QSSConfig.DebugLevel.Warning);
            }
        }

        // a rule can name the item by prefab name (Sausages), by its token ($item_sausages) or by the name shown in game in the current language
        internal static bool TryGetRule(ItemData item, out CarryRule rule)
        {
            rule = null;

            if (rules.Count == 0 || item == null)
            {
                return false;
            }

            if (item.m_dropPrefab && rules.TryGetValue(item.m_dropPrefab.name, out rule))
            {
                return true;
            }

            if (rules.TryGetValue(item.m_shared.m_name, out rule))
            {
                return true;
            }

            return Localization.instance != null && rules.TryGetValue(Localization.instance.Localize(item.m_shared.m_name), out rule);
        }

        /// <summary>How many of this item are carried, counted the way its rule counts them if it has one.</summary>
        internal static int CountCarried(Inventory playerInventory, ItemData like)
        {
            if (TryGetRule(like, out CarryRule rule))
            {
                return CountCarried(playerInventory, rule);
            }

            int count = 0;

            foreach (ItemData item in playerInventory.m_inventory)
            {
                if (item.m_shared.m_name == like.m_shared.m_name)
                {
                    count += item.m_stack;
                }
            }

            return count;
        }

        internal static void SetRule(ItemData item, int min, int max)
        {
            if (TryGetRule(item, out CarryRule existing))
            {
                rules.Remove(existing.itemName);
            }

            // the prefab name does not change with the game language
            string itemName = item.m_dropPrefab ? item.m_dropPrefab.name : item.m_shared.m_name;
            rules[itemName] = new CarryRule(itemName, System.Math.Min(min, max), max);

            Save();
        }

        internal static void RemoveRule(ItemData item)
        {
            if (TryGetRule(item, out CarryRule existing))
            {
                rules.Remove(existing.itemName);
                Save();
            }
        }

        // the config entry is the single stored form of the rules; assigning it writes the file and reloads through SettingChanged
        private static void Save()
        {
            QSSConfig.RestockConfig.CarryAlways.Value = CarryRuleParser.Serialize(rules.Values);
        }

        private static int CountCarried(Inventory playerInventory, CarryRule rule)
        {
            int count = 0;

            foreach (ItemData item in playerInventory.m_inventory)
            {
                if (TryGetRule(item, out CarryRule itemRule) && itemRule == rule)
                {
                    count += item.m_stack;
                }
            }

            return count;
        }

        /// <returns>how many of this stack quick stacking may move away; the whole stack if the item has no rule</returns>
        internal static int GetQuickStackAllowance(Inventory playerInventory, ItemData item)
        {
            if (!TryGetRule(item, out CarryRule rule))
            {
                return item.m_stack;
            }

            int surplus = CountCarried(playerInventory, rule) - rule.max;

            return surplus <= 0 ? 0 : System.Math.Min(surplus, item.m_stack);
        }

        /// <returns>how many rules need restocking</returns>
        internal static int BeginRestock(Inventory playerInventory)
        {
            restocking.Clear();

            foreach (CarryRule rule in rules.Values)
            {
                if (CountCarried(playerInventory, rule) < rule.min)
                {
                    restocking.Add(rule);
                }
            }

            return restocking.Count;
        }

        /// <returns>how many rules reached their maximum from this container</returns>
        internal static int RestockFrom(Inventory playerInventory, Inventory container, HashSet<Vector2i> partiallyFilledStacks)
        {
            if (restocking.Count == 0)
            {
                return 0;
            }

            int completedRules = 0;

            for (int i = container.m_inventory.Count - 1; i >= 0 && restocking.Count > 0; i--)
            {
                ItemData containerItem = container.m_inventory[i];

                if (containerItem.m_customData != null && containerItem.m_customData.Count > 0)
                {
                    continue;
                }

                if (!TryGetRule(containerItem, out CarryRule rule) || !restocking.Contains(rule))
                {
                    continue;
                }

                int amount = System.Math.Min(rule.max - CountCarried(playerInventory, rule), containerItem.m_stack);

                if (amount > 0)
                {
                    ItemData moved = containerItem.Clone();
                    moved.m_stack = amount;

                    if (!playerInventory.CanAddItem(moved, amount) || !playerInventory.AddItem(moved))
                    {
                        continue;
                    }

                    container.RemoveItem(containerItem, amount);
                }

                if (CountCarried(playerInventory, rule) >= rule.max)
                {
                    restocking.Remove(rule);
                    completedRules++;
                }
                else if (amount > 0)
                {
                    MarkPartiallyFilled(playerInventory, rule, partiallyFilledStacks);
                }
            }

            return completedRules;
        }

        private static void MarkPartiallyFilled(Inventory playerInventory, CarryRule rule, HashSet<Vector2i> partiallyFilledStacks)
        {
            foreach (ItemData item in playerInventory.m_inventory)
            {
                if (TryGetRule(item, out CarryRule itemRule) && itemRule == rule)
                {
                    partiallyFilledStacks.Add(item.m_gridPos);
                    return;
                }
            }
        }
    }
}
