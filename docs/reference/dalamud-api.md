# Referência fixada e registro de verificação (Dalamud)

Este arquivo existe para que ninguém (humano ou agente) afirme uma API do Dalamud "de memória".
Cada item diz **como foi verificado**. Registro feito em 2026-12-12 contra a branch `master` do Dalamud.

## Verificado lendo o código-fonte

| O que o plugin usa | Onde foi lido |
|---|---|
| `IPartyFinderGui.ReceiveListing`: evento por listagem; "não pode modificar listagens, mas pode escondê-las" | `goatcorp/Dalamud` → `Dalamud/Plugin/Services/IPartyFinderGui.cs` |
| `IPartyFinderListingEventArgs.Visible { get; set; }` | `…/Game/Gui/PartyFinder/Types/PartyFinderListingEventArgs.cs` |
| `IPartyFinderListing.SlotsAvailable` (total de vagas), `Parties` (grupos recrutados) | `…/Types/PartyFinderListing.cs` |
| `IPartyFinderListing.RawJobsPresent` (`IReadOnlyCollection<byte>`, RowIds de ClassJob; slot vazio = 0), `JobsPresent`, `Slots`, `SearchArea` | `…/Types/PartyFinderListing.cs` |
| `IPartyList` (`Length`, enumerável de `IPartyMember`) | `…/Plugin/Services/IPartyList.cs` |
| `IPartyMember`: `EntityId`, `Name` (SeString), `World`, `ClassJob` (`RowRef<ClassJob>`) | `…/Game/ClientState/Party/PartyMember.cs` |
| `IPlayerState`: `IsLoaded`, `EntityId`, `ClassJob` | `…/Plugin/Services/IPlayerState.cs` |
| `JobFlags` do Party Finder **não** usa o RowId de ClassJob (Paladino é o bit 8, mas ClassJob 19) | `…/Types/JobFlags.cs` |
| `ContentMemberType` tem `MembersPerParty`, `TanksPerParty`, `HealersPerParty`; `ContentFinderCondition.ContentMemberType`; `TerritoryType.ContentFinderCondition` | `xivdev/EXDSchema` |
| Planilha `ClassJob` tem `Name`, `Abbreviation`, `Role`, `ClassJobParent` | `xivdev/EXDSchema` → `ClassJob.yml` |
| Convenções atuais: `Dalamud.NET.Sdk/15.0.0`, manifesto vindo do `.csproj`, `Dalamud.Bindings.ImGui`, `GetExcelSheet<T>().TryGetRow`, `RowRef.IsValid`/`.Value`, `DALAMUD_HOME` | `goatcorp/SamplePlugin` (`SamplePlugin.csproj`, `Plugin.cs`, `MainWindow.cs`, `README.md`) |

## Não verificado (conferir ao compilar e testar no jogo)

- **Tamanho dos arrays de uma listagem de Alliance.** Não consegui ler a estrutura do pacote. O filtro só esconde se conseguir ver os 3 grupos de 8 (`JobsPresent` com 24 posições); com menos dados, a listagem fica visível.
- Se `IPartyList` enumera só o grupo do próprio jogador numa Alliance (o código assume que sim, e que os outros dois grupos ficam em `AllianceListAddress`).
- `IClientState.TerritoryType`, `Window.PreDraw/PostDraw`, `ImGui.PushStyleColor/PopStyleColor/BeginGroup/Image` e `ITextureProvider.GetFromFile(...).GetWrapOrDefault()` (este último, do SamplePlugin).
- Se o Dalamud renderiza os glifos japoneses na fonte padrão do ImGui.
- Se a listagem de Party Finder traz `0` para vaga livre em Alliance.
- Significado numérico de `ClassJob.Role` (1 tanque, 2 corpo a corpo, 3 à distância, 4 curandeiro). É convenção da comunidade. Se estiver errado, só os rótulos de papel e o modo "só tanque/curandeiro" são afetados.
- Assinaturas exatas usadas na camada Dalamud: `IChatGui.Print(string)`, `IFramework.Update`, `IPluginLog.Error(Exception, string)`, `IDalamudPluginInterface.UiBuilder.{Draw,OpenMainUi,OpenConfigUi}`, `ICommandManager.AddHandler/RemoveHandler`.
- Injeção de serviços pelo construtor do plugin (padrão conhecido, mas o SamplePlugin atual usa propriedades estáticas).
- Sobrecargas de `ImGui.RadioButton`, `BeginTable`, `TableSetupColumn`, `TextColored` em `Dalamud.Bindings.ImGui`.
- `ReadOnlySeString.ToString()` devolver só o texto de `Name`/`Abbreviation`/`World.Name`.
- `Dalamud.NET.Sdk` gerar `latest.zip` em Release (o `DalamudPackager` tem `MakeZip`, padrão `false`; não ficou claro se o SDK liga). O workflow falha com mensagem clara se não achar o zip.
- URL de download da distribuição do Dalamud usada pelo CI e a versão do .NET que o SDK 15 exige.
- Formato do `repo.json` (campos gerados pelo workflow a partir do manifesto dentro do zip).

## Comportamento do jogo que só dá para saber testando

- Se o Party Finder reenvia as listagens ao reabrir/atualizar a janela (o plugin assume que sim; trocar o modo só vale na próxima atualização).
- Se a listagem do próprio jogador aparece em `RawJobsPresent` de outras listagens de formas inesperadas.
- Como classe base e job (ex.: Gladiador e Paladino) contam. O plugin compara o RowId exato, então GLA e PLD são tratados como diferentes.

## Regimento aplicado (do arquivo `dev.rules.json` enviado)

Aplicado: CDS-002 (valores em configuração), CDS-003/009 (interfaces e injeção), CDS-004 (sem singleton de domínio), CDS-005 (dependência `Core` ← serviços ← janelas), CDS-006 (métodos curtos), CDS-013 (esta referência), CDS-015 (`Dispose` desfaz tudo), CNT-005/006 (textos localizáveis, ≤120 caracteres), VCS-001 (Conventional Commits).
Não aplicado por desproporção ao tamanho do projeto: papéis de estúdio, histórias/épicos, ADRs, GDD e evidências de QA.
