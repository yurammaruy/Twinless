#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace Twinless.Core;

/// <summary>Idiomas da interface: português (padrão) e os idiomas base do FFXIV (inglês, japonês, alemão, francês).</summary>
public enum Language
{
    PortugueseBr = 0,
    English = 1,
    Japanese = 2,
    German = 3,
    French = 4,
}

/// <summary>Chaves de texto. Toda chave precisa existir em todos os idiomas (há teste para isso).</summary>
public enum Str
{
    Tagline,
    NotLoggedIn,
    YourJob,
    SearchHeader,
    FilterEnabled,
    ScopeNote,
    EnableFilter,
    EnableFilterHint,
    IncludeDps,
    IncludeDpsHint,
    AvoidTwinSupports,
    AvoidTwinSupportsHint,
    RulePaused,
    Stats,
    ResetStats,
    PartyHeader,
    NotInParty,
    ColName,
    ColJob,
    ColRole,
    ColWorld,
    TwinWarning,
    PrintParty,
    AlertInChat,
    LanguageLabel,
    RoleTank,
    RoleHealer,
    RoleMelee,
    RoleRanged,
    RoleNone,
    ChatPartyHeader,
    ChatPartyLine,
    ChatAlert,
    ChatFilterOn,
    ChatFilterOff,
    ChatHelp,
    You,
}

/// <summary>
/// Textos da interface. Placeholders nomeados entre chaves, como <c>{job}</c>, para facilitar tradução.
/// </summary>
public sealed class Localizer
{
    /// <summary>Nome de cada idioma escrito no próprio idioma, para o seletor.</summary>
    public static IReadOnlyDictionary<Language, string> NativeNames { get; } = new Dictionary<Language, string>
    {
        [Language.PortugueseBr] = "Português (Brasil)",
        [Language.English] = "English",
        [Language.Japanese] = "日本語",
        [Language.German] = "Deutsch",
        [Language.French] = "Français",
    };

    private static readonly IReadOnlyDictionary<Str, string> PortugueseBr = new Dictionary<Str, string>
    {
        [Str.Tagline] = "Sem gêmeos no seu grupo.",
        [Str.NotLoggedIn] = "Você não está logado.",
        [Str.YourJob] = "Seu job:",
        [Str.SearchHeader] = "Party Finder",
        [Str.FilterEnabled] = "Ativar o filtro do Party Finder",
        [Str.ScopeNote] = "Vale para Full Party (8) e Alliance (24). Light Party (4) é ignorada.",
        [Str.EnableFilter] = "Evitar grupos que já têm o meu job",
        [Str.EnableFilterHint] = "Vale para tanques e curandeiros. Atualize a janela do Party Finder para aplicar.",
        [Str.IncludeDps] = "Aplicar também quando eu for DPS (opcional)",
        [Str.IncludeDpsHint] = "Desligado por padrão. Ligado, o DPS também evita grupos com o mesmo job.",
        [Str.AvoidTwinSupports] = "Evitar grupos com tanques ou curandeiros do mesmo job",
        [Str.AvoidTwinSupportsHint] = "Vale mesmo que eu seja DPS. Em Alliance, só os grupos de 8 com vaga contam.",
        [Str.RulePaused] = "Pausada: seu grupo atual já tem jobs repetidos.",
        [Str.Stats] = "Listagens vistas: {shown} mostradas, {hidden} escondidas",
        [Str.ResetStats] = "Zerar",
        [Str.PartyHeader] = "Seu grupo",
        [Str.NotInParty] = "Você não está em um grupo.",
        [Str.ColName] = "Nome",
        [Str.ColJob] = "Job",
        [Str.ColRole] = "Papel",
        [Str.ColWorld] = "Mundo",
        [Str.TwinWarning] = "Alguém do seu grupo joga o mesmo job que você.",
        [Str.PrintParty] = "Mostrar grupo no chat",
        [Str.AlertInChat] = "Avisar no chat quando alguém tiver o meu job",
        [Str.LanguageLabel] = "Idioma",
        [Str.RoleTank] = "Tanque",
        [Str.RoleHealer] = "Curandeiro",
        [Str.RoleMelee] = "DPS corpo a corpo",
        [Str.RoleRanged] = "DPS à distância",
        [Str.RoleNone] = "-",
        [Str.ChatPartyHeader] = "[Twinless] Grupo ({count}):",
        [Str.ChatPartyLine] = "[Twinless] {name} ({world}) - {job}",
        [Str.ChatAlert] = "[Twinless] Mesmo job que o seu ({job}): {names}",
        [Str.ChatFilterOn] = "[Twinless] Filtro ligado: grupos com o meu job ficam escondidos.",
        [Str.ChatFilterOff] = "[Twinless] Filtro desligado.",
        [Str.ChatHelp] = "[Twinless] /twinless [on|off|party|config]",
        [Str.You] = "você",
    };

