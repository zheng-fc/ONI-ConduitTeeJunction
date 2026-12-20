using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using KMod;
using TUNING;

namespace ConduitTeeJunction
{
    public sealed class Mod : UserMod2
    {
        internal static string ModDir { get; private set; }

        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);
            ModDir = !string.IsNullOrEmpty(path)
                ? path
                : Path.GetDirectoryName(typeof(Mod).Assembly.Location);
            TeeStrings.RegisterAndLoadTranslations(ModDir);
        }
    }

    [HarmonyPatch(typeof(Localization), nameof(Localization.Initialize))]
    internal static class Patch_Localization_Initialize
    {
        private static void Postfix()
        {
            TeeStrings.RegisterAndLoadTranslations(Mod.ModDir);
        }
    }

    /// <summary>
    /// 将 4 种三通管道注册到「水管」与「通风」建造菜单（紧随液体管道桥、气体管道桥之后）。
    /// </summary>
    [HarmonyPatch(typeof(GeneratedBuildings), nameof(GeneratedBuildings.LoadGeneratedBuildings))]
    internal static class Patch_GeneratedBuildings_LoadGeneratedBuildings
    {
        private static void Prefix()
        {
            TeeStrings.RegisterAndLoadTranslations(Mod.ModDir);

            string liquidSubcat = FindSubcategory("Plumbing", LiquidConduitBridgeConfig.ID, "pipes");
            ModUtil.AddBuildingToPlanScreen(
                "Plumbing",
                LiquidSplitterTeeConfig.ID,
                liquidSubcat,
                LiquidConduitBridgeConfig.ID,
                ModUtil.BuildingOrdering.After);
            ModUtil.AddBuildingToPlanScreen(
                "Plumbing",
                LiquidMergerTeeConfig.ID,
                liquidSubcat,
                LiquidSplitterTeeConfig.ID,
                ModUtil.BuildingOrdering.After);

            string gasSubcat = FindSubcategory("HVAC", GasConduitBridgeConfig.ID, "pipes");
            ModUtil.AddBuildingToPlanScreen(
                "HVAC",
                GasSplitterTeeConfig.ID,
                gasSubcat,
                GasConduitBridgeConfig.ID,
                ModUtil.BuildingOrdering.After);
            ModUtil.AddBuildingToPlanScreen(
                "HVAC",
                GasMergerTeeConfig.ID,
                gasSubcat,
                GasSplitterTeeConfig.ID,
                ModUtil.BuildingOrdering.After);
        }

        private static string FindSubcategory(HashedString category, string referenceBuildingId, string fallback)
        {
            foreach (PlanScreen.PlanInfo info in BUILDINGS.PLANORDER)
            {
                if (info.category == category && info.buildingAndSubcategoryData != null)
                {
                    foreach (KeyValuePair<string, string> entry in info.buildingAndSubcategoryData)
                    {
                        if (entry.Key == referenceBuildingId && !string.IsNullOrEmpty(entry.Value))
                        {
                            return entry.Value;
                        }
                    }
                }
            }
            return fallback;
        }
    }

    /// <summary>
    /// 将三通管道加入基础水管（LiquidPiping）与基础通风（GasPiping）科技节点，生存模式前期即可解锁使用。
    /// </summary>
    [HarmonyPatch(typeof(Db), nameof(Db.Initialize))]
    internal static class Patch_Db_Initialize
    {
        private static void Postfix()
        {
            AddToTech("LiquidPiping", LiquidSplitterTeeConfig.ID, LiquidMergerTeeConfig.ID);
            AddToTech("GasPiping", GasSplitterTeeConfig.ID, GasMergerTeeConfig.ID);
        }

        private static void AddToTech(string techId, params string[] buildingIds)
        {
            Tech tech = Db.Get().Techs.TryGet(techId);
            if (tech == null || tech.unlockedItemIDs == null)
            {
                return;
            }

            foreach (string id in buildingIds)
            {
                if (!tech.unlockedItemIDs.Contains(id))
                {
                    tech.unlockedItemIDs.Add(id);
                }
            }
        }
    }

    /// <summary>
    /// 修复在气体/液体管道覆盖层下悬停三通管道时不显示建筑名称与悬停卡的问题：
    /// 原版 ShouldShowGasConduitOverlay / ShouldShowLiquidConduitOverlay 仅硬编码白名单 5 种组件，
    /// 此补丁针对已建成三通管道（ConduitTee）与建造中蓝图（Building.Def.PrefabID）按流体类型精准放行。
    /// </summary>
    [HarmonyPatch(typeof(SelectToolHoverTextCard), "ShouldShowSelectableInCurrentOverlay")]
    internal static class Patch_SelectToolHoverTextCard_ShouldShowSelectableInCurrentOverlay
    {
        private static void Postfix(KSelectable selectable, ref bool __result)
        {
            if (__result || selectable == null || OverlayScreen.Instance == null)
            {
                return;
            }

            HashedString mode = OverlayScreen.Instance.GetMode();
            if (mode == OverlayModes.GasConduits.ID)
            {
                if (IsConduitTeeSelectable(selectable, ConduitType.Gas))
                {
                    __result = true;
                }
            }
            else if (mode == OverlayModes.LiquidConduits.ID)
            {
                if (IsConduitTeeSelectable(selectable, ConduitType.Liquid))
                {
                    __result = true;
                }
            }
        }

        private static bool IsConduitTeeSelectable(KSelectable selectable, ConduitType expectedType)
        {
            ConduitTee tee = selectable.GetComponent<ConduitTee>();
            if (tee != null)
            {
                return tee.conduitType == expectedType;
            }

            Building building = selectable.GetComponent<Building>();
            if (building == null || building.Def == null)
            {
                return false;
            }

            string prefabId = building.Def.PrefabID;
            if (expectedType == ConduitType.Gas)
            {
                return prefabId == GasSplitterTeeConfig.ID || prefabId == GasMergerTeeConfig.ID;
            }

            if (expectedType == ConduitType.Liquid)
            {
                return prefabId == LiquidSplitterTeeConfig.ID || prefabId == LiquidMergerTeeConfig.ID;
            }

            return false;
        }
    }
}
