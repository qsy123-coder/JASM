using GIMI_ModManager.Core.ModMarket;

namespace JASM.Tests;

/// <summary>
/// 锁住「市场角色名归一化」：重复分类必须合并，整句分类必须折进 UI / 杂项，
/// 且线上查询与离线快照两条路径对同一批数据给出同样的结果。
/// </summary>
public class MarketCharacterNormalizerTests
{
    private const string UiSentence = "反虚化，ui界面，场景，葫芦，特效等";

    [Theory]
    [InlineData("陆赫斯", "路赫斯")]
    [InlineData("陆·赫斯", "路赫斯")]
    [InlineData("陆 • 赫斯", "路赫斯")]
    [InlineData(" 陆赫斯 ", "路赫斯")]
    [InlineData("路赫斯", "路赫斯")]
    [InlineData(UiSentence, MarketCategoryKeys.Ui)]
    [InlineData("怪物", MarketCategoryKeys.OtherMisc)]
    [InlineData("爱弥斯", "爱弥斯")]
    [InlineData("", "")]
    [InlineData("   ", "")]
    public void Normalize_MapsKnownAliases(string raw, string expected) =>
        Assert.Equal(expected, MarketCharacterNormalizer.Normalize(raw));

    [Fact]
    public void AliasesFor_ReturnsEveryRawSpelling()
    {
        Assert.Equal(new[] { MarketCategoryKeys.Ui, UiSentence },
            MarketCharacterNormalizer.AliasesFor(MarketCategoryKeys.Ui).OrderBy(a => a, StringComparer.Ordinal));

        var luukAliases = MarketCharacterNormalizer.AliasesFor("路赫斯");
        Assert.Contains("路赫斯", luukAliases);
        Assert.Contains("陆赫斯", luukAliases);
        Assert.Contains("陆·赫斯", luukAliases);
        Assert.Contains("陆 • 赫斯", luukAliases);
        Assert.All(luukAliases, alias => Assert.Equal("路赫斯", MarketCharacterNormalizer.Normalize(alias)));

        Assert.Equal(new[] { MarketCategoryKeys.OtherMisc, "怪物" },
            MarketCharacterNormalizer.AliasesFor(MarketCategoryKeys.OtherMisc)
                .OrderBy(a => a, StringComparer.Ordinal));

        Assert.Equal(new[] { "千咲" }, MarketCharacterNormalizer.AliasesFor("千咲"));
    }

    /// <summary>计数必须把「路赫斯」并进「陆赫斯」，并把整句折进 UI、怪物折进杂项。</summary>
    [Fact]
    public void Tally_MergesAliasesIntoCanonicalCounts()
    {
        var tally = MarketCategoryTally.FromCounts(
        [
            new("陆赫斯", 19),
            new("路赫斯", 2),
            new(MarketCategoryKeys.Ui, 35),
            new(UiSentence, 31),
            new(MarketCategoryKeys.OtherMisc, 1),
            new("怪物", 4),
            new("千咲", 10)
        ]);

        Assert.Equal(19 + 2, tally.CountFor("路赫斯"));
        Assert.False(tally.ByCharacter.ContainsKey("陆赫斯"));
        Assert.Equal(35 + 31, tally.Ui);
        Assert.Equal(1 + 4, tally.OtherMisc);
        Assert.Equal(10, tally.CountFor("千咲"));
        Assert.Equal(tally.Total - tally.Ui - tally.OtherMisc, tally.Skins);
    }

    // ---- 快照路径：点「UI / 杂项 / 陆赫斯」要能搜到别名行 ------------------

    [Theory]
    [InlineData(MarketCategoryKeys.Ui, UiSentence, true)]
    [InlineData(MarketCategoryKeys.Ui, "UI", true)]
    [InlineData(MarketCategoryKeys.Ui, "千咲", false)]
    [InlineData(MarketCategoryKeys.OtherMisc, "怪物", true)]
    [InlineData(MarketCategoryKeys.OtherMisc, "Other/Misc", true)]
    [InlineData("路赫斯", "陆赫斯", true)]
    [InlineData("路赫斯", "陆·赫斯", true)]
    [InlineData("路赫斯", "路赫斯", true)]
    [InlineData("路赫斯", "千咲", false)]
    public void QueryEngine_MatchesAliasRows(string selectedKey, string rowCharacter, bool expected)
    {
        var rows = new[] { new TestMarketRow { Id = Guid.NewGuid(), Character = rowCharacter } };

        var page = MarketQueryEngine.Execute(rows, new MarketQuery { Character = selectedKey });

        Assert.Equal(expected ? 1 : 0, page.TotalCount);
    }

    [Theory]
    [InlineData("UI", false)]
    [InlineData(UiSentence, false)]
    [InlineData("Other/Misc", false)]
    [InlineData("怪物", false)]
    [InlineData("爱弥斯的机甲", true)]
    [InlineData("路赫斯", true)]
    public void QueryEngine_Skins_ExcludesAllAliases(string rowCharacter, bool expected)
    {
        var rows = new[] { new TestMarketRow { Id = Guid.NewGuid(), Character = rowCharacter } };

        var page = MarketQueryEngine.Execute(rows, new MarketQuery { Character = MarketCategoryKeys.Skins });

        Assert.Equal(expected ? 1 : 0, page.TotalCount);
    }
}
