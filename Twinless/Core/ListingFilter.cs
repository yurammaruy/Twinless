#nullable enable
using System.Collections.Generic;
using System.Threading;

namespace Twinless.Core;

/// <summary>Estado do jogador no momento de avaliar uma listagem.</summary>
/// <param name="MyJob">Job atual do jogador.</param>
/// <param name="PartyAlreadyHasTwins">
/// True se o jogador já está em um grupo formado em que há jobs idênticos. Nesse caso a regra 2 é pausada,
/// porque o grupo final terá repetição de qualquer jeito.
/// </param>
public sealed record FilterContext(JobInfo MyJob, bool PartyAlreadyHasTwins);

/// <summary>
/// Forma de uma listagem do Party Finder, já sem tipos do Dalamud.
/// </summary>
/// <param name="TotalSlots">Total de vagas (8 em Full Party, 24 em Alliance, 4 em Light Party).</param>
/// <param name="Parties">Quantidade de grupos recrutados (1 ou 3 nos conteúdos suportados).</param>
/// <param name="JobsPresent">Job (RowId de ClassJob) de cada vaga, 0 para vaga livre, em blocos de um grupo.</param>
public sealed record ListingShape(int TotalSlots, int Parties, IReadOnlyList<byte> JobsPresent)
{
    /// <summary>Tamanho de grupo suportado: Full Party e Alliance são formados por grupos de 8.</summary>
    public const int SupportedGroupSize = 8;

    /// <summary>Vagas por grupo, ou 0 se os números não fecham.</summary>
    public int GroupSize => Parties > 0 && TotalSlots % Parties == 0 ? TotalSlots / Parties : 0;

    /// <summary>True para Full Party (1 grupo de 8) e Alliance (3 grupos de 8). Light Party (4) fica de fora.</summary>
    public bool IsSupported => GroupSize == SupportedGroupSize && Parties is 1 or 3;
}

/// <summary>Decide se uma listagem do Party Finder deve aparecer para o jogador.</summary>
public static class ListingFilter
{
    /// <summary>
    /// True se a listagem deve continuar visível. A listagem só é escondida quando <b>todos</b> os grupos de 8
    /// que ainda têm vaga violam alguma regra ativa, ou seja, quando não há como o jogador cair num grupo bom.
    /// </summary>
    /// <remarks>
    /// Em Alliance, cada grupo de 8 é avaliado sozinho (um grupo ruim não contamina os outros).
    /// Na dúvida (listagem não suportada, dados incompletos, job desconhecido) a listagem continua visível.
    /// </remarks>
    /// <example>
    /// <code>
    /// var shape = new ListingShape(8, 1, new byte[] { 19, 21, 0, 0, 0, 0, 0, 0 });
    /// var show = ListingFilter.ShouldShow(options, context, shape, catalog);
    /// </code>
    /// </example>
    public static bool ShouldShow(FilterOptions options, FilterContext context, ListingShape shape, IJobCatalog catalog)
    {
        if (!options.Enabled || !shape.IsSupported) return true;

        var checkMyJob = options.AvoidMyJob && context.MyJob.IsKnown && context.MyJob.Role.IsInScope(options.IncludeDps);
        var checkTwins = options.AvoidTwinSupports && !context.PartyAlreadyHasTwins;
        if (!checkMyJob && !checkTwins) return true;

        var size = shape.GroupSize;
        var openGroups = 0;
        for (var group = 0; group < shape.Parties; group++)
        {
            var start = group * size;
            if (start + size > shape.JobsPresent.Count) return true;
            if (!HasFreeSlot(shape.JobsPresent, start, size)) continue;

            openGroups++;
            if (!IsBadGroup(shape.JobsPresent, start, size, checkMyJob ? context.MyJob.Id : 0, checkTwins, catalog)) return true;
        }

        return openGroups == 0;
    }

    private static bool HasFreeSlot(IReadOnlyList<byte> jobs, int start, int size)
    {
        for (var i = start; i < start + size; i++)
        {
            if (jobs[i] == 0) return true;
        }

        return false;
    }

    private static bool IsBadGroup(
        IReadOnlyList<byte> jobs,
        int start,
        int size,
        uint myJobId,
        bool checkTwins,
        IJobCatalog catalog)
    {
        var supports = checkTwins ? new HashSet<byte>() : null;
        for (var i = start; i < start + size; i++)
        {
            var id = jobs[i];
            if (id == 0) continue;
            if (myJobId != 0 && id == myJobId) return true;
            if (supports is not null && catalog.Get(id).Role.IsTankOrHealer() && !supports.Add(id)) return true;
        }

        return false;
    }
}

/// <summary>
/// Contadores de listagens processadas. Thread-safe: o evento do Party Finder e a janela
/// podem rodar em threads diferentes.
/// </summary>
public sealed class FilterStats
{
    private long shown;
    private long hidden;

    public long Shown => Interlocked.Read(ref shown);

    public long Hidden => Interlocked.Read(ref hidden);

    public void RecordShown() => Interlocked.Increment(ref shown);

    public void RecordHidden() => Interlocked.Increment(ref hidden);

    public void Reset()
    {
        Interlocked.Exchange(ref shown, 0);
        Interlocked.Exchange(ref hidden, 0);
    }
}
