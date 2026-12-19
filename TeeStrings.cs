namespace ConduitTeeJunction
{
    public static class TeeStrings
    {
        public static class UI
        {
            public static class UISIDESCREENS
            {
                public static class CONDUIT_TEE
                {
                    public const string SPLITTER_GREEN_FIRST_LABEL = "绿口输出优先（直通端）";
                    public const string SPLITTER_GREEN_FIRST_TOOLTIP = "优先从<b>绿口（直通输出端）</b>输出流体；当绿口满管或受阻时，自动从<b>橙口（中心侧支端）</b>溢出。";

                    public const string SPLITTER_ORANGE_FIRST_LABEL = "橙口输出优先（侧支端）";
                    public const string SPLITTER_ORANGE_FIRST_TOOLTIP = "优先从<b>橙口（中心侧支端）</b>输出流体；当橙口满管或受阻时，自动从<b>绿口（直通输出端）</b>溢出。";

                    public const string MERGER_WHITE_FIRST_LABEL = "白口输入优先（直通端）";
                    public const string MERGER_WHITE_FIRST_TOOLTIP = "优先从<b>白口（直通输入端）</b>抽取流体；当白口无流体或不满一格时，自动从<b>橙口（中心侧支端）</b>补充。";

                    public const string MERGER_ORANGE_FIRST_LABEL = "橙口输入优先（侧支端）";
                    public const string MERGER_ORANGE_FIRST_TOOLTIP = "优先从<b>橙口（中心侧支端）</b>抽取流体；当橙口无流体或不满一格时，自动从<b>白口（直通输入端）</b>补充。";
                }
            }

            public static class USERMENUACTIONS
            {
                public static class CONDUIT_TEE
                {
                    public const string SWITCH_TO_ORANGE = "切换为：橙口优先";
                    public const string SWITCH_TO_GREEN = "切换为：绿口优先";
                    public const string SWITCH_TO_WHITE = "切换为：白口优先";

                    public const string SPLITTER_SWAP_TOOLTIP = "在「绿口输出优先」与「橙口输出优先」之间一键切换。";
                    public const string MERGER_SWAP_TOOLTIP = "在「白口输入优先」与「橙口输入优先」之间一键切换。";
                }
            }
        }

        public static class BUILDING
        {
            public static class STATUSITEMS
            {
                public static class CONDUIT_TEE_SPLITTER
                {
                    public const string GREEN_FIRST = "分流优先级: 绿口输出优先（余量溢至橙口）";
                    public const string ORANGE_FIRST = "分流优先级: 橙口输出优先（余量溢至绿口）";
                    public const string TOOLTIP = "可在右侧选项或底部按钮中一键切换「绿口优先」与「橙口优先」。";
                }

                public static class CONDUIT_TEE_MERGER
                {
                    public const string WHITE_FIRST = "合流优先级: 白口输入优先（不足由橙口补充）";
                    public const string ORANGE_FIRST = "合流优先级: 橙口输入优先（不足由白口补充）";
                    public const string TOOLTIP = "可在右侧选项或底部按钮中一键切换「白口优先」与「橙口优先」。";
                }
            }
        }

        public static void RegisterAllStrings()
        {
            string liquidLink = global::STRINGS.UI.FormatAsLink("液体", "ELEMENTS_LIQUID");
            string gasLink = global::STRINGS.UI.FormatAsLink("气体", "ELEMENTS_GAS");

            // 1. 液体分流三通（一输入二输出）
            RegisterBuildingStrings(
                LiquidSplitterTeeConfig.ID,
                "液体分流三通",
                "集成了可切换优先级阀芯的简易三通管件，无需复杂液桥阵列即可实现优先供液与溢流排放。",
                $"将一路{liquidLink}管道分流至<b>绿口</b>与<b>橙口</b>两个输出端（一进二出）。\n\n支持一键切换<b>绿口优先</b>或<b>橙口优先</b>：优先输出端满管或受阻时，余量自动从另一输出端溢出。");

            // 2. 液体合流三通（二输入一输出）
            RegisterBuildingStrings(
                LiquidMergerTeeConfig.ID,
                "液体合流三通",
                "集成了可切换优先级止回结构的简易三通管件，无需搭建液桥并线即可指定主副水源汇入顺序。",
                $"将<b>白口</b>与<b>橙口</b>两路{liquidLink}输入汇合至一路输出（二进一出）。\n\n支持一键切换<b>白口优先</b>或<b>橙口优先</b>：优先输入端无流量或不满时，自动由另一输入端补流。");

            // 3. 气体分流三通（一输入二输出）
            RegisterBuildingStrings(
                GasSplitterTeeConfig.ID,
                "气体分流三通",
                "集成了可切换优先级风门的简易三通管件，无需气桥绕线即可实现优先供气与余气溢流。",
                $"将一路{gasLink}管道分流至<b>绿口</b>与<b>橙口</b>两个输出端（一进二出）。\n\n支持一键切换<b>绿口优先</b>或<b>橙口优先</b>：优先输出端满管或受阻时，余量自动从另一输出端溢出。");

            // 4. 气体合流三通（二输入一输出）
            RegisterBuildingStrings(
                GasMergerTeeConfig.ID,
                "气体合流三通",
                "集成了可切换优先级单向阀的简易三通管件，无需搭建气桥并线即可指定主副气源汇入顺序。",
                $"将<b>白口</b>与<b>橙口</b>两路{gasLink}输入汇合至一路输出（二进一出）。\n\n支持一键切换<b>白口优先</b>或<b>橙口优先</b>：优先输入端无流量或不满时，自动由另一输入端补流。");
        }

        private static void RegisterBuildingStrings(string buildingId, string name, string desc, string effect)
        {
            string upper = buildingId.ToUpperInvariant();
            Strings.Add($"STRINGS.BUILDINGS.PREFABS.{upper}.NAME", global::STRINGS.UI.FormatAsLink(name, buildingId));
            Strings.Add($"STRINGS.BUILDINGS.PREFABS.{upper}.DESC", desc);
            Strings.Add($"STRINGS.BUILDINGS.PREFABS.{upper}.EFFECT", effect);
        }
    }
}
