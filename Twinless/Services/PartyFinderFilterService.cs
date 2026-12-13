using System;
using System.Linq;
using Dalamud.Game.Gui.PartyFinder.Types;
using Dalamud.Plugin.Services;
using Twinless.Core;

namespace Twinless.Services;

/// <summary>
/// Esconde, na janela do Party Finder, as listagens em que o jogador cairia num grupo ruim.
/// Só oculta (o Dalamud não permite alterar listagens) e nunca age em nome do jogador.
/// </summary>
public sealed class PartyFinderFilterService : IDisposable
{
    private readonly IPartyFinderGui partyFinder;
    private readonly Configuration config;
    private readonly PlayerJobProvider player;
    private readonly PartyWatcher watcher;
    private readonly IJobCatalog catalog;
    private readonly IPluginLog log;

    public PartyFinderFilterService(
        IPartyFinderGui partyFinder,
        Configuration config,
        PlayerJobProvider player,
        PartyWatcher watcher,
        IJobCatalog catalog,
        IPluginLog log)
    {
        this.partyFinder = partyFinder;
        this.config = config;
        this.player = player;
        this.watcher = watcher;
        this.catalog = catalog;
        this.log = log;
        this.partyFinder.ReceiveListing += OnListing;
    }

    public FilterStats Stats { get; } = new();

    public void Dispose() => partyFinder.ReceiveListing -= OnListing;

    private void OnListing(IPartyFinderListing listing, IPartyFinderListingEventArgs args)
    {
        try
        {
            var options = config.ToFilterOptions();
            if (!options.Enabled) return;

            var jobs = listing.RawJobsPresent as System.Collections.Generic.IReadOnlyList<byte>
                       ?? listing.RawJobsPresent.ToArray();
            var shape = new ListingShape(listing.SlotsAvailable, listing.Parties, jobs);
            if (!shape.IsSupported) return;

            // A regra 2 é pausada se a party que o jogador já tem tem jobs repetidos.
            var context = new FilterContext(player.Current, watcher.Current.HasDuplicateJobs);
            if (ListingFilter.ShouldShow(options, context, shape, catalog))
            {
                Stats.RecordShown();
                return;
            }

            args.Visible = false;
            Stats.RecordHidden();
        }
        catch (Exception ex)
        {
            // Nunca atrapalhar o Party Finder do jogo: na dúvida, a listagem continua visível.
            log.Error(ex, "Twinless could not filter a Party Finder listing; leaving it visible.");
        }
    }
}