    private static readonly IReadOnlyDictionary<Str, string> English = new Dictionary<Str, string>
    {
        [Str.Tagline] = "No twins in your party.",
        [Str.NotLoggedIn] = "Not logged in.",
        [Str.YourJob] = "Your job:",
        [Str.SearchHeader] = "Party Finder",
        [Str.FilterEnabled] = "Enable the Party Finder filter",
        [Str.ScopeNote] = "Applies to Full Party (8) and Alliance (24). Light Party (4) is ignored.",
        [Str.EnableFilter] = "Avoid groups that already have my job",
        [Str.EnableFilterHint] = "Applies to tanks and healers. Refresh the Party Finder window to apply.",
        [Str.IncludeDps] = "Also apply when I'm a DPS (optional)",
        [Str.IncludeDpsHint] = "Off by default. When on, DPS also avoid groups with the same job.",
        [Str.AvoidTwinSupports] = "Avoid groups whose tanks or healers share a job",
        [Str.AvoidTwinSupportsHint] = "Applies even if I'm a DPS. In an Alliance, only 8-player groups with room count.",
        [Str.RulePaused] = "Paused: your current party already has repeated jobs.",
        [Str.Stats] = "Listings seen: {shown} shown, {hidden} hidden",
        [Str.ResetStats] = "Reset",
        [Str.PartyHeader] = "Your party",
        [Str.NotInParty] = "You are not in a party.",
        [Str.ColName] = "Name",
        [Str.ColJob] = "Job",
        [Str.ColRole] = "Role",
        [Str.ColWorld] = "World",
        [Str.TwinWarning] = "Someone in your party plays the same job as you.",
        [Str.PrintParty] = "Print party in chat",
        [Str.AlertInChat] = "Warn in chat when someone has my job",
        [Str.LanguageLabel] = "Language",
        [Str.RoleTank] = "Tank",
        [Str.RoleHealer] = "Healer",
        [Str.RoleMelee] = "Melee DPS",
        [Str.RoleRanged] = "Ranged DPS",
        [Str.RoleNone] = "-",
        [Str.ChatPartyHeader] = "[Twinless] Party ({count}):",
        [Str.ChatPartyLine] = "[Twinless] {name} ({world}) - {job}",
        [Str.ChatAlert] = "[Twinless] Same job as you ({job}): {names}",
        [Str.ChatFilterOn] = "[Twinless] Filter on: groups with my job are hidden.",
        [Str.ChatFilterOff] = "[Twinless] Filter off.",
        [Str.ChatHelp] = "[Twinless] /twinless [on|off|party|config]",
        [Str.You] = "you",
    };

    private static readonly IReadOnlyDictionary<Str, string> Japanese = new Dictionary<Str, string>
    {
        [Str.Tagline] = "パーティに同じジョブを重ねない。",
        [Str.NotLoggedIn] = "ログインしていません。",
        [Str.YourJob] = "あなたのジョブ:",
        [Str.SearchHeader] = "パーティ募集",
        [Str.FilterEnabled] = "パーティ募集のフィルターを有効にする",
        [Str.ScopeNote] = "8人パーティとアライアンス(24人)が対象です。4人パーティは対象外です。",
        [Str.EnableFilter] = "自分と同じジョブがいる募集を避ける",
        [Str.EnableFilterHint] = "タンクとヒーラーに適用されます。適用するには募集の画面を更新してください。",
        [Str.IncludeDps] = "DPSのときも適用する(任意)",
        [Str.IncludeDpsHint] = "初期設定はオフです。オンにするとDPSも同じジョブの募集を避けます。",
        [Str.AvoidTwinSupports] = "タンクまたはヒーラーが同じジョブの募集を避ける",
        [Str.AvoidTwinSupportsHint] = "自分がDPSでも適用されます。アライアンスでは空きのある8人グループのみ対象です。",
        [Str.RulePaused] = "一時停止中: 現在のパーティにすでに同じジョブがいます。",
        [Str.Stats] = "確認した募集: 表示 {shown} 件、非表示 {hidden} 件",
        [Str.ResetStats] = "リセット",
        [Str.PartyHeader] = "パーティ",
        [Str.NotInParty] = "パーティに入っていません。",
        [Str.ColName] = "名前",
        [Str.ColJob] = "ジョブ",
        [Str.ColRole] = "ロール",
        [Str.ColWorld] = "ワールド",
        [Str.TwinWarning] = "パーティに自分と同じジョブの人がいます。",
        [Str.PrintParty] = "チャットにパーティを表示",
        [Str.AlertInChat] = "同じジョブの人がいたらチャットで知らせる",
        [Str.LanguageLabel] = "言語",
        [Str.RoleTank] = "タンク",
        [Str.RoleHealer] = "ヒーラー",
        [Str.RoleMelee] = "近接DPS",
        [Str.RoleRanged] = "遠隔DPS",
        [Str.RoleNone] = "-",
        [Str.ChatPartyHeader] = "[Twinless] パーティ ({count}人):",
        [Str.ChatPartyLine] = "[Twinless] {name} ({world}) - {job}",
        [Str.ChatAlert] = "[Twinless] あなたと同じジョブ ({job}): {names}",
        [Str.ChatFilterOn] = "[Twinless] フィルターをオンにしました。同じジョブの募集は非表示になります。",
        [Str.ChatFilterOff] = "[Twinless] フィルターをオフにしました。",
        [Str.ChatHelp] = "[Twinless] /twinless [on|off|party|config]",
        [Str.You] = "自分",
    };

