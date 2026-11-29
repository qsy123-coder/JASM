using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using GIMI_ModManager.Core.Helpers;
using Serilog;

namespace GIMI_ModManager.Core.Entities.Mods.Helpers;

/// <summary>
/// 扫描 mod 文件夹中所有 .ini 文件，提取按键绑定。
/// 支持两种 3Dmigoto 格式：
///   1. [KeyXxx] 段落：下一行是 modifier+key 格式（如 no_ctrl no_shift VK_RIGHT）
///   2. 普通段落中的 key = value 格式
/// </summary>
public static class ModIniKeyBindingParser
{
    private static readonly ILogger _logger = Log.ForContext(typeof(ModIniKeyBindingParser));

    public static List<ModIniKeyBindingGroup> ParseAllKeyBindings(string modFolderPath)
    {
        var result = new List<ModIniKeyBindingGroup>();

        if (!Directory.Exists(modFolderPath))
            return result;

        var iniFiles = Directory.GetFiles(modFolderPath, "*.ini", SearchOption.AllDirectories);
        _logger.Information("[KeyBindingParser] 扫描 {Path}, 找到 {Count} 个 ini 文件",
            modFolderPath, iniFiles.Length);

        foreach (var iniFilePath in iniFiles)
        {
            _logger.Information("[KeyBindingParser] 解析: {File}", iniFilePath);
            var bindings = ParseKeyBindingsFromFile(iniFilePath);
            foreach (var binding in bindings)
                binding.IniFilePath = iniFilePath;
            _logger.Information("[KeyBindingParser]   → 找到 {Count} 条绑定", bindings.Count);

            foreach (var b in bindings)
            {
                _logger.Information("[KeyBindingParser]     [{Section}] KeyValue='{Key}' IsArrow={Arrow} Action='{Action}' Desc='{Desc}'",
                    b.SectionName, b.KeyValue, b.IsArrowKey, b.ActionLabel, b.Description);
            }

            if (bindings.Count == 0)
                continue;

            var relativePath = Path.GetRelativePath(modFolderPath, iniFilePath);

            result.Add(new ModIniKeyBindingGroup
            {
                IniFileRelativePath = relativePath,
                IniFileFullPath = Path.Combine(modFolderPath, relativePath),
                Bindings = bindings
            });
        }

        return result;
    }

    /// <summary>
    /// 解析 ini 文本里的按键绑定。测试入口：不碰文件系统
    /// （<see cref="ParseKeyBindingsFromFile"/> 只负责把行读出来）。
    /// </summary>
    public static List<ModIniKeyBindingEntry> ParseKeyBindingsFromText(string iniContent)
    {
        if (string.IsNullOrEmpty(iniContent))
            return [];

        // 同时吃 \r\n 与 \n，让调用方不必关心换行风格
        var lines = iniContent.Split('\n').Select(line => line.TrimEnd('\r')).ToArray();

        return ParseKeyBindings(lines);
    }

    private static List<ModIniKeyBindingEntry> ParseKeyBindingsFromFile(string iniFilePath)
        => ParseKeyBindings(File.ReadAllLines(iniFilePath));

