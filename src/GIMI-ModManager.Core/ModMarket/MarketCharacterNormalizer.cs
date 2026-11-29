namespace GIMI_ModManager.Core.ModMarket;

/// <summary>
/// 市场 <c>character</c> 列的归一化器。
///
/// 线上的值并不干净：同一个角色有多种写法（路赫斯 / 陆赫斯），也有把「分类描述」当角色名
/// 的整句（反虚化，ui界面，场景…）。不做归一化就会出现两个后果：
///   ① 侧栏多出一行重复分类；② 点「UI / 杂项」时那些别名行搜不出来。
/// 计数、线上查询、离线快照查询三条路径都必须先过这里，否则三条路径会给出不同的口径。
/// </summary>
public static class MarketCharacterNormalizer
{
    /// <summary>别名 → 规范键。只收「必须合并成同一分类」的条目。</summary>
    private static readonly Dictionary<string, string> AliasToCanonical = new(StringComparer.Ordinal)
    {
        // 同一个角色（Luuk）的多种写法。线上规范名沿用网页端 registry 的「路赫斯」；
        // 其余写法（历史上传脚本写「陆赫斯」、官方抽卡名带 U+00B7、本地显示名带 U+2022）都并过来。
        ["陆赫斯"] = "路赫斯",
        ["陆·赫斯"] = "路赫斯",
        ["陆•赫斯"] = "路赫斯",
        ["陆・赫斯"] = "路赫斯",
        ["陆 赫斯"] = "路赫斯",
        ["陆 • 赫斯"] = "路赫斯",

        // 整句分类描述，本质是 UI/场景/特效合集。
        ["反虚化，ui界面，场景，葫芦，特效等"] = MarketCategoryKeys.Ui,

        // 怪物没有独立分类，归到杂项。
        ["怪物"] = MarketCategoryKeys.OtherMisc
    };

    /// <summary>规范键 → 线上所有原始写法（含规范键自身）。查询时要按这一组做 OR。</summary>
    private static readonly Dictionary<string, IReadOnlyList<string>> CanonicalToAliases = BuildReverseMap();

    private static Dictionary<string, IReadOnlyList<string>> BuildReverseMap()
    {
        var map = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var (alias, canonical) in AliasToCanonical)
        {
            if (!map.TryGetValue(canonical, out var list))
                map[canonical] = list = [];
            if (!list.Contains(alias, StringComparer.Ordinal))
                list.Add(alias);
        }

        return map.ToDictionary(
            pair => pair.Key,
            pair =>
            {
                var all = new List<string> { pair.Key };
                all.AddRange(pair.Value.Where(a => !string.Equals(a, pair.Key, StringComparison.Ordinal)));
                return (IReadOnlyList<string>)all;
            },
            StringComparer.Ordinal);
    }

    /// <summary>
    /// 把原始角色名转成侧栏用的规范键。未知值原样返回（只去首尾空白）。
    /// </summary>
    public static string Normalize(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return string.Empty;

        var trimmed = raw.Trim();
        return AliasToCanonical.TryGetValue(trimmed, out var canonical) ? canonical : trimmed;
    }

    /// <summary>
    /// 某个规范键在线上可能出现的所有写法，用于 PostgREST 的 <c>or=(...)</c> / <c>not.eq</c>。
    /// 未知键返回只含自身的单元素列表。
    /// </summary>
    public static IReadOnlyList<string> AliasesFor(string? canonicalKey)
    {
        var key = Normalize(canonicalKey);
        if (key.Length == 0)
            return [];

        return CanonicalToAliases.TryGetValue(key, out var aliases) ? aliases : [key];
    }

    public static bool IsUi(string? raw) =>
        string.Equals(Normalize(raw), MarketCategoryKeys.Ui, StringComparison.Ordinal);

    public static bool IsOtherMisc(string? raw) =>
        string.Equals(Normalize(raw), MarketCategoryKeys.OtherMisc, StringComparison.Ordinal);

    /// <summary>「角色皮肤」= 既不是 UI 也不是杂项（含各自的别名写法）。</summary>
    public static bool IsSkins(string? raw) => !IsUi(raw) && !IsOtherMisc(raw);
}
