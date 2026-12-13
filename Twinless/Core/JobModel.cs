#nullable enable
using System.Collections.Generic;

namespace Twinless.Core;

/// <summary>
/// Papel de um job dentro de um grupo. Os valores 1..4 seguem a coluna <c>Role</c> da planilha
/// ClassJob do jogo; qualquer outro valor (ofícios, coletores, jobs futuros) vira <see cref="None"/>.
/// </summary>
/// <remarks>NÃO VERIFICADO EM JOGO: o significado numérico 1..4 vem de convenção da comunidade, não do código do Dalamud.</remarks>
public enum JobRole : byte
{
    None = 0,
    Tank = 1,
    MeleeDps = 2,
    RangedDps = 3,
    Healer = 4,
}

/// <summary>Conversões e ordenação de <see cref="JobRole"/>.</summary>
public static class JobRoleExtensions
{
    /// <summary>Converte o valor bruto da planilha do jogo; fora de 1..4 vira <see cref="JobRole.None"/>.</summary>
    public static JobRole FromGameRole(int raw) => raw is >= 1 and <= 4 ? (JobRole)raw : JobRole.None;

    /// <summary>True para tanques e curandeiros.</summary>
    public static bool IsTankOrHealer(this JobRole role) => role is JobRole.Tank or JobRole.Healer;

    /// <summary>True para os papéis de DPS (corpo a corpo e à distância).</summary>
    public static bool IsDps(this JobRole role) => role is JobRole.MeleeDps or JobRole.RangedDps;

    /// <summary>
    /// True se o papel entra na regra "evitar o mesmo job". Tanque e curandeiro sempre entram;
    /// DPS só se <paramref name="includeDps"/>; papel desconhecido nunca entra.
    /// </summary>
    public static bool IsInScope(this JobRole role, bool includeDps) =>
        role is JobRole.Tank or JobRole.Healer || (includeDps && role.IsDps());

    /// <summary>Ordem de exibição, igual à lista de grupo do jogo: tanque, curandeiro, corpo a corpo, à distância.</summary>
    public static int SortOrder(this JobRole role) => role switch
    {
        JobRole.Tank => 0,
        JobRole.Healer => 1,
        JobRole.MeleeDps => 2,
        JobRole.RangedDps => 3,
        _ => 4,
    };
}

/// <summary>Um job (ou classe) como o plugin o enxerga. <see cref="Id"/> é o RowId da planilha ClassJob.</summary>
public readonly record struct JobInfo(uint Id, string Abbreviation, string Name, JobRole Role)
{
    /// <summary>Job ainda não resolvido (Id 0): jogador deslogado ou slot vazio.</summary>
    public static JobInfo Unknown => new(0, "???", "Unknown", JobRole.None);

    /// <summary>True se o job tem um Id real.</summary>
    public bool IsKnown => Id != 0;
}

/// <summary>Resolve um RowId de ClassJob em <see cref="JobInfo"/>. Implementado sobre os dados do jogo no plugin.</summary>
public interface IJobCatalog
{
    JobInfo Get(uint jobId);
}

/// <summary>Membro de um grupo. <paramref name="World"/> pode ser vazio se o jogo não informar.</summary>
public sealed record PartyMemberInfo(string Name, string World, JobInfo Job, bool IsSelf);

/// <summary>Opções que decidem quando o plugin age.</summary>
/// <param name="Enabled">Chave geral do filtro do Party Finder.</param>
/// <param name="AvoidMyJob">Regra 1: evitar grupos que já têm o job do jogador (tanque/curandeiro).</param>
/// <param name="IncludeDps">Opcional: faz a regra 1 valer também quando o jogador é DPS.</param>
/// <param name="AvoidTwinSupports">Regra 2: evitar grupos cujos tanques ou curandeiros repetem o mesmo job, qualquer que seja o job do jogador.</param>
public sealed record FilterOptions(bool Enabled, bool AvoidMyJob, bool IncludeDps, bool AvoidTwinSupports);

/// <summary>Atalho para listas somente-leitura vazias.</summary>
internal static class EmptyList<T>
{
    public static readonly IReadOnlyList<T> List = System.Array.Empty<T>();
}
