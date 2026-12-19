using System;
using System.Collections.Generic;

namespace QuickStackStore
{
    /// <summary>
    /// How many of one item the player wants to carry. Restocking starts once the carried amount drops
    /// below <see cref="min"/> and then fills up to <see cref="max"/>. Quick stacking keeps <see cref="max"/>.
    /// </summary>
    internal sealed class CarryRule
    {
        internal readonly string itemName;
        internal readonly int min;
        internal readonly int max;

        internal CarryRule(string itemName, int min, int max)
        {
            this.itemName = itemName;
            this.min = min;
            this.max = max;
        }
    }

    /// <summary>
    /// Parses the config text "Name:min-max, Name:amount". Has no game dependencies so it can be tested on its own.
    /// </summary>
    internal static class CarryRuleParser
    {
        internal static Dictionary<string, CarryRule> Parse(string text, List<string> rejectedEntries = null)
        {
            var rules = new Dictionary<string, CarryRule>(StringComparer.OrdinalIgnoreCase);

            if (string.IsNullOrWhiteSpace(text))
            {
                return rules;
            }

            foreach (string rawEntry in text.Split(','))
            {
                string entry = rawEntry.Trim();

                if (entry.Length == 0)
                {
                    continue;
                }

                if (TryParseEntry(entry, out CarryRule rule))
                {
                    rules[rule.itemName] = rule;
                }
                else
                {
                    rejectedEntries?.Add(entry);
                }
            }

            return rules;
        }

        internal static string Serialize(IEnumerable<CarryRule> rules)
        {
            var entries = new List<string>();

            foreach (CarryRule rule in rules)
            {
                entries.Add(rule.min == rule.max ? $"{rule.itemName}:{rule.max}" : $"{rule.itemName}:{rule.min}-{rule.max}");
            }

            return string.Join(", ", entries);
        }

        private static bool TryParseEntry(string entry, out CarryRule rule)
        {
            rule = null;

            // the last colon, so item names that contain one still work
            int separator = entry.LastIndexOf(':');

            if (separator <= 0 || separator == entry.Length - 1)
            {
                return false;
            }

            string itemName = entry.Substring(0, separator).Trim();
            string[] amounts = entry.Substring(separator + 1).Split('-');

            if (itemName.Length == 0 || amounts.Length > 2 || !int.TryParse(amounts[0].Trim(), out int first))
            {
                return false;
            }

            int second = first;

            if (amounts.Length == 2 && !int.TryParse(amounts[1].Trim(), out second))
            {
                return false;
            }

            int max = Math.Max(first, second);
            int min = Math.Min(first, second);

            if (max <= 0)
            {
                return false;
            }

            rule = new CarryRule(itemName, Math.Max(min, 1), max);
            return true;
        }
    }
}
