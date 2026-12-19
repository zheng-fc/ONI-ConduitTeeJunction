using System;
using System.Collections.Generic;
using KSerialization;
using UnityEngine;

namespace ConduitTeeJunction
{
    public enum TeeMode
    {
        /// <summary>
        /// 一输入二输出（分流三通）
        /// </summary>
        Splitter = 0,

        /// <summary>
        /// 二输入一输出（合流三通）
        /// </summary>
        Merger = 1
    }

    /// <summary>
    /// 简易三通液体/气体管道核心组件：
    /// - 分流形态（Splitter）：1 输入口 (-1,0) -> 直通绿口 (+1,0) 或 中心侧支橙口 (0,0)
    /// - 合流形态（Merger）：直通白口 (-1,0) 与 中心侧支橙口 (0,0) -> 1 输出口 (+1,0)
    /// 仅提供两种直观的优先级选择（直通口优先 / 中心橙口优先），通过原生二选一面板（IFewOptionSideScreen）与底部快捷按钮一键切换。
    /// </summary>
    [SerializationConfig(MemberSerialization.OptIn)]
    public sealed class ConduitTee : KMonoBehaviour, FewOptionSideScreen.IFewOptionSideScreen, IBridgedNetworkItem
    {
        private static readonly Tag PrimaryPortFirstTag = new Tag("ConduitTee_PrimaryFirst");
        private static readonly Tag SecondaryPortFirstTag = new Tag("ConduitTee_SecondaryFirst");

        private static readonly Color GreenPortColor = new Color(0.35f, 0.95f, 0.40f, 1f);
        private static readonly Color WhitePortColor = new Color(0.95f, 0.95f, 0.95f, 1f);
        private static readonly Color OrangePortColor = new Color(1.00f, 0.62f, 0.16f, 1f);

        private static StatusItem splitterStatusItem;
        private static StatusItem mergerStatusItem;

        private static void OnCopySettingsCallback(object target, object data)
        {
            if (target is ConduitTee tee)
            {
                tee.OnCopySettings(data as GameObject);
            }
        }

        private static void OnRefreshUserMenuCallback(object target, object data)
        {
            if (target is ConduitTee tee)
            {
                tee.OnRefreshUserMenu();
            }
        }

        [SerializeField]
        public ConduitType conduitType = ConduitType.Liquid;

        [SerializeField]
        public TeeMode mode = TeeMode.Splitter;

        [SerializeField]
        public CellOffset secondaryPortOffset = new CellOffset(0, 0);

        /// <summary>
        /// false（默认）= 直通端口优先（分流时为绿口优先，合流时为白口优先）；
        /// true = 中心侧支橙口优先。
        /// </summary>
        [Serialize]
        private bool preferSecondaryPort;

        [MyCmpReq]
        private Building building = null;

        [MyCmpGet]
        private KSelectable selectable = null;

        [MyCmpGet]
        private KBatchedAnimController animController = null;

        private int primaryInputCell = Grid.InvalidCell;
        private int primaryOutputCell = Grid.InvalidCell;
        private int secondaryCell = Grid.InvalidCell;
        private FlowUtilityNetwork.NetworkItem secondaryNetworkItem;
        private Guid statusHandle;

        public bool PreferSecondaryPort
        {
            get => preferSecondaryPort;
            set
            {
                if (preferSecondaryPort != value)
                {
                    preferSecondaryPort = value;
                    RefreshStatusItem();
                    RefreshUI();
                }
            }
        }

        // ====== FewOptionSideScreen.IFewOptionSideScreen 实现（原生二选一单选按钮面板） ======

