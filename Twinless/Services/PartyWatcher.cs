using System;
using System.Collections.Generic;
using Dalamud.Plugin.Services;
using Lumina.Excel.Sheets;
using Twinless.Core;

namespace Twinless.Services;

/// <summary>
/// Lê o grupo do jogador em intervalos curtos, guarda o último relatório para a janela e para o filtro
/// e avisa no chat quando alguém do grupo tem o mesmo job do jogador.
/// </summary>
/// <remarks>
/// Só o grupo do próprio jogador é lido (os 8 dele, mesmo numa Alliance): a lista de grupo do Dalamud
/// não inclui os outros dois grupos da Alliance.
/// </remarks>
public sealed class PartyWatcher : IDisposable
{
    private const int MinimumPollMs = 100;
    private const int FullPartySize = 8;

    private readonly IFramework framework;
    private readonly IPartyList partyList;
    private readonly IPlayerState playerState;
    private readonly IClientState clientState;
    private readonly IDataManager dataManager;
    private readonly IJobCatalog catalog;
    private readonly IChatGui chat;
    private readonly IPluginLog log;
    private readonly Configuration config;
    private readonly Localizer loc;

    private long nextPollAt;
    private string lastTwinKey = string.Empty;
    private ushort cachedTerritory = ushort.MaxValue;
    private bool cachedApplies = true;
    private volatile PartyReport current = PartyReport.Empty;

    public PartyWatcher(
        IFramework framework,
        IPartyList partyList,
        IPlayerState playerState,
        IClientState clientState,
        IDataManager dataManager,
        IJobCatalog catalog,
        IChatGui chat,
        IPluginLog log,
        Configuration config,
        Localizer loc)
    {
        this.framework = framework;
        this.partyList = partyList;
        this.playerState = playerState;
        this.clientState = clientState;
        this.dataManager = dataManager;
        this.catalog = catalog;
        this.chat = chat;
        this.log = log;
        this.config = config;
        this.loc = loc;
        this.framework.Update += OnUpdate;
    }

    /// <summary>Último relatório lido. Vazio se o jogador não está em grupo.</summary>
    public PartyReport Current => current;

    public void Dispose() => framework.Update -= OnUpdate;

    private void OnUpdate(IFramework _)
    {
        var now = Environment.TickCount64;
        if (now < nextPollAt) return;
        nextPollAt = now + Math.Max(MinimumPollMs, config.PartyPollMs);

        try
        {
            current = PartyAnalyzer.Analyze(ReadMembers(), config.IncludeDps, DutyApplies());
            AlertIfTwinChanged(current);
        }
        catch (Exception ex)
        {
            log.Error(ex, "Twinless could not read the party.");
        }
    }

    private List<PartyMemberInfo> ReadMembers()
    {
        var members = new List<PartyMemberInfo>();
        if (!playerState.IsLoaded || partyList.Length == 0) return members;

        foreach (var member in partyList)
        {
            var world = member.World.IsValid ? member.World.Value.Name.ToString() : string.Empty;
            members.Add(new PartyMemberInfo(
                member.Name.TextValue,
                world,
                catalog.Get(member.ClassJob.RowId),
                member.EntityId == playerState.EntityId));
        }

        return members;
    }

    /// <summary>
    /// False se o jogador está dentro de um conteúdo de grupos de menos de 8 (Light Party). Fora de
    /// conteúdo, ou se os dados não existirem, o plugin continua ativo.
    /// </summary>
    private bool DutyApplies()
    {
        var territoryId = clientState.TerritoryType;
        if (territoryId == cachedTerritory) return cachedApplies;

        cachedTerritory = territoryId;
        cachedApplies = ResolveDutyApplies(territoryId);
        return cachedApplies;
    }

    private bool ResolveDutyApplies(ushort territoryId)
    {
        if (!dataManager.GetExcelSheet<TerritoryType>().TryGetRow(territoryId, out var territory)) return true;
        if (!territory.ContentFinderCondition.IsValid) return true;

        var duty = territory.ContentFinderCondition.Value;
        if (!duty.ContentMemberType.IsValid) return true;

        int membersPerParty = duty.ContentMemberType.Value.MembersPerParty;
        return membersPerParty == 0 || membersPerParty >= FullPartySize;
    }

    private void AlertIfTwinChanged(PartyReport report)
    {
        var key = report.TwinKey;
        if (key == lastTwinKey) return;
        lastTwinKey = key;

        if (!config.AlertInChat) return;
        var text = loc.DescribeTwins(report);
        if (text != null) chat.Print(text);
    }
}
