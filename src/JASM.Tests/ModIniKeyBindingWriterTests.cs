using System.Text;
using GIMI_ModManager.Core.Entities.Mods.Helpers;

namespace JASM.Tests;

/// <summary>
/// 按键胶囊回写 ini：只替换目标行的按键表达式，注释、缩进、编码与其它行必须原样保留。
/// </summary>
public class ModIniKeyBindingWriterTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "jasm-keywriter-" + Guid.NewGuid().ToString("N"));

    public ModIniKeyBindingWriterTests() => Directory.CreateDirectory(_dir);

    public void Dispose()
    {
        try { Directory.Delete(_dir, true); } catch { /* 测试清理失败不影响断言 */ }
    }

    [Fact]
    public void ReplacesOnlyTheValuePartOfKeyValueLine()
    {
        var path = WriteIni("""
            [KeySwapHat]
            ; 帽子开关
            key = VK_F7
            type = toggle
            """);

        var entry = Assert.Single(ModIniKeyBindingParser.ParseAllKeyBindings(_dir).SelectMany(g => g.Bindings));

        Assert.True(ModIniKeyBindingWriter.TryUpdateKey(entry, "VK_F8", out var error), error);

        var text = File.ReadAllText(path);
        Assert.Contains("; 帽子开关", text);
        Assert.Contains("key = VK_F8", text);
        Assert.Contains("type = toggle", text);
        Assert.DoesNotContain("VK_F7", text);
        Assert.Equal("F8", entry.KeyValue);
        Assert.Equal("VK_F8", entry.RawKeyExpression);
    }

    [Fact]
    public void ReplacesWholeModifierKeyLine()
    {
        var path = WriteIni("""
            [KeyHold]
            ; 头上
            no_ctrl no_shift VK_RIGHT
            """);

        var entry = Assert.Single(ModIniKeyBindingParser.ParseAllKeyBindings(_dir).SelectMany(g => g.Bindings));

        Assert.True(ModIniKeyBindingWriter.TryUpdateKey(entry, "VK_UP", out var error), error);

        var text = File.ReadAllText(path);
        Assert.Contains("; 头上", text);
        Assert.Contains("VK_UP", text);
        Assert.DoesNotContain("VK_RIGHT", text);
        Assert.Equal("↑", entry.KeyValue);
        Assert.True(entry.IsArrowKey);
    }

    [Fact]
    public void PreservesGb18030ChineseComments()
    {
        var path = Path.Combine(_dir, "mod.ini");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        File.WriteAllText(path, """
            [KeySwap]
            ; 中文注释不能坏
            key = VK_F1
            """, Encoding.GetEncoding("GB18030"));

        var entry = Assert.Single(ModIniKeyBindingParser.ParseAllKeyBindings(_dir).SelectMany(g => g.Bindings));

        Assert.True(ModIniKeyBindingWriter.TryUpdateKey(entry, "VK_F2", out var error), error);

        var text = File.ReadAllText(path, Encoding.GetEncoding("GB18030"));
        Assert.Contains("; 中文注释不能坏", text);
        Assert.Contains("key = VK_F2", text);
    }

    [Fact]
    public void RejectsEmptyExpression()
    {
        var path = WriteIni("""
            [KeySwap]
            key = VK_F1
            """);

        var entry = Assert.Single(ModIniKeyBindingParser.ParseAllKeyBindings(_dir).SelectMany(g => g.Bindings));

        Assert.False(ModIniKeyBindingWriter.TryUpdateKey(entry, "  ", out var error));
        Assert.False(string.IsNullOrWhiteSpace(error));
        Assert.Contains("key = VK_F1", File.ReadAllText(path));
    }

    private string WriteIni(string content)
    {
        var path = Path.Combine(_dir, "mod.ini");
        File.WriteAllText(path, content);
        return path;
    }
}