        public FewOptionSideScreen.IFewOptionSideScreen.Option[] GetOptions()
        {
            Sprite icon = GetOptionIconSprite();

            if (mode == TeeMode.Splitter)
            {
                return new[]
                {
                    new FewOptionSideScreen.IFewOptionSideScreen.Option(
                        PrimaryPortFirstTag,
                        TeeStrings.Get(STRINGS.UI.UISIDESCREENS.CONDUIT_TEE.SPLITTER_GREEN_FIRST_LABEL),
                        new Tuple<Sprite, Color>(icon, GreenPortColor),
                        TeeStrings.Get(STRINGS.UI.UISIDESCREENS.CONDUIT_TEE.SPLITTER_GREEN_FIRST_TOOLTIP)),

                    new FewOptionSideScreen.IFewOptionSideScreen.Option(
                        SecondaryPortFirstTag,
                        TeeStrings.Get(STRINGS.UI.UISIDESCREENS.CONDUIT_TEE.SPLITTER_ORANGE_FIRST_LABEL),
                        new Tuple<Sprite, Color>(icon, OrangePortColor),
                        TeeStrings.Get(STRINGS.UI.UISIDESCREENS.CONDUIT_TEE.SPLITTER_ORANGE_FIRST_TOOLTIP))
                };
            }

            return new[]
            {
                new FewOptionSideScreen.IFewOptionSideScreen.Option(
                    PrimaryPortFirstTag,
                    TeeStrings.Get(STRINGS.UI.UISIDESCREENS.CONDUIT_TEE.MERGER_WHITE_FIRST_LABEL),
                    new Tuple<Sprite, Color>(icon, WhitePortColor),
                    TeeStrings.Get(STRINGS.UI.UISIDESCREENS.CONDUIT_TEE.MERGER_WHITE_FIRST_TOOLTIP)),

                new FewOptionSideScreen.IFewOptionSideScreen.Option(
                    SecondaryPortFirstTag,
                    TeeStrings.Get(STRINGS.UI.UISIDESCREENS.CONDUIT_TEE.MERGER_ORANGE_FIRST_LABEL),
                    new Tuple<Sprite, Color>(icon, OrangePortColor),
                    TeeStrings.Get(STRINGS.UI.UISIDESCREENS.CONDUIT_TEE.MERGER_ORANGE_FIRST_TOOLTIP))
            };
        }

        public void OnOptionSelected(FewOptionSideScreen.IFewOptionSideScreen.Option option)
        {
            PreferSecondaryPort = option.tag == SecondaryPortFirstTag;
        }

        public Tag GetSelectedOption()
        {
            return preferSecondaryPort ? SecondaryPortFirstTag : PrimaryPortFirstTag;
        }

        private Sprite GetOptionIconSprite()
        {
            Sprite sprite = Assets.GetSprite("action_direction_right");
            if (sprite != null)
            {
                return sprite;
            }

            Tuple<Sprite, Color> fallback = Def.GetUISprite(gameObject);
            return fallback != null ? fallback.first : null;
        }

        // ====== 生命周期 ======

        protected override void OnPrefabInit()
        {
            base.OnPrefabInit();
            Subscribe((int)GameHashes.CopySettings, OnCopySettingsCallback, this);
            Subscribe((int)GameHashes.RefreshUserMenu, OnRefreshUserMenuCallback, this);
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();

            primaryInputCell = building.GetUtilityInputCell();
            primaryOutputCell = building.GetUtilityOutputCell();

            int baseCell = Grid.PosToCell(transform.GetPosition());
            CellOffset rotatedSecondary = building.GetRotatedOffset(secondaryPortOffset);
            secondaryCell = Grid.OffsetCell(baseCell, rotatedSecondary);

            Endpoint secondaryEndpoint = mode == TeeMode.Splitter ? Endpoint.Source : Endpoint.Sink;
            secondaryNetworkItem = new FlowUtilityNetwork.NetworkItem(conduitType, secondaryEndpoint, secondaryCell, gameObject);
            Conduit.GetNetworkManager(conduitType).AddToNetworks(secondaryCell, secondaryNetworkItem, is_endpoint: true);

            Conduit.GetFlowManager(conduitType).AddConduitUpdater(OnConduitUpdate, ConduitFlowPriority.Default);

            // 柔和色调区分分流三通（冰青色）与合流三通（暖琥珀色）
            if (animController != null)
            {
                animController.TintColour = mode == TeeMode.Splitter
                    ? new Color32(195, 240, 255, 255)
                    : new Color32(255, 222, 185, 255);
            }

            EnsureStatusItems();
            RefreshStatusItem();
        }

