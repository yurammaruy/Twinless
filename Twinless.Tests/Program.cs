#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Twinless.Core;

namespace Twinless.Tests;

/// <summary>Mini executor de testes: cada método público estático sem parâmetros de <see cref="CoreTests"/> é um teste.</summary>
internal static class Program
{
    private static int Main()
    {
        var tests = typeof(CoreTests)
            .GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            .Where(m => m.GetParameters().Length == 0 && m.ReturnType == typeof(void))
            .OrderBy(m => m.Name, StringComparer.Ordinal)
            .ToList();

        var failed = 0;
        foreach (var test in tests)
        {
            try
            {
                test.Invoke(null, null);
                Console.WriteLine($"  ok    {test.Name}");
            }
            catch (System.Reflection.TargetInvocationException ex)
            {
                failed++;
                Console.WriteLine($"  FAIL  {test.Name}: {ex.InnerException?.Message}");
            }
        }

        Console.WriteLine($"{tests.Count - failed}/{tests.Count} passed");
        return failed == 0 ? 0 : 1;
    }
}

internal sealed class AssertionException(string message) : Exception(message);

internal static class Check
{
    public static void True(bool condition, string what)
    {
        if (!condition) throw new AssertionException(what);
    }

    public static void Equal<T>(T expected, T actual, string what)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new AssertionException($"{what}: expected <{expected}> but was <{actual}>");
    }
}

internal sealed class FakeCatalog : IJobCatalog
{
    public JobInfo Get(uint jobId) => CoreTests.All.TryGetValue(jobId, out var j) ? j : JobInfo.Unknown;
}

/// <summary>Testes da lógica pura do plugin.</summary>
public static class CoreTests
{
    // IDs reais do jogo só para legibilidade; o Core não depende deles.
    private static readonly JobInfo Pld = new(19, "PLD", "Paladin", JobRole.Tank);
    private static readonly JobInfo War = new(21, "WAR", "Warrior", JobRole.Tank);
    private static readonly JobInfo Whm = new(24, "WHM", "White Mage", JobRole.Healer);
    private static readonly JobInfo Sch = new(28, "SCH", "Scholar", JobRole.Healer);
    private static readonly JobInfo Drg = new(22, "DRG", "Dragoon", JobRole.MeleeDps);
    private static readonly JobInfo Brd = new(23, "BRD", "Bard", JobRole.RangedDps);

    internal static readonly Dictionary<uint, JobInfo> All =
        new[] { Pld, War, Whm, Sch, Drg, Brd }.ToDictionary(j => j.Id);

    private static readonly IJobCatalog Catalog = new FakeCatalog();

    private static FilterOptions Opts(bool enabled = true, bool myJob = true, bool dps = false, bool twins = true) =>
        new(enabled, myJob, dps, twins);

    private static FilterContext Ctx(JobInfo job, bool partyTwins = false) => new(job, partyTwins);

    /// <summary>Full Party: 8 vagas. Preenche com 0 (vaga livre) o que faltar.</summary>
    private static ListingShape Full(params byte[] present) => new(8, 1, Pad(present, 8));

    /// <summary>Alliance: 3 grupos de 8, cada um dado por seus jobs.</summary>
    private static ListingShape Alliance(byte[] a, byte[] b, byte[] c) =>
        new(24, 3, Pad(a, 8).Concat(Pad(b, 8)).Concat(Pad(c, 8)).ToArray());

    private static byte[] Pad(byte[] jobs, int size) => jobs.Concat(new byte[size - jobs.Length]).ToArray();

    private static bool Show(FilterOptions o, FilterContext c, ListingShape s) => ListingFilter.ShouldShow(o, c, s, Catalog);

    // ---- Regra 1: evitar o meu job (tanque/curandeiro; DPS opcional) ----

    public static void Rule1_TankHidesListingWithMyJob() =>
        Check.True(!Show(Opts(twins: false), Ctx(Pld), Full(19, 24)), "PLD must avoid a group with PLD");

    public static void Rule1_ShowsListingWithoutMyJob() =>
        Check.True(Show(Opts(twins: false), Ctx(Pld), Full(21, 24)), "WAR is not PLD");

    public static void Rule1_HealerHidesListingWithMyJob() =>
        Check.True(!Show(Opts(twins: false), Ctx(Whm), Full(24, 21)), "WHM must avoid a group with WHM");

    public static void Rule1_DpsIgnoredByDefault() =>
        Check.True(Show(Opts(twins: false), Ctx(Drg), Full(22)), "DRG is not in scope by default");

    public static void Rule1_DpsAppliesWhenOptedIn() =>
        Check.True(!Show(Opts(dps: true, twins: false), Ctx(Drg), Full(22)), "DRG in scope when opted in");

