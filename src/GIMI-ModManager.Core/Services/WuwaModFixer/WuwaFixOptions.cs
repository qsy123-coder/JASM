namespace GIMI_ModManager.Core.Services.WuwaModFixer;

/// <summary>
/// 3.8.0 新增的槽位重叠策略，对应 CLI 的 <c>--slot-overlap</c>。
///
/// JASM 浮窗**不向用户暴露**这个选择：上游 GUI 会在两阶段里弹抽屉逐个 ini 选
/// 「保留新版 / 旧版后移」，普通用户不会判断；浮窗统一按「新版模组」处理
/// （<see cref="Keep"/>，即 3.8 的绯雪/Hiyuki 槽位修复）。枚举保留是为了将来需要时
/// 仍能表达 shift/skip，以及 CLI 参数映射的可测试性。
/// </summary>
public enum WuwaSlotOverlapMode
{
    Ask = 0,
    Shift = 1,
    Keep = 2,
    Skip = 3
}

/// <summary>
/// 浮窗上的修复开关，与上游 CLI 的参数一一对应。
///
/// 基础「一键修复」没有开关：它是固定执行的，只有下面这些增强项可选。
/// 「补全贴图状态」与「应用稳定纹理」在上游 UI 里互斥（都改贴图引用，同开会让规则互相打架），
/// 互斥规则在这里兜底：即使设置文件被手改成两个 true，也只会有一个生效。
/// </summary>
public sealed record WuwaFixOptions(
    bool DerivedHashes = false,
    bool StableTexture = false,
    bool Rendering33 = false,
    bool AemeathMech = false,
    int AeroFixMode = 0,
    WuwaSlotOverlapMode SlotOverlap = WuwaSlotOverlapMode.Keep)
{
    /// <summary>
    /// 归一化：Aero 模式夹到 0..2；两个互斥项同时为 true 时保留「应用稳定纹理」。
    ///
    /// 保留稳定纹理而不是补全贴图，是因为它作用面更窄、也更明确地被用户勾选；
    /// 谁先谁后不该影响结果，所以不按「最后点的那个」来定。
    /// </summary>
    public WuwaFixOptions Normalize()
    {
        var stable = StableTexture;
        var derived = DerivedHashes && !StableTexture;

        return this with
        {
            DerivedHashes = derived,
            StableTexture = stable,
            AeroFixMode = Math.Clamp(AeroFixMode, 0, 2),
            SlotOverlap = Enum.IsDefined(SlotOverlap) ? SlotOverlap : WuwaSlotOverlapMode.Keep
        };
    }

    /// <summary>
    /// 转成 CLI 参数。互斥项最多出现一个；女漂修复只在 1/2 时出现。
    /// </summary>
    public IReadOnlyList<string> ToArguments()
    {
        var normalized = Normalize();
        var arguments = new List<string>(5);

        if (normalized.DerivedHashes)
            arguments.Add("--derived-hashes");

        if (normalized.StableTexture)
            arguments.Add("--stable-texture");

        if (normalized.Rendering33)
            arguments.Add("--rendering-33");

        if (normalized.AemeathMech)
            arguments.Add("--aemeath-mech");

        if (normalized.AeroFixMode is 1 or 2)
        {
            arguments.Add("--aero-fix");
            arguments.Add(normalized.AeroFixMode.ToString());
        }

        // 3.8 槽位修复：固定按「保留新版」传给 CLI，不需要用户选择。
        arguments.Add("--slot-overlap");
        arguments.Add(normalized.SlotOverlap switch
        {
            WuwaSlotOverlapMode.Shift => "shift",
            WuwaSlotOverlapMode.Keep => "keep",
            WuwaSlotOverlapMode.Skip => "skip",
            _ => "ask"
        });

        return arguments;
    }
}