        protected override void OnCleanUp()
        {
            Conduit.GetFlowManager(conduitType).RemoveConduitUpdater(OnConduitUpdate);

            if (secondaryNetworkItem != null && Grid.IsValidCell(secondaryCell))
            {
                Conduit.GetNetworkManager(conduitType).RemoveFromNetworks(secondaryCell, secondaryNetworkItem, is_endpoint: true);
                secondaryNetworkItem = null;
            }

            if (selectable != null && statusHandle != Guid.Empty)
            {
                statusHandle = selectable.RemoveStatusItem(statusHandle);
            }

            base.OnCleanUp();
        }

        // ====== 核心流体分流与合流逻辑 ======

        private void OnConduitUpdate(float dt)
        {
            ConduitFlow flow = Conduit.GetFlowManager(conduitType);
            if (flow == null)
            {
                return;
            }

            if (mode == TeeMode.Splitter)
            {
                UpdateSplitter(flow);
            }
            else
            {
                UpdateMerger(flow);
            }
        }

        /// <summary>
        /// 一输入二输出（分流）：
        /// - 绿口优先时：先送往绿口，满管/受阻时余量自动从橙口输出；
        /// - 橙口优先时：先送往橙口，满管/受阻时余量自动从绿口输出。
        /// </summary>
        private void UpdateSplitter(ConduitFlow flow)
        {
            if (!flow.HasConduit(primaryInputCell))
            {
                return;
            }

            if (flow.GetContents(primaryInputCell).mass <= 0f)
            {
                return;
            }

            int firstOut = preferSecondaryPort ? secondaryCell : primaryOutputCell;
            int secondOut = preferSecondaryPort ? primaryOutputCell : secondaryCell;

            TransferBetweenCells(flow, primaryInputCell, firstOut);
            TransferBetweenCells(flow, primaryInputCell, secondOut);
        }

        /// <summary>
        /// 二输入一输出（合流）：
        /// - 白口优先时：先从白口抽取，白口无流体或不满一格流量（同元素）时自动从橙口补足；
        /// - 橙口优先时：先从橙口抽取，橙口无流体或不满一格流量（同元素）时自动从白口补足。
        /// </summary>
        private void UpdateMerger(ConduitFlow flow)
        {
            if (!flow.HasConduit(primaryOutputCell))
            {
                return;
            }

            int firstIn = preferSecondaryPort ? secondaryCell : primaryInputCell;
            int secondIn = preferSecondaryPort ? primaryInputCell : secondaryCell;

            TransferBetweenCells(flow, firstIn, primaryOutputCell);
            TransferBetweenCells(flow, secondIn, primaryOutputCell);
        }

        private float TransferBetweenCells(ConduitFlow flow, int fromCell, int toCell)
        {
            if (!flow.HasConduit(fromCell) || !flow.HasConduit(toCell))
            {
                return 0f;
            }

            ConduitFlow.ConduitContents fromContents = flow.GetContents(fromCell);
            if (fromContents.mass <= 0f)
            {
                return 0f;
            }

            float freeSpace = GetFreeSpaceForElement(flow, toCell, fromContents.element);
            if (freeSpace <= 0f)
            {
                return 0f;
            }

            float desiredMass = Mathf.Min(fromContents.mass, freeSpace);
            if (desiredMass <= 0f)
            {
                return 0f;
            }

            float ratio = Mathf.Clamp01(desiredMass / fromContents.mass);
            int movedDisease = (int)(ratio * fromContents.diseaseCount);

            float added = flow.AddElement(
                toCell,
                fromContents.element,
                desiredMass,
                fromContents.temperature,
                fromContents.diseaseIdx,
                movedDisease);

            if (added > 0f)
            {
                flow.RemoveElement(fromCell, added);
            }

            return added;
        }