    private static readonly IReadOnlyDictionary<Str, string> German = new Dictionary<Str, string>
    {
        [Str.Tagline] = "Keine Zwillinge in deiner Gruppe.",
        [Str.NotLoggedIn] = "Du bist nicht eingeloggt.",
        [Str.YourJob] = "Dein Job:",
        [Str.SearchHeader] = "Gruppensuche",
        [Str.FilterEnabled] = "Filter der Gruppensuche aktivieren",
        [Str.ScopeNote] = "Gilt für 8er-Gruppen und Allianzen (24). 4er-Gruppen werden ignoriert.",
        [Str.EnableFilter] = "Gruppen meiden, die meinen Job schon haben",
        [Str.EnableFilterHint] = "Gilt für Tanks und Heiler. Aktualisiere das Fenster der Gruppensuche, um es anzuwenden.",
        [Str.IncludeDps] = "Auch anwenden, wenn ich DPS bin (optional)",
        [Str.IncludeDpsHint] = "Standardmäßig aus. Wenn an, meiden auch DPS Gruppen mit demselben Job.",
        [Str.AvoidTwinSupports] = "Gruppen meiden, deren Tanks oder Heiler denselben Job haben",
        [Str.AvoidTwinSupportsHint] = "Gilt auch, wenn ich DPS bin. In Allianzen zählen nur 8er-Gruppen mit freiem Platz.",
        [Str.RulePaused] = "Pausiert: Deine aktuelle Gruppe hat bereits doppelte Jobs.",
        [Str.Stats] = "Gesehene Einträge: {shown} angezeigt, {hidden} ausgeblendet",
        [Str.ResetStats] = "Zurücksetzen",
        [Str.PartyHeader] = "Deine Gruppe",
        [Str.NotInParty] = "Du bist in keiner Gruppe.",
        [Str.ColName] = "Name",
        [Str.ColJob] = "Job",
        [Str.ColRole] = "Rolle",
        [Str.ColWorld] = "Welt",
        [Str.TwinWarning] = "Jemand in deiner Gruppe spielt denselben Job wie du.",
        [Str.PrintParty] = "Gruppe im Chat anzeigen",
        [Str.AlertInChat] = "Im Chat warnen, wenn jemand meinen Job hat",
        [Str.LanguageLabel] = "Sprache",
        [Str.RoleTank] = "Tank",
        [Str.RoleHealer] = "Heiler",
        [Str.RoleMelee] = "Nahkampf-DPS",
        [Str.RoleRanged] = "Fernkampf-DPS",
        [Str.RoleNone] = "-",
        [Str.ChatPartyHeader] = "[Twinless] Gruppe ({count}):",
        [Str.ChatPartyLine] = "[Twinless] {name} ({world}) - {job}",
        [Str.ChatAlert] = "[Twinless] Gleicher Job wie du ({job}): {names}",
        [Str.ChatFilterOn] = "[Twinless] Filter an: Gruppen mit meinem Job werden ausgeblendet.",
        [Str.ChatFilterOff] = "[Twinless] Filter aus.",
        [Str.ChatHelp] = "[Twinless] /twinless [on|off|party|config]",
        [Str.You] = "du",
    };

