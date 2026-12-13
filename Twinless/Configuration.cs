using System;
using Dalamud.Configuration;
using Dalamud.Plugin;
using Twinless.Core;

namespace Twinless;

/// <summary>Configuração salva do plugin. Todo valor ajustável vive aqui, nunca fixo no código.</summary>
[Serializable]
public class Configuration : IPluginConfiguration
{
    [NonSerialized]
    private IDalamudPluginInterface? pluginInterface;

    public int Version { get; set; } = 0;

    /// <summary>Português é o padrão.</summary>
    public Language Language { get; set; } = Language.PortugueseBr;

    /// <summary>Chave geral do filtro do Party Finder.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Regra 1: evitar grupos que já têm o meu job (tanque/curandeiro).</summary>
    public bool AvoidMyJob { get; set; } = true;

    /// <summary>Opcional: a regra 1 também vale quando eu sou DPS.</summary>
    public bool IncludeDps { get; set; } = false;

    /// <summary>Regra 2: evitar grupos com tanques ou curandeiros do mesmo job, mesmo que eu seja DPS.</summary>
    public bool AvoidTwinSupports { get; set; } = true;

    public bool AlertInChat { get; set; } = true;

    /// <summary>Intervalo, em ms, entre leituras da lista de grupo (mínimo efetivo de 100).</summary>
    public int PartyPollMs { get; set; } = 500;

    public void Initialize(IDalamudPluginInterface pluginInterface) => this.pluginInterface = pluginInterface;

    public void Save() => pluginInterface?.SavePluginConfig(this);

    public FilterOptions ToFilterOptions() => new(Enabled, AvoidMyJob, IncludeDps, AvoidTwinSupports);
}
