namespace GIMI_ModManager.Core.Services.WuwaModFixer;

/// <summary>
/// 3.8.0 新增的槽位重叠策略，对应 CLI 的 <c>--slot-overlap</c>。
///
/// JASM 浮窗**不向用户暴露**这个选择：上游 GUI 会在两阶段里弹抽屉逐个 ini 选
/// 「保持（新布局）/ 更新（旧布局后移）」，普通用户不会判断。
/// 出现 `mixed_epoch_conflict` 说明 mod 的槽位仍是旧布局 —— 统一按
/// <see cref="Shift"/>（等价 GUI 的「更新」）整体后移。已是新布局的 mod 不会产生
/// 歧义、不会走到这一步，因此不会被误移。枚举保留是为了将来需要时仍能表达
/// keep/skip，以及 CLI 参数映射的可测试性。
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
    WuwaSlotOverlapMode SlotOverlap = WuwaSlotOverlapMode.Shift)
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
            SlotOverlap = Enum.IsDefined(SlotOverlap) ? SlotOverlap : WuwaSlotOverlapMode.Shift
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