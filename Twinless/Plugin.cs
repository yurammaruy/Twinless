using System;
using System.IO;
using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Twinless.Core;
using Twinless.Services;
using Twinless.Windows;

namespace Twinless;

/// <summary>
/// Ponto de entrada. Os serviços do Dalamud chegam pelo construtor (sem estáticos), e toda a lógica de
/// decisão vive em <c>Twinless.Core</c>, que não depende do Dalamud e tem testes próprios.
/// </summary>
public sealed class Plugin : IDalamudPlugin
{
    private const string CommandName = "/twinless";

    private readonly IDalamudPluginInterface pluginInterface;
    private readonly ICommandManager commandManager;
    private readonly IChatGui chat;
    private readonly Configuration configuration;
    private readonly Localizer loc;
    private readonly PartyFinderFilterService filterService;
    private readonly PartyWatcher watcher;
    private readonly WindowSystem windowSystem = new("Twinless");
    private readonly MainWindow mainWindow;
    private readonly ConfigWindow configWindow;

    public Plugin(
        IDalamudPluginInterface pluginInterface,
        ICommandManager commandManager,
        IChatGui chat,
        IPartyFinderGui partyFinder,
        IPartyList partyList,
        IPlayerState playerState,
        IClientState clientState,
        ITextureProvider textureProvider,
        IDataManager dataManager,
        IFramework framework,
        IPluginLog log)
    {
        this.pluginInterface = pluginInterface;
        this.commandManager = commandManager;
        this.chat = chat;

        configuration = pluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
        configuration.Initialize(pluginInterface);
        loc = new Localizer(() => configuration.Language);

        var catalog = new GameJobCatalog(dataManager);
        var player = new PlayerJobProvider(playerState, catalog);
        watcher = new PartyWatcher(
            framework, partyList, playerState, clientState, dataManager, catalog, chat, log, configuration, loc);
        filterService = new PartyFinderFilterService(partyFinder, configuration, player, watcher, catalog, log);

        var iconPath = Path.Combine(pluginInterface.AssemblyLocation.Directory?.FullName ?? string.Empty, "icon.png");
        mainWindow = new MainWindow(configuration, loc, player, filterService, watcher, textureProvider, iconPath, PrintParty);
        configWindow = new ConfigWindow(configuration, loc);
        windowSystem.AddWindow(mainWindow);
        windowSystem.AddWindow(configWindow);

        commandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "Open Twinless. Subcommands: any, avoid, party, config",
        });

        pluginInterface.UiBuilder.Draw += windowSystem.Draw;
        pluginInterface.UiBuilder.OpenMainUi += mainWindow.Toggle;
        pluginInterface.UiBuilder.OpenConfigUi += configWindow.Toggle;
    }

    public void Dispose()
    {
        pluginInterface.UiBuilder.Draw -= windowSystem.Draw;
        pluginInterface.UiBuilder.OpenMainUi -= mainWindow.Toggle;
        pluginInterface.UiBuilder.OpenConfigUi -= configWindow.Toggle;

        commandManager.RemoveHandler(CommandName);
        windowSystem.RemoveAllWindows();
        mainWindow.Dispose();
        configWindow.Dispose();
        watcher.Dispose();
        filterService.Dispose();
    }

    private void OnCommand(string command, string args)
    {
        switch (args.Trim().ToLowerInvariant())
        {
            case "":
                mainWindow.Toggle();
                break;
            case "on":
                SetEnabled(true, Str.ChatFilterOn);
                break;
            case "off":
                SetEnabled(false, Str.ChatFilterOff);
                break;
            case "party":
                PrintParty();
                break;
            case "config":
                configWindow.Toggle();
                break;
            default:
                chat.Print(loc.T(Str.ChatHelp));
                break;
        }
    }

    private void SetEnabled(bool enabled, Str confirmation)
    {
        configuration.Enabled = enabled;
        configuration.Save();
        chat.Print(loc.T(confirmation));
    }

    private void PrintParty()
    {
        var report = watcher.Current;
        if (report.Members.Count == 0)
        {
            chat.Print(loc.T(Str.NotInParty));
            return;
        }

        foreach (var line in loc.DescribeParty(report)) chat.Print(line);
    }
}