    public static void Rule1_CanBeTurnedOff() =>
        Check.True(Show(Opts(myJob: false, twins: false), Ctx(Pld), Full(19)), "rule 1 off");

    public static void Rule1_UnknownJobDoesNotHideForRule1() =>
        Check.True(Show(Opts(twins: false), Ctx(JobInfo.Unknown), Full(19)), "unknown job must not trigger rule 1");

    // ---- Regra 2: tanks/curandeiros do mesmo job no grupo (mesmo sendo DPS) ----

    public static void Rule2_TwinTanksHideForDps() =>
        Check.True(!Show(Opts(), Ctx(Drg), Full(19, 19, 24)), "two PLD tanks must hide for a DRG");

    public static void Rule2_TwinHealersHideForDps() =>
        Check.True(!Show(Opts(), Ctx(Brd), Full(21, 24, 24)), "two WHM must hide for a BRD");

    public static void Rule2_DifferentSupportsShow() =>
        Check.True(Show(Opts(), Ctx(Drg), Full(19, 21, 24, 28)), "PLD+WAR and WHM+SCH are fine");

    public static void Rule2_TwinDpsAreNotCounted() =>
        Check.True(Show(Opts(), Ctx(Drg), Full(19, 24, 23, 23)), "twin BRD is not a support twin");

    public static void Rule2_CanBeTurnedOff() =>
        Check.True(Show(Opts(twins: false), Ctx(Drg), Full(19, 19)), "rule 2 off");

    public static void Rule2_PausedWhenMyPartyAlreadyHasTwins() =>
        Check.True(Show(Opts(), Ctx(Drg, partyTwins: true), Full(19, 19)), "pre-made party with twins pauses rule 2");

    public static void Rule2_PausedStillKeepsRule1() =>
        Check.True(!Show(Opts(), Ctx(Pld, partyTwins: true), Full(19)), "rule 1 is not paused");

    public static void Rule2_FullGroupIsNotOurBusiness() =>
        Check.True(Show(Opts(), Ctx(Drg), new ListingShape(8, 1, new byte[] { 19, 19, 24, 28, 22, 23, 22, 23 })), "no free slot, nothing to avoid");

    // ---- Escopo: Light Party fora, Alliance por grupo ----

    public static void Scope_LightPartyIsIgnored() =>
        Check.True(Show(Opts(), Ctx(Pld), new ListingShape(4, 1, new byte[] { 19, 19, 0, 0 })), "4-player listings are out of scope");

    public static void Scope_MasterSwitchOff() =>
        Check.True(Show(Opts(enabled: false), Ctx(Pld), Full(19, 19)), "master off shows everything");

    public static void Scope_BadNumbersAreIgnored()
    {
        Check.True(Show(Opts(), Ctx(Pld), new ListingShape(8, 0, new byte[8])), "zero parties");
        Check.True(Show(Opts(), Ctx(Pld), new ListingShape(9, 2, new byte[9])), "numbers do not divide");
        Check.True(Show(Opts(), Ctx(Pld), new ListingShape(16, 2, new byte[16])), "2 parties of 8 is not a supported duty");
    }

    public static void Alliance_OneGoodGroupWithRoomKeepsListing() =>
        Check.True(Show(Opts(), Ctx(Pld), Alliance(new byte[] { 19 }, new byte[] { 21 }, new byte[] { 19 })), "group B is fine");

    public static void Alliance_AllOpenGroupsBadHidesListing() =>
        Check.True(!Show(Opts(), Ctx(Pld), Alliance(new byte[] { 19 }, new byte[] { 19 }, new byte[] { 19 })), "every group has my PLD");

    public static void Alliance_OnlyTheGroupWithRoomCounts()
    {
        var full = new byte[] { 19, 21, 24, 28, 22, 23, 22, 23 };
        var bad = new byte[] { 19, 24 };
        Check.True(!Show(Opts(), Ctx(Pld), Alliance(full, bad, full)), "A and C are full, B is the only open one and is bad");
        Check.True(Show(Opts(), Ctx(Pld), Alliance(full, new byte[] { 21 }, full)), "B is open and fine");
    }

    public static void Alliance_TwinSupportsInOneGroupDoNotContaminateOthers() =>
        Check.True(Show(Opts(), Ctx(Drg), Alliance(new byte[] { 24, 24 }, new byte[] { 24, 28 }, new byte[] { 19 })), "groups B and C are fine");

    public static void Alliance_AllGroupsHaveTwinSupports() =>
        Check.True(!Show(Opts(), Ctx(Drg), Alliance(new byte[] { 24, 24 }, new byte[] { 19, 19 }, new byte[] { 28, 28 })), "all open groups bad");

