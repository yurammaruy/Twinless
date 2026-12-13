using System.Collections.Concurrent;
using System.Globalization;
using Dalamud.Plugin.Services;
using Twinless.Core;
using Lumina.Excel.Sheets;

namespace Twinless.Services;

/// <summary>
/// Resolve jobs a partir da planilha ClassJob do próprio jogo, então nomes, abreviações e papéis
/// acompanham o idioma do cliente e jobs novos funcionam sem atualizar o plugin.
/// </summary>
public sealed class GameJobCatalog(IDataManager dataManager) : IJobCatalog
{
    private readonly ConcurrentDictionary<uint, JobInfo> cache = new();

    public JobInfo Get(uint jobId)
    {
        if (jobId == 0) return JobInfo.Unknown;
        if (cache.TryGetValue(jobId, out var cached)) return cached;

        var sheet = dataManager.GetExcelSheet<ClassJob>();
        if (!sheet.TryGetRow(jobId, out var row))
        {
            // Não guarda no cache: a planilha pode ainda não estar pronta na primeira leitura.
            return new JobInfo(jobId, $"#{jobId}", $"Job {jobId}", JobRole.None);
        }

        var info = new JobInfo(
            jobId,
            row.Abbreviation.ToString(),
            CultureInfo.CurrentCulture.TextInfo.ToTitleCase(row.Name.ToString()),
            JobRoleExtensions.FromGameRole(row.Role));
        cache[jobId] = info;
        return info;
    }
}

/// <summary>Job atual do personagem logado, já resolvido.</summary>
public sealed class PlayerJobProvider(IPlayerState playerState, IJobCatalog catalog)
{
    public JobInfo Current =>
        !playerState.IsLoaded || !playerState.ClassJob.IsValid
            ? JobInfo.Unknown
            : catalog.Get(playerState.ClassJob.RowId);
}