    private static List<ModIniKeyBindingEntry> ParseKeyBindings(string[] lines)
    {
        var bindings = new List<ModIniKeyBindingEntry>();
        string? currentSection = null;
        string? lastComment = null;

        for (int i = 0; i < lines.Length; i++)
        {
            var trimmed = lines[i].Trim();

            // 空行：清注释
            if (string.IsNullOrWhiteSpace(trimmed))
            {
                lastComment = null;
                continue;
            }

            // 注释行：缓存
            if (trimmed.StartsWith(';'))
            {
                lastComment = CleanComment(trimmed);
                continue;
            }

            // 段落头
            if (IniConfigHelpers.IsSection(trimmed))
            {
                currentSection = trimmed;
                continue;
            }

            // 在段落内检测按键绑定
            if (currentSection is not null)
            {
                // 跳过 condition / type / $swapvar 等非按键行
                if (IniConfigHelpers.IsIniKey(trimmed, "condition")
                    || IniConfigHelpers.IsIniKey(trimmed, "type")
                    || IniConfigHelpers.IsIniKey(trimmed, "$swapvar")
                    || IniConfigHelpers.IsIniKey(trimmed, "back")
                    || IniConfigHelpers.IsIniKey(trimmed, "run"))
                    continue;

                // 格式1: key = value（value 本身可能含 modifier+key，如 "NO_CTRL NO_ALT VK_UP"）
                if (IniConfigHelpers.IsIniKey(trimmed, "key"))
                {
                    var value = IniConfigHelpers.GetIniValue(trimmed);
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        // 尝试用 modifier+key 格式解析 value
                        var parsed = ParseKeyActionLine(value);
                        bindings.Add(new ModIniKeyBindingEntry
                        {
                            SectionName = currentSection,
                            KeyValue = parsed?.KeyDisplay ?? FriendlyKeyName(value),
                            RawKeyExpression = value.Trim(),
                            LineIndex = i,
                            IsKeyValueLine = true,
                            RawLine = trimmed,
                            ActionLabel = IsKeyActionSection(currentSection)
                                ? SectionToAction(currentSection) : currentSection,
                            Description = lastComment ?? "",
                            IsArrowKey = parsed?.IsArrow ?? IsArrowKeyValue(value),
                            KeyCode = parsed?.KeyCode,
                            ModifierKeyCodes = parsed?.ModifierKeyCodes ?? []
                        });
                        lastComment = null;
                    }
                    continue;
                }

                // 格式2: 对于 [Key*] 段落，也检测 modifier+key 格式行
                //         如 "no_ctrl no_shift VK_RIGHT"、"ctrl shift H"
                if (IsKeyActionSection(currentSection) && IsModifierKeyLine(trimmed))
                {
                    var parsed = ParseKeyActionLine(trimmed);
                    if (parsed is not null)
                    {
                        bindings.Add(new ModIniKeyBindingEntry
                        {
                            SectionName = currentSection,
                            KeyValue = parsed.Value.KeyDisplay,
                            RawKeyExpression = trimmed,
                            LineIndex = i,
                            IsKeyValueLine = false,
                            RawLine = trimmed,
                            ActionLabel = SectionToAction(currentSection),
                            Description = lastComment ?? "",
                            IsArrowKey = parsed.Value.IsArrow,
                            KeyCode = parsed.Value.KeyCode,
                            ModifierKeyCodes = parsed.Value.ModifierKeyCodes
                        });
                        lastComment = null;
                    }
                }
            }
        }