    public static void Alliance_IncompleteDataFailsOpen() =>
        Check.True(Show(Opts(), Ctx(Pld), new ListingShape(24, 3, Pad(new byte[] { 19 }, 8))), "only 8 of 24 visible: cannot prove");

    public static void Alliance_AllGroupsFullShowsListing()
    {
        var full = new byte[] { 19, 19, 24, 24, 22, 23, 22, 23 };
        Check.True(Show(Opts(), Ctx(Pld), Alliance(full, full, full)), "nothing to join, nothing to hide");
    }

    public static void Stats_CountAndReset()
    {
        var stats = new FilterStats();
        stats.RecordShown();
        stats.RecordShown();
        stats.RecordHidden();
        Check.Equal(2L, stats.Shown, "shown");
        Check.Equal(1L, stats.Hidden, "hidden");
        stats.Reset();
        Check.Equal(0L, stats.Shown + stats.Hidden, "after reset");
    }

    // ---- PartyAnalyzer ----

    private static PartyMemberInfo M(string name, JobInfo job, bool self = false) => new(name, "Odin", job, self);

    public static void Party_NoTwin()
    {
        var r = PartyAnalyzer.Analyze(new[] { M("Eu", Pld, true), M("B", Whm), M("C", Drg) }, false);
        Check.True(!r.HasTwin, "no twin");
        Check.Equal(string.Empty, r.TwinKey, "key");
        Check.True(!r.HasDuplicateJobs, "no duplicates");
    }

    public static void Party_DetectsMyTwin()
    {
        var r = PartyAnalyzer.Analyze(new[] { M("Eu", Whm, true), M("Ana", Whm), M("Bia", Pld) }, false);
        Check.Equal(1, r.Twins.Count, "one twin");
        Check.Equal("Ana", r.Twins[0].Name, "twin name");
        Check.True(r.IsTwin(r.Members.First(m => m.Name == "Ana")), "Ana flagged");
        Check.True(!r.IsTwin(r.Members.First(m => m.Name == "Bia")), "Bia not flagged");
    }

    public static void Party_OthersDuplicatingEachOtherIsNotMyBusiness()
    {
        var r = PartyAnalyzer.Analyze(new[] { M("Eu", Pld, true), M("Ana", Whm), M("Bia", Whm) }, false);
        Check.True(!r.HasTwin, "I have no twin");
        Check.True(r.HasDuplicateJobs, "but the party does have repeated jobs");
    }

    public static void Party_DpsOutOfScopeByDefault()
    {
        var members = new[] { M("Eu", Drg, true), M("Ana", Drg) };
        Check.True(!PartyAnalyzer.Analyze(members, false).HasTwin, "DPS off");
        Check.True(PartyAnalyzer.Analyze(members, true).HasTwin, "DPS on");
        Check.True(PartyAnalyzer.Analyze(members, false).HasDuplicateJobs, "duplicates are reported regardless of scope");
    }

    public static void Party_LightPartyAppliesFalseSuppressesTwins()
    {
        var r = PartyAnalyzer.Analyze(new[] { M("Eu", Whm, true), M("Ana", Whm) }, false, applies: false);
        Check.True(!r.HasTwin, "no twins when out of scope");
        Check.True(r.HasDuplicateJobs, "but duplicates still known");
    }

    public static void Party_SortsByRoleThenName()
    {
        var r = PartyAnalyzer.Analyze(new[] { M("Z", Brd), M("Y", Drg), M("X", Whm), M("W", War), M("V", Pld) }, false);
        Check.Equal("PLD,WAR,WHM,DRG,BRD", string.Join(",", r.Members.Select(m => m.Job.Abbreviation)), "role order");
    }

    public static void Party_UnknownJobsAreNotDuplicates()
    {
        var r = PartyAnalyzer.Analyze(new[] { M("A", JobInfo.Unknown), M("B", JobInfo.Unknown) }, false);
        Check.True(!r.HasDuplicateJobs, "unknown jobs must not count");
    }

    public static void Party_EmptyAndNoSelf()
    {
        Check.Equal(0, PartyAnalyzer.Analyze(Array.Empty<PartyMemberInfo>(), false).Members.Count, "empty");
        var r = PartyAnalyzer.Analyze(new[] { M("A", Whm), M("B", Whm) }, false);
        Check.True(!r.HasTwin, "without self there is no twin");
    }

    public static void Party_TwinKeyStableAcrossOrderAndChangesWithTwins()
    {
        var a = PartyAnalyzer.Analyze(new[] { M("Eu", Whm, true), M("Ana", Whm), M("Bia", Pld) }, false);
        var b = PartyAnalyzer.Analyze(new[] { M("Bia", Pld), M("Ana", Whm), M("Eu", Whm, true) }, false);
        Check.Equal(a.TwinKey, b.TwinKey, "same party, same key");
        var c = PartyAnalyzer.Analyze(new[] { M("Eu", Whm, true), M("Zed", Whm) }, false);
        Check.True(a.TwinKey != c.TwinKey, "different twin, different key");
    }