        private float GetFreeSpaceForElement(ConduitFlow flow, int targetCell, SimHashes element)
        {
            if (!flow.HasConduit(targetCell))
            {
                return 0f;
            }

            float maxConduitMass = conduitType == ConduitType.Gas
                ? ConduitFlow.MAX_GAS_MASS
                : ConduitFlow.MAX_LIQUID_MASS;

            ConduitFlow.ConduitContents targetContents = flow.GetContents(targetCell);
            if (targetContents.mass <= 0f)
            {
                return maxConduitMass;
            }

            if (targetContents.element != element)
            {
                return 0f;
            }

            return Mathf.Max(0f, maxConduitMass - targetContents.mass);
        }

        // ====== IBridgedNetworkItem 实现 ======

        public void AddNetworks(ICollection<UtilityNetwork> networks)
        {
            IUtilityNetworkMgr mgr = Conduit.GetNetworkManager(conduitType);
            if (mgr == null)
            {
                return;
            }

            AddNetworkForCell(mgr, primaryInputCell, networks);
            AddNetworkForCell(mgr, primaryOutputCell, networks);
            AddNetworkForCell(mgr, secondaryCell, networks);
        }

        public bool IsConnectedToNetworks(ICollection<UtilityNetwork> networks)
        {
            IUtilityNetworkMgr mgr = Conduit.GetNetworkManager(conduitType);
            if (mgr == null)
            {
                return false;
            }

            UtilityNetwork n1 = mgr.GetNetworkForCell(primaryInputCell);
            UtilityNetwork n2 = mgr.GetNetworkForCell(primaryOutputCell);
            UtilityNetwork n3 = mgr.GetNetworkForCell(secondaryCell);

            return (n1 != null && networks.Contains(n1)) ||
                   (n2 != null && networks.Contains(n2)) ||
                   (n3 != null && networks.Contains(n3));
        }

        public int GetNetworkCell() => primaryInputCell;

        private static void AddNetworkForCell(IUtilityNetworkMgr mgr, int cell, ICollection<UtilityNetwork> networks)
        {
            UtilityNetwork net = mgr.GetNetworkForCell(cell);
            if (net != null && !networks.Contains(net))
            {
                networks.Add(net);
            }
        }

        // ====== UI 按钮、复制设置与状态栏 ======

        private void OnCopySettings(GameObject sourceGo)
        {
            if (sourceGo == null)
            {
                return;
            }

            ConduitTee source = sourceGo.GetComponent<ConduitTee>();
            if (source != null && source.mode == mode)
            {
                PreferSecondaryPort = source.PreferSecondaryPort;
            }
        }

        private void OnRefreshUserMenu()
        {
            string buttonText;
            string buttonTooltip;

            if (mode == TeeMode.Splitter)
            {
                buttonText = TeeStrings.Get(preferSecondaryPort
                    ? STRINGS.UI.USERMENUACTIONS.CONDUIT_TEE.SWITCH_TO_GREEN
                    : STRINGS.UI.USERMENUACTIONS.CONDUIT_TEE.SWITCH_TO_ORANGE);
                buttonTooltip = TeeStrings.Get(STRINGS.UI.USERMENUACTIONS.CONDUIT_TEE.SPLITTER_SWAP_TOOLTIP);
            }
            else
            {
                buttonText = TeeStrings.Get(preferSecondaryPort
                    ? STRINGS.UI.USERMENUACTIONS.CONDUIT_TEE.SWITCH_TO_WHITE
                    : STRINGS.UI.USERMENUACTIONS.CONDUIT_TEE.SWITCH_TO_ORANGE);
                buttonTooltip = TeeStrings.Get(STRINGS.UI.USERMENUACTIONS.CONDUIT_TEE.MERGER_SWAP_TOOLTIP);
            }

            Game.Instance.userMenu.AddButton(
                gameObject,
                new KIconButtonMenu.ButtonInfo(
                    iconName: "action_direction_both",
                    text: buttonText,
                    on_click: OnTogglePriority,
                    tooltipText: buttonTooltip));
        }

