using TUNING;
using UnityEngine;

namespace ConduitTeeJunction
{
    public abstract class BaseConduitTeeConfig : IBuildingConfig
    {
        protected abstract string BuildingId { get; }
        protected abstract string AnimName { get; }
        protected abstract ConduitType ConduitKind { get; }
        protected abstract TeeMode JunctionMode { get; }

        private ConduitPortInfo SecondaryPortInfo => new ConduitPortInfo(ConduitKind, new CellOffset(0, 0));

        public override BuildingDef CreateBuildingDef()
        {
            float[] constructionMass = BUILDINGS.CONSTRUCTION_MASS_KG.TIER1; // 50 kg
            string[] constructionMaterials = MATERIALS.RAW_MINERALS;

            BuildingDef def = BuildingTemplates.CreateBuildingDef(
                id: BuildingId,
                width: 3,
                height: 1,
                anim: AnimName,
                hitpoints: 10,
                construction_time: 10f,
                construction_mass: constructionMass,
                construction_materials: constructionMaterials,
                melting_point: 1600f,
                build_location_rule: BuildLocationRule.Conduit,
                decor: BUILDINGS.DECOR.NONE,
                noise: NOISE_POLLUTION.NONE);

            bool isLiquid = ConduitKind == ConduitType.Liquid;

            def.ObjectLayer = isLiquid
                ? ObjectLayer.LiquidConduitConnection
                : ObjectLayer.GasConduitConnection;

            def.SceneLayer = isLiquid
                ? Grid.SceneLayer.LiquidConduitBridges
                : Grid.SceneLayer.GasConduitBridges;

            def.InputConduitType = ConduitKind;
            def.OutputConduitType = ConduitKind;
            def.Floodable = false;
            def.Entombable = false;
            def.Overheatable = false;
            def.ViewMode = isLiquid
                ? OverlayModes.LiquidConduits.ID
                : OverlayModes.GasConduits.ID;

            def.AudioCategory = "Metal";
            def.AudioSize = "small";
            def.BaseTimeUntilRepair = -1f;
            def.PermittedRotations = PermittedRotations.R360;
            def.UtilityInputOffset = new CellOffset(-1, 0);
            def.UtilityOutputOffset = new CellOffset(1, 0);

            GeneratedBuildings.RegisterWithOverlay(
                isLiquid ? OverlayScreen.LiquidVentIDs : OverlayScreen.GasVentIDs,
                BuildingId);

            return def;
        }

        private void AttachSecondaryPort(GameObject go)
        {
            if (JunctionMode == TeeMode.Splitter)
            {
                ConduitSecondaryOutput secOut = go.AddOrGet<ConduitSecondaryOutput>();
                secOut.portInfo = SecondaryPortInfo;
            }
            else
            {
                ConduitSecondaryInput secIn = go.AddOrGet<ConduitSecondaryInput>();
                secIn.portInfo = SecondaryPortInfo;
            }
        }

        public override void DoPostConfigurePreview(BuildingDef def, GameObject go)
        {
            base.DoPostConfigurePreview(def, go);
            AttachSecondaryPort(go);
        }

        public override void DoPostConfigureUnderConstruction(GameObject go)
        {
            base.DoPostConfigureUnderConstruction(go);
            AttachSecondaryPort(go);
        }

        public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
        {
            GeneratedBuildings.MakeBuildingAlwaysOperational(go);
            BuildingConfigManager.Instance.IgnoreDefaultKComponent(typeof(RequiresFoundation), prefab_tag);

            AttachSecondaryPort(go);

            ConduitTee tee = go.AddOrGet<ConduitTee>();
            tee.conduitType = ConduitKind;
            tee.mode = JunctionMode;
            tee.secondaryPortOffset = new CellOffset(0, 0);

            CopyBuildingSettings copy = go.AddOrGet<CopyBuildingSettings>();
            copy.copyGroupTag = JunctionMode == TeeMode.Splitter
                ? new Tag("ConduitTeeSplitter")
                : new Tag("ConduitTeeMerger");
        }

        public override void DoPostConfigureComplete(GameObject go)
        {
            Object.DestroyImmediate(go.GetComponent<RequireInputs>());
            Object.DestroyImmediate(go.GetComponent<ConduitConsumer>());
            Object.DestroyImmediate(go.GetComponent<ConduitDispenser>());
        }
    }

    /// <summary>
    /// 液体分流三通（一输入二输出）
    /// </summary>
    public sealed class LiquidSplitterTeeConfig : BaseConduitTeeConfig
    {
        public const string ID = "LiquidSplitterTee";
        protected override string BuildingId => ID;
        protected override string AnimName => "utilityliquidbridge_kanim";
        protected override ConduitType ConduitKind => ConduitType.Liquid;
        protected override TeeMode JunctionMode => TeeMode.Splitter;
    }

    /// <summary>
    /// 液体合流三通（二输入一输出）
    /// </summary>
    public sealed class LiquidMergerTeeConfig : BaseConduitTeeConfig
    {
        public const string ID = "LiquidMergerTee";
        protected override string BuildingId => ID;
        protected override string AnimName => "utilityliquidbridge_kanim";
        protected override ConduitType ConduitKind => ConduitType.Liquid;
        protected override TeeMode JunctionMode => TeeMode.Merger;
    }

    /// <summary>
    /// 气体分流三通（一输入二输出）
    /// </summary>
    public sealed class GasSplitterTeeConfig : BaseConduitTeeConfig
    {
        public const string ID = "GasSplitterTee";
        protected override string BuildingId => ID;
        protected override string AnimName => "utilitygasbridge_kanim";
        protected override ConduitType ConduitKind => ConduitType.Gas;
        protected override TeeMode JunctionMode => TeeMode.Splitter;
    }

    /// <summary>
    /// 气体合流三通（二输入一输出）
    /// </summary>
    public sealed class GasMergerTeeConfig : BaseConduitTeeConfig
    {
        public const string ID = "GasMergerTee";
        protected override string BuildingId => ID;
        protected override string AnimName => "utilitygasbridge_kanim";
        protected override ConduitType ConduitKind => ConduitType.Gas;
        protected override TeeMode JunctionMode => TeeMode.Merger;
    }
}
