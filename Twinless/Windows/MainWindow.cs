using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin.Services;
using Twinless.Core;
using Twinless.Services;

namespace Twinless.Windows;

/// <summary>Janela principal: job atual, regras do filtro e lista do grupo.</summary>
public sealed class MainWindow : Window, IDisposable
{
    private const float HeaderIconSize = 56f;

    private readonly Configuration config;
    private readonly Localizer loc;
    private readonly PlayerJobProvider player;
    private readonly PartyFinderFilterService filter;
    private readonly PartyWatcher watcher;
    private readonly ITextureProvider textures;
    private readonly string iconPath;
    private readonly Action printParty;

    public MainWindow(
        Configuration config,
        Localizer loc,
        PlayerJobProvider player,
        PartyFinderFilterService filter,
        PartyWatcher watcher,
        ITextureProvider textures,
        string iconPath,
        Action printParty)
        : base("Twinless###twinless-main")
    {
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(420, 380),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue),
        };

        this.config = config;
        this.loc = loc;
        this.player = player;
        this.filter = filter;
        this.watcher = watcher;
        this.textures = textures;
        this.iconPath = iconPath;
        this.printParty = printParty;
    }

    public void Dispose()
    {
    }

    public override void PreDraw() => Theme.Push();

    public override void PostDraw() => Theme.Pop();

    public override void Draw()
    {
        DrawHeader();
        ImGui.Separator();
        DrawMyJob();
        ImGui.Separator();
        DrawFilterSection();
        ImGui.Separator();
        DrawPartySection();
    }

    private void DrawHeader()
    {
        var icon = textures.GetFromFile(iconPath).GetWrapOrDefault();
        if (icon != null)
        {
            ImGui.Image(icon.Handle, new Vector2(HeaderIconSize) * ImGuiHelpers.GlobalScale);
            ImGui.SameLine();
        }

        ImGui.BeginGroup();
        ImGui.TextColored(Theme.Cream, "Twinless");
        ImGui.TextColored(Theme.Crystal, loc.T(Str.Tagline));
        ImGui.EndGroup();
    }

    private void DrawMyJob()
    {
        var job = player.Current;
        ImGui.Text(loc.T(Str.YourJob));
        ImGui.SameLine();
        ImGui.Text(job.IsKnown ? $"{job.Abbreviation} - {loc.RoleName(job.Role)}" : loc.T(Str.NotLoggedIn));
    }

    private void DrawFilterSection()
    {
        ImGui.Text(loc.T(Str.SearchHeader));
        DrawOption(Str.FilterEnabled, config.Enabled, v => config.Enabled = v);
        ImGui.TextWrapped(loc.T(Str.ScopeNote));

        DrawOption(Str.EnableFilter, config.AvoidMyJob, v => config.AvoidMyJob = v);
        ImGui.TextWrapped(loc.T(Str.EnableFilterHint));

        DrawOption(Str.IncludeDps, config.IncludeDps, v => config.IncludeDps = v);
        ImGui.TextWrapped(loc.T(Str.IncludeDpsHint));

        DrawOption(Str.AvoidTwinSupports, config.AvoidTwinSupports, v => config.AvoidTwinSupports = v);
        ImGui.TextWrapped(loc.T(Str.AvoidTwinSupportsHint));
        if (config.AvoidTwinSupports && watcher.Current.HasDuplicateJobs)
            ImGui.TextColored(Theme.Crystal, loc.T(Str.RulePaused));

        DrawStats();
    }

    private void DrawOption(Str label, bool value, Action<bool> apply)
    {
        if (!ImGui.Checkbox(loc.T(label), ref value)) return;
        apply(value);
        config.Save();
    }

    private void DrawStats()
    {
        ImGui.Text(loc.T(
            Str.Stats,
            ("shown", filter.Stats.Shown.ToString()),
            ("hidden", filter.Stats.Hidden.ToString())));
        ImGui.SameLine();
        if (ImGui.Button(loc.T(Str.ResetStats))) filter.Stats.Reset();
    }

    private void DrawPartySection()
    {
        ImGui.Text(loc.T(Str.PartyHeader));

        var report = watcher.Current;
        if (report.Members.Count == 0)
        {
            ImGui.Text(loc.T(Str.NotInParty));
            return;
        }

        if (report.HasTwin) ImGui.TextColored(Theme.Warn, loc.T(Str.TwinWarning));

        DrawPartyTable(report);
        if (ImGui.Button(loc.T(Str.PrintParty))) printParty();
    }

    private void DrawPartyTable(PartyReport report)
    {
        if (!ImGui.BeginTable("##twinless-party", 4, ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersInnerV))
            return;

        try
        {
            ImGui.TableSetupColumn(loc.T(Str.ColName));
            ImGui.TableSetupColumn(loc.T(Str.ColJob));
            ImGui.TableSetupColumn(loc.T(Str.ColRole));
            ImGui.TableSetupColumn(loc.T(Str.ColWorld));
            ImGui.TableHeadersRow();

            foreach (var member in report.Members) DrawMemberRow(member, report.IsTwin(member));
        }
        finally
        {
            ImGui.EndTable();
        }
    }

    private void DrawMemberRow(PartyMemberInfo member, bool twin)
    {
        ImGui.TableNextRow();

        ImGui.TableNextColumn();
        DrawCell(member.IsSelf ? $"{member.Name} ({loc.T(Str.You)})" : member.Name, twin);

        ImGui.TableNextColumn();
        DrawCell(member.Job.Abbreviation, twin);

        ImGui.TableNextColumn();
        DrawCell(loc.RoleName(member.Job.Role), twin);

        ImGui.TableNextColumn();
        DrawCell(member.World, twin);
    }

    private static void DrawCell(string text, bool warn)
    {
        if (warn) ImGui.TextColored(Theme.Warn, text);
        else ImGui.Text(text);
    }
}
