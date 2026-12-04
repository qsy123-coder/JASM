using GIMI_ModManager.Core.Services.WuwaModFixer;
using Serilog;

namespace GIMI_ModManager.WinUI.Services.Overlay;

/// <summary>引擎就绪检查的结果。失败时 <see cref="Error"/> 是能直接展示给用户的一句话。</summary>
public sealed record WuwaModFixerReadyResult(
    bool IsReady,
    string? Error,
    WuwaConfigInfo? Config,
    string? CliPath,
    string? ConfigPath);

/// <summary>
/// 修复引擎的门面：释放资源、读配置、执行单个 Mod。
///
/// 界面只跟这一层打交道，不直接碰进程/资源；CLI 被杀软删除后由这里强制重放一次。
/// </summary>
internal sealed class WuwaModFixerEngine
{
    private readonly WuwaModFixerProvisioner _provisioner;
    private readonly WuwaModFixerConfigService _configService;
    private readonly WuwaModCliRunner _runner;
    private readonly ILogger _logger;

    public WuwaModFixerEngine(
        WuwaModFixerProvisioner provisioner,
        WuwaModFixerConfigService configService,
        WuwaModCliRunner runner,
        ILogger logger)
    {
        _provisioner = provisioner;
        _configService = configService;
        _runner = runner;
        _logger = logger.ForContext<WuwaModFixerEngine>();
    }

    /// <summary>
    /// 确保 CLI 与配置都可用，并返回当前配置摘要。
    /// <paramref name="forceProvision"/> 用于「刚执行失败、怀疑 CLI 被删/损坏」后的重试。
    /// </summary>
    public async Task<WuwaModFixerReadyResult> EnsureReadyAsync(
        bool forceProvision = false,
        CancellationToken cancellationToken = default)
    {
        var cliPath = await _provisioner.EnsureCliAsync(forceProvision, cancellationToken);
        if (cliPath is null)
        {
            const string error = "修复引擎不可用：未找到内置 CLI。请运行 Build/FetchWuwaModFixer.py 后重启 JASM。";
            _logger.Warning("[修复引擎] {Error}", error);
            return new WuwaModFixerReadyResult(false, error, null, null, null);
        }

        var configPath = await _provisioner.EnsureConfigAsync(cancellationToken);
        if (configPath is null)
        {
            const string error = "修复配置不可用：内置配置缺失或无效。";
            _logger.Warning("[修复引擎] {Error}", error);
            return new WuwaModFixerReadyResult(false, error, null, cliPath, null);
        }

        var config = await _configService.ReadLocalAsync(configPath, cancellationToken);
        if (config is null)
        {
            const string error = "修复配置校验未通过，请更新配置或检查内置版本。";
            _logger.Warning("[修复引擎] {Error}", error);
            return new WuwaModFixerReadyResult(false, error, null, cliPath, configPath);
        }

        return new WuwaModFixerReadyResult(true, null, config, cliPath, configPath);
    }

    public Task<WuwaConfigInfo?> ReadConfigInfoAsync(CancellationToken cancellationToken = default) =>
        _configService.ReadLocalAsync(WuwaModFixerProvisioner.ConfigPath, cancellationToken);

    public Task<bool> CheckForConfigUpdateAsync(CancellationToken cancellationToken = default) =>
        _configService.CheckForUpdateAsync(WuwaModFixerProvisioner.ConfigPath, cancellationToken);

    public Task<WuwaConfigInfo> UpdateConfigAsync(CancellationToken cancellationToken = default) =>
        _configService.UpdateAsync(WuwaModFixerProvisioner.ConfigPath, cancellationToken);

    /// <summary>
    /// 执行一个 Mod。CLI/配置缺失直接抛异常，由会话层决定是否重放后重试；
    /// 其余失败（非零退出、超时）以结果对象返回，不抛。
    /// </summary>
    public async Task<WuwaModCliRunResult> RunModAsync(
        WuwaFixTarget target,
        WuwaFixOptions options,
        IProgress<WuwaModCliEvent>? progress,
        CancellationToken cancellationToken = default)
    {
        var result = await _runner.RunAsync(
            WuwaModFixerProvisioner.CliPath,
            WuwaModFixerProvisioner.ConfigPath,
            target.ModPath,
            options,
            progress,
            cancellationToken).ConfigureAwait(false);

        // 3.8 槽位修复是两阶段的：第一阶段只记录歧义（mixed_epoch_conflict），
        // 必须在同一 session 上再跑一次 --resolve-session 才会真正改 ini。
        // 上游 GUI 用抽屉让用户选「保持/更新」；JASM 统一按「更新」处理 ——
        // 有 mixed conflict 说明 mod 仍是旧布局，整体后移才是能修好的那一侧。
        var finish = result.FinishEvent;
        if (finish is
            {
                Success: true,
                SessionTs: { Length: > 0 } sessionTs,
                AmbiguousItemIds: { Count: > 0 } itemIds
            })
        {
            progress?.Report(new WuwaModCliEvent(
                WuwaModCliEventKind.Log,
                Message: $"槽位重叠：按旧布局整体后移 {itemIds.Count} 个组件…"));

            var resolve = await _runner.ResolveSessionAsync(
                WuwaModFixerProvisioner.CliPath,
                WuwaModFixerProvisioner.ConfigPath,
                sessionTs,
                itemIds,
                progress,
                cancellationToken).ConfigureAwait(false);

            if (resolve.FinishEvent is { Success: true } resolved)
            {
                var message = resolved.Message ?? "槽位重叠已按旧布局整体后移";
                _logger.Information("[修复引擎] {Message}（session={Session}）", message, sessionTs);
                return result with { FinishEvent = finish with { Message = message } };
            }

            _logger.Warning("[修复引擎] 槽位第二阶段失败：{Error}",
                resolve.FinishEvent?.Message ?? resolve.StandardErrorTail);
            progress?.Report(new WuwaModCliEvent(
                WuwaModCliEventKind.Log,
                Message: "槽位第二阶段失败：" + (resolve.FinishEvent?.Message ?? "未知错误")));
        }

        return result;
    }
}