        return bindings;
    }

    // ── [KeyXxx] 段落解析 ──────────────────────────────

    /// <summary>
    /// 检测一行是否是 modifier+key 格式的按键定义行。
    /// 如 "no_ctrl no_shift VK_RIGHT"、"ctrl shift H"、"no_ctrl no_shift VK_LBUTTON"
    /// 排除条件行如 "condition = $object_detected"
    /// </summary>
    private static bool IsModifierKeyLine(string line)
    {
        if (line.Contains('=')) return false; // 不是 key=value 格式
        if (line.StartsWith(';')) return false;

        var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return false;

        // 至少包含一个 VK_ 键名，或 modifier 词 + 单字母/数字键
        bool hasVk = false;
        bool hasModifier = false;
        bool hasKeyChar = false;

        foreach (var part in parts)
        {
            var upper = part.ToUpperInvariant();
            if (upper.StartsWith("VK_")) { hasVk = true; continue; }
            if (upper is "CTRL" or "SHIFT" or "ALT"
                or "NO_CTRL" or "NO_SHIFT" or "NO_ALT") { hasModifier = true; continue; }
            // 可能是普通键名（单字母或数字）
            if (part.Length <= 3) hasKeyChar = true;
        }

        return hasVk || (hasModifier && hasKeyChar);
    }

    /// <summary>是否是按键动作段落：[KeyHold], [KeyHoldShape], [KeyClickedSlot], [KeyToggle] 等</summary>
    private static bool IsKeyActionSection(string section)
    {
        // 去掉方括号后检查是否以 Key 开头
        var name = section.Trim('[', ']');
        return name.StartsWith("Key", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// modifier+key 行的结构化解析结果。
    /// <paramref name="ModifierKeyCodes"/> 只包含 ini 里**显式列出**的 ctrl / shift / alt；
    /// <c>no_ctrl</c> / <c>no_shift</c> / <c>no_alt</c> 是「禁止条件」语义，不会进这个列表。
    /// </summary>
    internal readonly record struct ParsedKeyAction(
        string KeyDisplay,
        bool IsArrow,
        ushort? KeyCode,
        IReadOnlyList<ushort> ModifierKeyCodes);

    /// <summary>
    /// 解析 modifier+key 行，如：
    ///   "no_ctrl no_shift VK_RIGHT"   → KeyDisplay="→", IsArrow=true, KeyCode=0x27, mods=[]
    ///   "ctrl shift H"                → KeyDisplay="Ctrl+Shift+H", KeyCode=0x48, mods=[0x11,0x10]
    ///   "no_ctrl no_shift VK_LBUTTON" → KeyDisplay="鼠标左键", KeyCode=null（鼠标键不合成发送）
    /// 整行只有修饰键（如 "ctrl"）时返回 null，显示回退交给调用方。
    /// </summary>
    internal static ParsedKeyAction? ParseKeyActionLine(string line)
    {
        var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return null;

        var activeModifiers = new List<VirtualKeyDefinition>();
        string? keyName = null;
        var skippedMods = new List<string>();

        foreach (var part in parts)
        {
            var lower = part.ToLowerInvariant();

            // 否定修饰符表示「仅当这些键没有按下时才触发」，不是要按下的键 —— 只记日志
            if (lower is "no_ctrl" or "no_shift" or "no_alt")
            {
                skippedMods.Add(part);
                continue;
            }

            if (VirtualKeyMap.TryResolveModifier(lower, out var modifier))
                activeModifiers.Add(modifier);
            else
                keyName = part;
        }

        if (keyName is null)
        {
            _logger.Warning("[KeyBindingParser]     无法识别的按键行: '{Line}' (parts={Parts})",
                line, string.Join(", ", parts));
            return null;
        }

        var key = VirtualKeyMap.Resolve(keyName);
        var modPrefix = activeModifiers.Count > 0
            ? string.Join("+", activeModifiers.Select(m => m.Display)) + "+"
            : "";

        var result = modPrefix + key.Display;
        var modifierKeyCodes = activeModifiers.Select(m => m.VirtualKeyCode!.Value).ToArray();

        _logger.Information(
            "[KeyBindingParser]     RAW='{Line}' → parts={Parts} | mods={Mods} | key='{Key}' → friendly='{Result}' "
            + "isArrow={Arrow} vk={Vk} modVks={ModVks}",
            line, string.Join(",", parts), string.Join(",", skippedMods), keyName, result, key.IsArrow,
            key.VirtualKeyCode, string.Join(",", modifierKeyCodes));

        return new ParsedKeyAction(result, key.IsArrow, key.VirtualKeyCode, modifierKeyCodes);
    }

    // ── 辅助方法 ────────────────────────────────────────

    /// <summary>段落类型 → 中文动作说明</summary>
    private static string SectionToAction(string section)
    {
        var name = section.Trim('[', ']');
        return name switch
        {
            "KeyHold" => "长按",
            "KeyHoldShape" => "长按切换",
            "KeyClickedSlot" => "点击切换",
            "KeyToggle" => "开/关",
            "KeySwap" => "切换",
            "KeySwitch" => "切换",
            "KeyCycle" => "循环",
            _ when name.StartsWith("KeySwap") => "切换",
            _ when name.StartsWith("KeyHold") => "长按",
            _ when name.StartsWith("KeyToggle") => "开/关",
            _ when name.StartsWith("Key") => "按键",
            _ => name
        };
    }

    internal static string FriendlyKeyName(string keyValue)
        => VirtualKeyMap.Resolve(keyValue).Display;

    /// <summary>判断 key = value 中的值是否代表方向键</summary>
    internal static bool IsArrowKeyValue(string keyValue)
    {
        var k = keyValue.Trim().ToUpperInvariant();
        return k is "↑" or "↓" or "←" or "→"
            or "VK_UP" or "VK_DOWN" or "VK_LEFT" or "VK_RIGHT"
            or "UP" or "DOWN" or "LEFT" or "RIGHT";
    }

    private static string CleanComment(string line)
    {
        return line.TrimStart(';').Trim().TrimStart(';', ' ').TrimEnd();
    }
}

public class ModIniKeyBindingGroup : INotifyPropertyChanged
{
    public string IniFileRelativePath { get; set; } = string.Empty;

    /// <summary>仅保留最后两层路径，用作 UI 小标题（如 "ModFolder/file.ini"）</summary>
    public string ShortPath
    {
        get
        {
            if (string.IsNullOrWhiteSpace(IniFileRelativePath))
                return string.Empty;

            var segments = IniFileRelativePath
                .Replace('\\', '/')
                .Split('/', StringSplitOptions.RemoveEmptyEntries);

            return segments.Length <= 2
                ? IniFileRelativePath
                : string.Join("/", segments[^2..]);
        }
    }

    private bool _isExpanded = true;
    public bool IsExpanded
    {
        get => _isExpanded;
        set
        {
            _isExpanded = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsExpandedGlyph));
        }
    }

    /// <summary>折叠/展开箭头图标</summary>
    public string IsExpandedGlyph => _isExpanded ? "" : "";

    /// <summary>切换折叠状态（x:Bind 绑定到 Click 事件）</summary>
    public void ToggleExpanded() => IsExpanded = !IsExpanded;

    /// <summary>ini 文件完整绝对路径（用于打开文件）</summary>
    public string IniFileFullPath { get; set; } = string.Empty;

    /// <summary>用默认编辑器打开 ini 文件</summary>
    public void OpenIniFile()
    {
        if (!string.IsNullOrWhiteSpace(IniFileFullPath) && File.Exists(IniFileFullPath))
            Process.Start(new ProcessStartInfo
            {
                FileName = IniFileFullPath,
                UseShellExecute = true
            });
    }

    public List<ModIniKeyBindingEntry> Bindings { get; set; } = [];

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public class ModIniKeyBindingEntry : INotifyPropertyChanged
{
    /// <summary>原始段落名，如 "[KeyHold]"</summary>
    public string SectionName { get; set; } = string.Empty;

    /// <summary>友好的按键显示，如 "Ctrl+Shift+H"、"→"、"🖱 左键"</summary>
    public string KeyValue
    {
        get => _keyValue;
        set
        {
            if (_keyValue == value) return;
            _keyValue = value;
            OnPropertyChanged();
        }
    }

    private string _keyValue = string.Empty;

    /// <summary>
    /// 可直接回写 ini 的按键表达式：
    /// <c>key = VK_F7</c> 行取等号后的 <c>VK_F7</c>；<c>[Key*]</c> 段落取整行
    /// （如 <c>no_ctrl no_shift VK_RIGHT</c>）。按键胶囊的 RawKey 绑这个值。
    /// </summary>
    public string RawKeyExpression
    {
        get => _rawKeyExpression;
        set
        {
            if (_rawKeyExpression == value) return;
            _rawKeyExpression = value;
            OnPropertyChanged();
        }
    }

    private string _rawKeyExpression = string.Empty;

    /// <summary>所属 ini 文件的绝对路径（由 <see cref="ModIniKeyBindingParser.ParseAllKeyBindings"/> 回填）。</summary>
    public string IniFilePath { get; set; } = string.Empty;

    /// <summary>在 ini 文件中的 0 基行号。</summary>
    public int LineIndex { get; set; } = -1;

    /// <summary>true = <c>key = ...</c> 行；false = <c>[Key*]</c> 段落里的独立按键行。</summary>
    public bool IsKeyValueLine { get; set; }

    /// <summary>原始 ini 行（调试用），如 "no_ctrl no_shift VK_RIGHT"</summary>
    public string RawLine { get; set; } = string.Empty;

    /// <summary>动作说明，如 "长按"、"点击切换"、"开/关"</summary>
    public string ActionLabel { get; set; } = string.Empty;

    /// <summary>描述文本（从注释提取），如 "切换头发"</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// UI 显示的标签：段名去掉方括号与 "Key" 前缀后翻译成中文，
    /// 如 "[KeySwapTextures]" → "切换贴图"、"[KeyShoes]" → "鞋子"、"[Keyxiezi]" → "鞋子"。
    /// 词表里没有的段名原样返回（详见 <see cref="KeyBindingLabelLocalizer"/>）。
    /// 原始段名保存在 <see cref="SectionName"/>，调试面板照旧用它，不受翻译影响。
    /// </summary>
    public string DisplayLabel => KeyBindingLabelLocalizer.LocalizeSectionName(SectionName);

    /// <summary>是否为方向键（UI 层用图标而非文字显示）</summary>
    public bool IsArrowKey
    {
        get => _isArrowKey;
        set
        {
            if (_isArrowKey == value) return;
            _isArrowKey = value;
            OnPropertyChanged();
        }
    }

    private bool _isArrowKey;

    /// <summary>
    /// 主键的 Windows 虚拟键码。为 <c>null</c> 表示该条目**无法**合成发送：
    /// 鼠标键（VK_LBUTTON / RBUTTON / MBUTTON）、词表里没有的键名（如 <c>key = $swapvar</c>）。
    /// </summary>
    public ushort? KeyCode
    {
        get => _keyCode;
        set
        {
            if (_keyCode == value) return;
            _keyCode = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CanSendKey));
        }
    }

    private ushort? _keyCode;

    /// <summary>
    /// 发送前需要按住的修饰键虚拟键码（Ctrl=0x11 / Shift=0x10 / Alt=0x12），按 ini 里出现的顺序。
    /// <c>no_ctrl</c> / <c>no_shift</c> / <c>no_alt</c> 是「禁止条件」语义，**不会**出现在这里。
    /// </summary>
    public IReadOnlyList<ushort> ModifierKeyCodes { get; set; } = [];

    /// <summary>true = 可以合成发送（键盘键且解析出了虚拟键码）。UI 直接拿它做 IsEnabled。</summary>
    public bool CanSendKey => KeyCode.HasValue;

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}