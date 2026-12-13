#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace Twinless.Core;

/// <summary>Resultado da análise de um grupo, do ponto de vista do próprio jogador.</summary>
/// <param name="Members">Membros ordenados por papel (tanque, curandeiro, melee, ranged) e nome.</param>
/// <param name="Twins">Outros membros com o mesmo job do jogador (vazio se o job está fora do escopo).</param>
/// <param name="MyJob">Job do jogador neste grupo, ou <see cref="JobInfo.Unknown"/>.</param>
/// <param name="HasDuplicateJobs">
/// True se o grupo tem dois membros com o mesmo job, em qualquer papel. Independe do escopo e é
/// usado para pausar a regra 2 do filtro (grupo já formado com jobs repetidos).
/// </param>
public sealed record PartyReport(
    IReadOnlyList<PartyMemberInfo> Members,
    IReadOnlyList<PartyMemberInfo> Twins,
    JobInfo MyJob,
    bool HasDuplicateJobs)
{
    /// <summary>Relatório de quem não está em grupo nenhum.</summary>
    public static PartyReport Empty { get; } =
        new(EmptyList<PartyMemberInfo>.List, EmptyList<PartyMemberInfo>.List, JobInfo.Unknown, false);

    public bool HasTwin => Twins.Count > 0;

    /// <summary>
    /// Chave estável do conflito atual; vazia se não há. Serve para avisar só quando o conflito muda,
    /// e não a cada leitura.
    /// </summary>
    public string TwinKey => HasTwin
        ? $"{MyJob.Id}:{string.Join(",", Twins.Select(t => t.Name).OrderBy(n => n, StringComparer.Ordinal))}"
        : string.Empty;

    /// <summary>True se o membro tem o mesmo job do jogador e isso conta como conflito.</summary>
    public bool IsTwin(PartyMemberInfo member) => Twins.Contains(member);
}

/// <summary>Analisa a composição de um grupo em relação ao jogador.</summary>
public static class PartyAnalyzer
{
    /// <summary>
    /// Ordena os membros e aponta quem tem o mesmo job do jogador.
    /// </summary>
    /// <param name="members">
    /// Membros do <b>grupo do jogador</b> (os 8 dele, mesmo numa Alliance), incluindo o próprio (<c>IsSelf</c>).
    /// </param>
    /// <param name="includeDps">Se true, o conflito também vale quando o jogador é DPS.</param>
    /// <param name="applies">False quando o conteúdo não é suportado (Light Party): nenhum conflito é apontado.</param>
    /// <example>
    /// <code>
    /// var report = PartyAnalyzer.Analyze(members, includeDps: false, applies: true);
    /// if (report.HasTwin) { /* avisar */ }
    /// </code>
    /// </example>
    public static PartyReport Analyze(IEnumerable<PartyMemberInfo> members, bool includeDps, bool applies = true)
    {
        var sorted = members
            .OrderBy(m => m.Job.Role.SortOrder())
            .ThenBy(m => m.Job.Id)
            .ThenBy(m => m.Name, StringComparer.Ordinal)
            .ToList();

        if (sorted.Count == 0) return PartyReport.Empty;

        var hasDuplicates = sorted.Where(m => m.Job.IsKnown).GroupBy(m => m.Job.Id).Any(g => g.Count() > 1);
        var me = sorted.FirstOrDefault(m => m.IsSelf);
        if (me is null || !me.Job.IsKnown)
            return new PartyReport(sorted, EmptyList<PartyMemberInfo>.List, JobInfo.Unknown, hasDuplicates);

        var inScope = applies && me.Job.Role.IsInScope(includeDps);
        var twins = inScope
            ? sorted.Where(m => !m.IsSelf && m.Job.Id == me.Job.Id).ToList()
            : new List<PartyMemberInfo>();
        return new PartyReport(sorted, twins, me.Job, hasDuplicates);
    }
}
