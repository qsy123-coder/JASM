using GIMI_ModManager.Core.Entities.Mods.InGameMenu;

namespace GIMI_ModManager.Core.Entities.Mods.Helpers;

/// <summary>
/// 把录制到的按键写回 mod 的 ini。
///
/// 只改**目标行**，其余字节（注释、缩进、换行风格、编码/BOM）原样保留：
///   - <c>key = VK_F7</c> 行：只替换等号后的表达式；
///   - <c>[Key*]</c> 段落里的独立按键行（如 <c>no_ctrl no_shift VK_RIGHT</c>）：整行替换。
/// 写文件走 <see cref="IniFileText.WriteAllTextPreservingEncoding"/>，中文注释不会乱码。
/// </summary>
public static class ModIniKeyBindingWriter
{
    public static bool TryUpdateKey(ModIniKeyBindingEntry entry, string newExpression, out string? error)
    {
        error = null;

        var expression = newExpression?.Trim() ?? string.Empty;
        if (expression.Length == 0)
        {
            error = "按键为空";
            return false;
        }

        if (string.IsNullOrWhiteSpace(entry.IniFilePath) || !File.Exists(entry.IniFilePath))
        {
            error = "找不到所属 ini 文件";
            return false;
        }

        if (entry.LineIndex < 0)
        {
            error = "该按键没有记录行号（可能来自纯文本解析）";
            return false;
        }

        try
        {
            var text = IniFileText.ReadAllText(entry.IniFilePath);
            var newLine = text.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
            var lines = text.Split('\n').Select(line => line.TrimEnd('\r')).ToList();

            if (entry.LineIndex >= lines.Count)
            {
                error = "ini 行号越界（文件可能已被外部修改）";
                return false;
            }

            var originalLine = lines[entry.LineIndex];

            if (entry.IsKeyValueLine)
            {
                var equalsIndex = originalLine.IndexOf('=');
                if (equalsIndex < 0)
                {
                    error = "目标行不再是 key = value 格式";
                    return false;
                }

                var prefix = originalLine[..(equalsIndex + 1)];
                var valuePart = originalLine[(equalsIndex + 1)..];
                var leading = valuePart[..(valuePart.Length - valuePart.TrimStart().Length)];
                var trailing = valuePart[valuePart.TrimEnd().Length..];
                lines[entry.LineIndex] = prefix + leading + expression + trailing;
            }
            else
            {
                var leading = originalLine[..(originalLine.Length - originalLine.TrimStart().Length)];
                var trailing = originalLine[originalLine.TrimEnd().Length..];
                lines[entry.LineIndex] = leading + expression + trailing;
            }

            IniFileText.WriteAllTextPreservingEncoding(entry.IniFilePath, string.Join(newLine, lines));
            UpdateEntry(entry, expression);
            return true;
        }
        catch (Exception e)
        {
            error = e.Message;
            return false;
        }
    }

    private static void UpdateEntry(ModIniKeyBindingEntry entry, string expression)
    {
        var parsed = ModIniKeyBindingParser.ParseKeyActionLine(expression);

        entry.RawKeyExpression = expression;
        entry.KeyValue = parsed?.KeyDisplay ?? ModIniKeyBindingParser.FriendlyKeyName(expression);
        entry.IsArrowKey = parsed?.IsArrow ?? ModIniKeyBindingParser.IsArrowKeyValue(expression);
        entry.KeyCode = parsed?.KeyCode;
        entry.ModifierKeyCodes = parsed?.ModifierKeyCodes ?? [];
    }
}
