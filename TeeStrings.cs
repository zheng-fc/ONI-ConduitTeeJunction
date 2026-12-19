using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace ConduitTeeJunction
{
    public static class STRINGS
    {
        public static class BUILDINGS
        {
            public static class PREFABS
            {
                public static class LIQUIDSPLITTERTEE
                {
                    public static LocString NAME = "<link=\"LIQUIDSPLITTERTEE\">Liquid Splitter Tee</link>";
                    public static LocString DESC = "A compact tee fitting with a switchable priority valve, enabling prioritized liquid routing and overflow without complex bridge arrays.";
                    public static LocString EFFECT = "Splits one <link=\"ELEMENTS_LIQUID\">Liquid</link> conduit into two outputs: the <b>Green Port</b> and the <b>Orange Port</b> (1-in, 2-out).\n\nToggle between <b>Green Port Priority</b> and <b>Orange Port Priority</b> with one click. Excess flow automatically overflows through the secondary output when the prioritized output is full or blocked.";
                }

                public static class LIQUIDMERGERTEE
                {
                    public static LocString NAME = "<link=\"LIQUIDMERGERTEE\">Liquid Merger Tee</link>";
                    public static LocString DESC = "A compact tee fitting with a switchable priority check valve, letting you set primary and backup liquid sources without building bridge junctions.";
                    public static LocString EFFECT = "Merges two <link=\"ELEMENTS_LIQUID\">Liquid</link> inputs from the <b>White Port</b> and the <b>Orange Port</b> into a single output (2-in, 1-out).\n\nToggle between <b>White Port Priority</b> and <b>Orange Port Priority</b> with one click. When the prioritized input is empty or not full, flow is automatically supplemented from the secondary input.";
                }

                public static class GASSPLITTERTEE
                {
                    public static LocString NAME = "<link=\"GASSPLITTERTEE\">Gas Splitter Tee</link>";
                    public static LocString DESC = "A compact tee fitting with a switchable priority damper, enabling prioritized gas delivery and overflow without gas bridge routing.";
                    public static LocString EFFECT = "Splits one <link=\"ELEMENTS_GAS\">Gas</link> conduit into two outputs: the <b>Green Port</b> and the <b>Orange Port</b> (1-in, 2-out).\n\nToggle between <b>Green Port Priority</b> and <b>Orange Port Priority</b> with one click. Excess flow automatically overflows through the secondary output when the prioritized output is full or blocked.";
                }

                public static class GASMERGERTEE
                {
                    public static LocString NAME = "<link=\"GASMERGERTEE\">Gas Merger Tee</link>";
                    public static LocString DESC = "A compact tee fitting with a switchable priority one-way valve, letting you set primary and backup gas sources without gas bridge junctions.";
                    public static LocString EFFECT = "Merges two <link=\"ELEMENTS_GAS\">Gas</link> inputs from the <b>White Port</b> and the <b>Orange Port</b> into a single output (2-in, 1-out).\n\nToggle between <b>White Port Priority</b> and <b>Orange Port Priority</b> with one click. When the prioritized input is empty or not full, flow is automatically supplemented from the secondary input.";
                }
            }
        }

        public static class UI
        {
            public static class UISIDESCREENS
            {
                public static class CONDUIT_TEE
                {
                    public static LocString SPLITTER_GREEN_FIRST_LABEL = "Green Port Priority (Inline)";
                    public static LocString SPLITTER_GREEN_FIRST_TOOLTIP = "Prioritizes output through the <b>Green Port (Inline Output)</b>. Overflows through the <b>Orange Port (Center Branch)</b> when the Green Port is full or blocked.";

                    public static LocString SPLITTER_ORANGE_FIRST_LABEL = "Orange Port Priority (Branch)";
                    public static LocString SPLITTER_ORANGE_FIRST_TOOLTIP = "Prioritizes output through the <b>Orange Port (Center Branch)</b>. Overflows through the <b>Green Port (Inline Output)</b> when the Orange Port is full or blocked.";

                    public static LocString MERGER_WHITE_FIRST_LABEL = "White Port Priority (Inline)";
                    public static LocString MERGER_WHITE_FIRST_TOOLTIP = "Prioritizes input from the <b>White Port (Inline Input)</b>. Supplements from the <b>Orange Port (Center Branch)</b> when the White Port is empty or not full.";

                    public static LocString MERGER_ORANGE_FIRST_LABEL = "Orange Port Priority (Branch)";
                    public static LocString MERGER_ORANGE_FIRST_TOOLTIP = "Prioritizes input from the <b>Orange Port (Center Branch)</b>. Supplements from the <b>White Port (Inline Input)</b> when the Orange Port is empty or not full.";
                }
            }

            public static class USERMENUACTIONS
            {
                public static class CONDUIT_TEE
                {
                    public static LocString SWITCH_TO_ORANGE = "Switch to: Orange First";
                    public static LocString SWITCH_TO_GREEN = "Switch to: Green First";
                    public static LocString SWITCH_TO_WHITE = "Switch to: White First";

                    public static LocString SPLITTER_SWAP_TOOLTIP = "Quickly toggle between Green Port Priority and Orange Port Priority.";
                    public static LocString MERGER_SWAP_TOOLTIP = "Quickly toggle between White Port Priority and Orange Port Priority.";
                }
            }
        }

        public static class BUILDING
        {
            public static class STATUSITEMS
            {
                public static class CONDUIT_TEE_SPLITTER
                {
                    public static LocString GREEN_FIRST = "Split Priority: Green Port First (Overflow to Orange)";
                    public static LocString ORANGE_FIRST = "Split Priority: Orange Port First (Overflow to Green)";
                    public static LocString TOOLTIP = "Use the side screen options or action button below to toggle between Green Port Priority and Orange Port Priority.";
                }

                public static class CONDUIT_TEE_MERGER
                {
                    public static LocString WHITE_FIRST = "Merge Priority: White Port First (Backup from Orange)";
                    public static LocString ORANGE_FIRST = "Merge Priority: Orange Port First (Backup from White)";
                    public static LocString TOOLTIP = "Use the side screen options or action button below to toggle between White Port Priority and Orange Port Priority.";
                }
            }
        }
    }

    public static class TeeStrings
    {
        private static bool keysRegistered;
        private static string cachedModDir;

        public static void RegisterAndLoadTranslations(string modDir)
        {
            if (!string.IsNullOrEmpty(modDir))
            {
                cachedModDir = modDir;
            }

            if (!keysRegistered)
            {
                Localization.RegisterForTranslation(typeof(STRINGS));
                SyncGlobalBuildingStrings();
                keysRegistered = true;
            }

            string effectiveModDir = !string.IsNullOrEmpty(modDir) ? modDir : cachedModDir;
            if (string.IsNullOrEmpty(effectiveModDir))
            {
                return;
            }

            Localization.Locale locale = Localization.GetLocale();
            if (locale == null)
            {
                return;
            }

            string translationsDir = Path.Combine(effectiveModDir, "translations");
            string poPath = null;

            if (!string.IsNullOrEmpty(locale.Code))
            {
                string exactPath = Path.Combine(translationsDir, locale.Code + ".po");
                if (File.Exists(exactPath))
                {
                    poPath = exactPath;
                }
            }

            if (poPath == null &&
                (locale.Lang == Localization.Language.Chinese ||
                 (!string.IsNullOrEmpty(locale.Code) && locale.Code.StartsWith("zh", StringComparison.OrdinalIgnoreCase))))
            {
                string zhPath = Path.Combine(translationsDir, "zh.po");
                if (File.Exists(zhPath))
                {
                    poPath = zhPath;
                }
            }

            if (poPath != null)
            {
                Dictionary<string, string> loadedStrings = Localization.LoadStringsFile(poPath, false);
                if (loadedStrings != null && loadedStrings.Count > 0)
                {
                    Localization.OverloadStrings(loadedStrings);
                    RewriteStrings(typeof(STRINGS));
                    SyncGlobalBuildingStrings();
                    Debug.Log($"[ConduitTeeJunction] Loaded {loadedStrings.Count} translations from {poPath}");
                }
            }
            else
            {
                SyncGlobalBuildingStrings();
            }
        }

        private static void RewriteStrings(Type type)
        {
            FieldInfo[] fields = type.GetFields(BindingFlags.Public | BindingFlags.Static);
            for (int i = 0; i < fields.Length; i++)
            {
                FieldInfo field = fields[i];
                if (field.FieldType == typeof(LocString) &&
                    field.GetValue(null) is LocString loc &&
                    loc.key.IsValid())
                {
                    Strings.Add(loc.key.String, loc.text);
                }
            }

            Type[] nestedTypes = type.GetNestedTypes(BindingFlags.Public);
            for (int i = 0; i < nestedTypes.Length; i++)
            {
                RewriteStrings(nestedTypes[i]);
            }
        }

        private static void SyncGlobalBuildingStrings()
        {
            Strings.Add("STRINGS.BUILDINGS.PREFABS.LIQUIDSPLITTERTEE.NAME", STRINGS.BUILDINGS.PREFABS.LIQUIDSPLITTERTEE.NAME.text);
            Strings.Add("STRINGS.BUILDINGS.PREFABS.LIQUIDSPLITTERTEE.DESC", STRINGS.BUILDINGS.PREFABS.LIQUIDSPLITTERTEE.DESC.text);
            Strings.Add("STRINGS.BUILDINGS.PREFABS.LIQUIDSPLITTERTEE.EFFECT", STRINGS.BUILDINGS.PREFABS.LIQUIDSPLITTERTEE.EFFECT.text);

            Strings.Add("STRINGS.BUILDINGS.PREFABS.LIQUIDMERGERTEE.NAME", STRINGS.BUILDINGS.PREFABS.LIQUIDMERGERTEE.NAME.text);
            Strings.Add("STRINGS.BUILDINGS.PREFABS.LIQUIDMERGERTEE.DESC", STRINGS.BUILDINGS.PREFABS.LIQUIDMERGERTEE.DESC.text);
            Strings.Add("STRINGS.BUILDINGS.PREFABS.LIQUIDMERGERTEE.EFFECT", STRINGS.BUILDINGS.PREFABS.LIQUIDMERGERTEE.EFFECT.text);

            Strings.Add("STRINGS.BUILDINGS.PREFABS.GASSPLITTERTEE.NAME", STRINGS.BUILDINGS.PREFABS.GASSPLITTERTEE.NAME.text);
            Strings.Add("STRINGS.BUILDINGS.PREFABS.GASSPLITTERTEE.DESC", STRINGS.BUILDINGS.PREFABS.GASSPLITTERTEE.DESC.text);
            Strings.Add("STRINGS.BUILDINGS.PREFABS.GASSPLITTERTEE.EFFECT", STRINGS.BUILDINGS.PREFABS.GASSPLITTERTEE.EFFECT.text);

            Strings.Add("STRINGS.BUILDINGS.PREFABS.GASMERGERTEE.NAME", STRINGS.BUILDINGS.PREFABS.GASMERGERTEE.NAME.text);
            Strings.Add("STRINGS.BUILDINGS.PREFABS.GASMERGERTEE.DESC", STRINGS.BUILDINGS.PREFABS.GASMERGERTEE.DESC.text);
            Strings.Add("STRINGS.BUILDINGS.PREFABS.GASMERGERTEE.EFFECT", STRINGS.BUILDINGS.PREFABS.GASMERGERTEE.EFFECT.text);
        }

        public static string Get(LocString locString)
        {
            if (locString == null)
            {
                return string.Empty;
            }

            if (locString.key.IsValid() && Strings.TryGet(locString.key, out StringEntry entry))
            {
                return entry.String;
            }

            return locString.text;
        }
    }
}