    private static readonly IReadOnlyDictionary<Str, string> French = new Dictionary<Str, string>
    {
        [Str.Tagline] = "Pas de jumeaux dans votre groupe.",
        [Str.NotLoggedIn] = "Vous n'êtes pas connecté.",
        [Str.YourJob] = "Votre job :",
        [Str.SearchHeader] = "Recherche de groupe",
        [Str.FilterEnabled] = "Activer le filtre de recherche de groupe",
        [Str.ScopeNote] = "S'applique aux groupes de 8 et aux alliances (24). Les groupes de 4 sont ignorés.",
        [Str.EnableFilter] = "Éviter les groupes qui ont déjà mon job",
        [Str.EnableFilterHint] = "S'applique aux tanks et aux soigneurs. Actualisez la fenêtre de recherche pour l'appliquer.",
        [Str.IncludeDps] = "Appliquer aussi quand je suis DPS (facultatif)",
        [Str.IncludeDpsHint] = "Désactivé par défaut. Activé, les DPS évitent aussi les groupes avec le même job.",
        [Str.AvoidTwinSupports] = "Éviter les groupes dont les tanks ou soigneurs ont le même job",
        [Str.AvoidTwinSupportsHint] = "S'applique même si je suis DPS. En alliance, seuls les groupes de 8 avec une place comptent.",
        [Str.RulePaused] = "En pause : votre groupe actuel a déjà des jobs en double.",
        [Str.Stats] = "Annonces vues : {shown} affichées, {hidden} masquées",
        [Str.ResetStats] = "Réinitialiser",
        [Str.PartyHeader] = "Votre groupe",
        [Str.NotInParty] = "Vous n'êtes dans aucun groupe.",
        [Str.ColName] = "Nom",
        [Str.ColJob] = "Job",
        [Str.ColRole] = "Rôle",
        [Str.ColWorld] = "Monde",
        [Str.TwinWarning] = "Quelqu'un de votre groupe joue le même job que vous.",
        [Str.PrintParty] = "Afficher le groupe dans le chat",
        [Str.AlertInChat] = "Avertir dans le chat si quelqu'un a mon job",
        [Str.LanguageLabel] = "Langue",
        [Str.RoleTank] = "Tank",
        [Str.RoleHealer] = "Soigneur",
        [Str.RoleMelee] = "DPS mêlée",
        [Str.RoleRanged] = "DPS à distance",
        [Str.RoleNone] = "-",
        [Str.ChatPartyHeader] = "[Twinless] Groupe ({count}) :",
        [Str.ChatPartyLine] = "[Twinless] {name} ({world}) - {job}",
        [Str.ChatAlert] = "[Twinless] Même job que vous ({job}) : {names}",
        [Str.ChatFilterOn] = "[Twinless] Filtre activé : les groupes avec mon job sont masqués.",
        [Str.ChatFilterOff] = "[Twinless] Filtre désactivé.",
        [Str.ChatHelp] = "[Twinless] /twinless [on|off|party|config]",
        [Str.You] = "vous",
    };

    private readonly Func<Language> language;

    /// <param name="language">Fornece o idioma atual; lido a cada chamada, então mudar na configuração vale na hora.</param>
    public Localizer(Func<Language> language) => this.language = language;

    /// <summary>Idiomas e suas tabelas, exposto para teste de completude.</summary>
    public static IReadOnlyDictionary<Language, IReadOnlyDictionary<Str, string>> Tables { get; } =
        new Dictionary<Language, IReadOnlyDictionary<Str, string>>
        {
            [Language.PortugueseBr] = PortugueseBr,
            [Language.English] = English,
            [Language.Japanese] = Japanese,
            [Language.German] = German,
            [Language.French] = French,
        };

    /// <summary>Texto simples.</summary>
    public string T(Str key) => Tables[language()][key];

    /// <summary>Texto com placeholders nomeados, ex.: <c>T(Str.ChatAlert, ("job", "WHM"), ("names", "Ana"))</c>.</summary>
    public string T(Str key, params (string Name, string Value)[] args)
    {
        var text = T(key);
        foreach (var (name, value) in args) text = text.Replace("{" + name + "}", value, StringComparison.Ordinal);
        return text;
    }

    /// <summary>Nome do papel no idioma atual.</summary>
    public string RoleName(JobRole role) => T(role switch
    {
        JobRole.Tank => Str.RoleTank,
        JobRole.Healer => Str.RoleHealer,
        JobRole.MeleeDps => Str.RoleMelee,
        JobRole.RangedDps => Str.RoleRanged,
        _ => Str.RoleNone,
    });

    /// <summary>Linhas de chat que descrevem o grupo, uma por membro, precedidas de um cabeçalho.</summary>
    public IReadOnlyList<string> DescribeParty(PartyReport report)
    {
        var lines = new List<string> { T(Str.ChatPartyHeader, ("count", report.Members.Count.ToString())) };
        lines.AddRange(report.Members.Select(m => T(
            Str.ChatPartyLine,
            ("name", m.Name),
            ("world", m.World),
            ("job", m.Job.Abbreviation))));
        return lines;
    }

    /// <summary>Aviso de quem tem o mesmo job do jogador, ou null se não há conflito.</summary>
    public string? DescribeTwins(PartyReport report)
    {
        if (!report.HasTwin) return null;
        return T(
            Str.ChatAlert,
            ("job", report.MyJob.Abbreviation),
            ("names", string.Join(", ", report.Twins.Select(t => t.Name))));
    }
}