        private void OnTogglePriority()
        {
            PreferSecondaryPort = !PreferSecondaryPort;
        }

        private void RefreshUI()
        {
            Game.Instance?.userMenu?.Refresh(gameObject);

            if (DetailsScreen.Instance != null &&
                SelectTool.Instance != null &&
                SelectTool.Instance.selected == selectable)
            {
                FewOptionSideScreen[] screens = DetailsScreen.Instance.GetComponentsInChildren<FewOptionSideScreen>(true);
                if (screens != null)
                {
                    for (int i = 0; i < screens.Length; i++)
                    {
                        if (screens[i] != null && screens[i].gameObject.activeInHierarchy)
                        {
                            screens[i].SetTarget(gameObject);
                        }
                    }
                }
            }
        }

        private void RefreshStatusItem()
        {
            if (selectable == null)
            {
                return;
            }

            StatusItem item = mode == TeeMode.Splitter ? splitterStatusItem : mergerStatusItem;
            if (item == null)
            {
                return;
            }

            if (statusHandle != Guid.Empty)
            {
                statusHandle = selectable.RemoveStatusItem(statusHandle);
            }
            statusHandle = selectable.AddStatusItem(item, this);
        }

        private string FormatPriorityStatusText()
        {
            if (mode == TeeMode.Splitter)
            {
                return TeeStrings.Get(preferSecondaryPort
                    ? STRINGS.BUILDING.STATUSITEMS.CONDUIT_TEE_SPLITTER.ORANGE_FIRST
                    : STRINGS.BUILDING.STATUSITEMS.CONDUIT_TEE_SPLITTER.GREEN_FIRST);
            }

            return TeeStrings.Get(preferSecondaryPort
                ? STRINGS.BUILDING.STATUSITEMS.CONDUIT_TEE_MERGER.ORANGE_FIRST
                : STRINGS.BUILDING.STATUSITEMS.CONDUIT_TEE_MERGER.WHITE_FIRST);
        }

        private static void EnsureStatusItems()
        {
            if (splitterStatusItem == null)
            {
                splitterStatusItem = new StatusItem(
                    id: "CONDUIT_TEE_SPLITTER_PRIORITY",
                    prefix: "BUILDING",
                    icon: string.Empty,
                    icon_type: StatusItem.IconType.Info,
                    notification_type: NotificationType.Neutral,
                    allow_multiples: false,
                    render_overlay: OverlayModes.None.ID,
                    showWorldIcon: false);

                splitterStatusItem.resolveStringCallback = (str, data) =>
                    data is ConduitTee tee ? tee.FormatPriorityStatusText() : str;

                splitterStatusItem.resolveTooltipCallback = (str, data) =>
                    TeeStrings.Get(STRINGS.BUILDING.STATUSITEMS.CONDUIT_TEE_SPLITTER.TOOLTIP);
            }

            if (mergerStatusItem == null)
            {
                mergerStatusItem = new StatusItem(
                    id: "CONDUIT_TEE_MERGER_PRIORITY",
                    prefix: "BUILDING",
                    icon: string.Empty,
                    icon_type: StatusItem.IconType.Info,
                    notification_type: NotificationType.Neutral,
                    allow_multiples: false,
                    render_overlay: OverlayModes.None.ID,
                    showWorldIcon: false);

                mergerStatusItem.resolveStringCallback = (str, data) =>
                    data is ConduitTee tee ? tee.FormatPriorityStatusText() : str;

                mergerStatusItem.resolveTooltipCallback = (str, data) =>
                    TeeStrings.Get(STRINGS.BUILDING.STATUSITEMS.CONDUIT_TEE_MERGER.TOOLTIP);
            }
        }
    }
}
