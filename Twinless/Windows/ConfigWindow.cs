using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;
using Twinless.Core;

namespace Twinless.Windows;

/// <summary>Configurações gerais: idioma e avisos no chat.</summary>
public sealed class ConfigWindow : Window, IDisposable
{
    private readonly Configuration config;
    private readonly Localizer loc;

    public ConfigWindow(Configuration config, Localizer loc)
        : base("Twinless settings###twinless-config")
    {
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(320, 200),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue),
        };

        this.config = config;
        this.loc = loc;
    }

    public void Dispose()
    {
    }

    public override void PreDraw() => Theme.Push();

    public override void PostDraw() => Theme.Pop();

    public override void Draw()
    {
        var alert = config.AlertInChat;
        if (ImGui.Checkbox(loc.T(Str.AlertInChat), ref alert))
        {
            config.AlertInChat = alert;
            config.Save();
        }

        ImGui.Separator();
        ImGui.Text(loc.T(Str.LanguageLabel));
        foreach (var (language, name) in Localizer.NativeNames) DrawLanguageOption(name, language);
    }

    private void DrawLanguageOption(string label, Language language)
    {
        if (!ImGui.RadioButton(label, config.Language == language)) return;
        config.Language = language;
        config.Save();
    }
}