    // ---- Roles ----

    public static void Role_FromGameRoleAndScope()
    {
        Check.Equal(JobRole.Tank, JobRoleExtensions.FromGameRole(1), "1");
        Check.Equal(JobRole.Healer, JobRoleExtensions.FromGameRole(4), "4");
        Check.Equal(JobRole.None, JobRoleExtensions.FromGameRole(0), "0");
        Check.Equal(JobRole.None, JobRoleExtensions.FromGameRole(-1), "-1");
        Check.True(JobRole.Tank.IsInScope(false) && JobRole.Healer.IsInScope(false), "support always in scope");
        Check.True(!JobRole.MeleeDps.IsInScope(false) && JobRole.MeleeDps.IsInScope(true), "dps only when opted in");
        Check.True(!JobRole.None.IsInScope(true), "unknown role never in scope");
    }

    // ---- Localizer ----

    public static void Loc_EveryKeyExistsInEveryLanguage()
    {
        Check.Equal(5, Localizer.Tables.Count, "language count");
        foreach (var (lang, table) in Localizer.Tables)
        {
            foreach (var key in Enum.GetValues<Str>())
            {
                Check.True(table.ContainsKey(key), $"{lang} is missing {key}");
                Check.True(!string.IsNullOrWhiteSpace(table[key]), $"{lang}.{key} is empty");
            }
        }
    }

    public static void Loc_EveryLanguageHasNativeName()
    {
        foreach (var lang in Enum.GetValues<Language>())
            Check.True(Localizer.NativeNames.ContainsKey(lang) && Localizer.Tables.ContainsKey(lang), $"{lang} incomplete");
        Check.Equal(Language.PortugueseBr, default(Language), "Portuguese is the default language");
    }

    public static void Loc_UiTextFitsLimit()
    {
        foreach (var (lang, table) in Localizer.Tables)
        {
            foreach (var (key, text) in table)
                Check.True(text.Length <= 120, $"{lang}.{key} has {text.Length} chars (limit 120)");
        }
    }

    public static void Loc_PlaceholdersMatchAcrossLanguages()
    {
        var reference = Localizer.Tables[Language.PortugueseBr];
        foreach (var (lang, table) in Localizer.Tables)
        {
            foreach (var key in Enum.GetValues<Str>())
                Check.True(Placeholders(reference[key]).SetEquals(Placeholders(table[key])), $"{lang}.{key}: placeholders differ");
        }
    }

    private static HashSet<string> Placeholders(string text) =>
        Regex.Matches(text, @"\{(\w+)\}").Select(m => m.Groups[1].Value).ToHashSet();

    public static void Loc_FormatsNamedPlaceholders()
    {
        var pt = new Localizer(() => Language.PortugueseBr);
        Check.Equal("[Twinless] Mesmo job que o seu (WHM): Ana", pt.T(Str.ChatAlert, ("job", "WHM"), ("names", "Ana")), "pt");
        var fr = new Localizer(() => Language.French);
        Check.Equal("[Twinless] Même job que vous (WHM) : Ana", fr.T(Str.ChatAlert, ("job", "WHM"), ("names", "Ana")), "fr");
    }

    public static void Loc_LanguageSwitchAppliesImmediately()
    {
        var current = Language.PortugueseBr;
        var loc = new Localizer(() => current);
        Check.Equal("Tanque", loc.RoleName(JobRole.Tank), "pt");
        current = Language.German;
        Check.Equal("Tank", loc.RoleName(JobRole.Tank), "de");
        current = Language.Japanese;
        Check.Equal("ヒーラー", loc.RoleName(JobRole.Healer), "ja");
    }

    public static void Loc_DescribePartyAndTwins()
    {
        var loc = new Localizer(() => Language.English);
        var r = PartyAnalyzer.Analyze(new[] { M("Eu", Whm, true), M("Ana", Whm) }, false);
        var lines = loc.DescribeParty(r);
        Check.Equal(3, lines.Count, "header + 2 members");
        Check.Equal("[Twinless] Party (2):", lines[0], "header");
        Check.Equal("[Twinless] Ana (Odin) - WHM", lines[1], "first line (sorted by name)");
        Check.Equal("[Twinless] Same job as you (WHM): Ana", loc.DescribeTwins(r), "twin text");
        Check.True(loc.DescribeTwins(PartyReport.Empty) is null, "no twin means null");
    }
}
