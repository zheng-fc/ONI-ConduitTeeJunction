# Conduit Tee Junctions（可调优先级三通管道）

![Cover](preview.png)

- **Steam 创意工坊**：https://steamcommunity.com/sharedfiles/filedetails/?id=3858594494
- **GitHub 源码仓库**：https://github.com/zheng-fc/ONI-ConduitTeeJunction

> **Powered by AI / AI 开发制作声明**：本 Mod 的代码实现、功能说明及封面图片均由 AI（人工智能）辅助设计并生成，经由人类作者审核、编译与游戏内验证。如遇任何问题或有改进建议，欢迎留言反馈。

为《缺氧》（Oxygen Not Included）新增一套极简实用的**液体与气体三通管道**，包含**一输入二输出（分流）**与**二输入一输出（合流）**两种形态，无需耗电、支持 `O` 键 360° 旋转与墙内铺设，并可通过直观的**二选一优先级**自由决定流体走向。

## 新增建筑（共 4 种）

| 建筑名称 | 形态 | 建造菜单位置 | 解锁科技 | 端口布局（默认朝向，可 `O` 键旋转） |
| :--- | :--- | :--- | :--- | :--- |
| **液体分流三通** (`LiquidSplitterTee`) | 一输入二输出 | 水管（紧随液体管道桥） | 基础水管 | 左白口输入 → 右**绿口输出** + 中**橙口输出** |
| **液体合流三通** (`LiquidMergerTee`) | 二输入一输出 | 水管（紧随液体分流三通） | 基础水管 | 左**白口输入** + 中**橙口输入** → 右绿口输出 |
| **气体分流三通** (`GasSplitterTee`) | 一输入二输出 | 通风（紧随气体管道桥） | 基础气体管道 | 左白口输入 → 右**绿口输出** + 中**橙口输出** |
| **气体合流三通** (`GasMergerTee`) | 二输入一输出 | 通风（紧随气体分流三通） | 基础气体管道 | 左**白口输入** + 中**橙口输入** → 右绿口输出 |

## 核心特性

1. **极简二选一优先级（拒绝繁琐设置）**
   选中任意三通管道后，右侧面板直接显示两个清晰的单选按钮（同时支持底部快捷切换按钮与**复制设置**）：
   - **分流三通（一输入二输出）**
     - **绿口输出优先（直通端）**（默认）：流体优先发往绿口，绿口满管或受阻时余量自动从中心橙口溢出。
     - **橙口输出优先（侧支端）**：流体优先发往中心橙口，橙口满管或受阻时余量自动从绿口溢出。
   - **合流三通（二输入一输出）**
     - **白口输入优先（直通端）**（默认）：优先抽取白口输入流体，白口无流体或不满一格时自动从中心橙口补足。
     - **橙口输入优先（侧支端）**：优先抽取中心橙口流体，橙口无流体或不满一格时自动从白口补足。
2. **紧凑占地与管道桥图层**
   - 占地 `3×1`，工作于管道桥图层，可直接跨越普通管道、铺设于实心墙体与砖块内部，无需供电与散热。
   - 完美替代复杂的「多管道桥优先溢流/优先合流」拼接结构，让水路和气路布局瞬间清爽。

## 兼容性说明
- 兼容《缺氧》本体与所有 DLC（`supportedContent: ALL`）。
- 零外部依赖，无性能开销。
- *注意：由于新增了建筑，若未来需要卸载本 Mod，请先拆除存档中已建造的三通管道。*

## 安装与编译
- **玩家安装**：将发行包解压至 `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\local\ConduitTeeJunction\`，重启游戏并在模组列表中启用即可。
- **开发者编译**：
  ```powershell
  dotnet build ConduitTeeJunction.csproj -c Release
  ```

---

## English Summary

> **Powered by AI / Code by AI**: This mod's code, documentation, and cover artwork were developed and generated with AI assistance, and reviewed/verified by the author. Feedback and bug reports are always welcome.

**Conduit Tee Junctions** adds 4 compact, power-free liquid & gas T-junction bridges (**1-in-2-out Splitters** and **2-in-1-out Mergers**) with clean two-option priority routing.

- **4 Buildings**: Liquid Splitter Tee, Liquid Merger Tee, Gas Splitter Tee, Gas Merger Tee (3×1 bridge layer, 360° rotatable, buildable inside tiles).
- **Simple 2-Option Priority** (Copy Settings supported):
  - **Splitters**: Choose **Green Output Priority** (overflow to Orange) or **Orange Output Priority** (overflow to Green).
  - **Mergers**: Choose **White Input Priority** (supplement from Orange) or **Orange Input Priority** (supplement from White).
- **Standalone**: Zero dependencies, compatible with base game and all DLCs.
