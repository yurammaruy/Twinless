<p align="center">
  <img src="assets/icon.png" width="128" alt="Twinless">
</p>

# Twinless

Plugin de [Dalamud](https://dalamud.dev) para FINAL FANTASY XIV: **sem gêmeos no seu grupo.**

![Twinless](assets/banner.png)

> Aviso: Dalamud e plugins de terceiros não são suportados oficialmente pela Square Enix. Use por sua conta e risco.

## Onde funciona

| Formação | Vagas | Twinless |
|---|---|---|
| Light Party (dungeons, guildhests) | 4 | ignorada |
| **Full Party** (trials, raids, ultimates) | 8 | **ativo** |
| **Alliance (padrão)** | 24 (3 grupos de 8: 1 tanque, 2 curandeiros, 5 DPS) | **ativo** |
| **Alliance (Chaotic)** | 24 (3 grupos de 8: 2 tanques, 2 curandeiros, 4 DPS) | **ativo** |

Em Alliance, o plugin sempre olha **um grupo de 8 por vez**: o seu grupo (lista de membros) ou, no Party Finder, cada grupo de 8 que ainda tem vaga. Um grupo ruim não contamina os outros dois.

## O que faz

Duas regras para o Party Finder (as listagens ruins são **escondidas**; você continua clicando em "Participar" sozinho):

1. **Evitar grupos que já têm o meu job**, quando eu sou **tanque ou curandeiro**. Para DPS essa regra é **opcional** (desligada por padrão).
2. **Evitar grupos cujos tanques ou curandeiros repetem o mesmo job** (dois Paladinos, duas Mestres Brancas...), **mesmo que eu seja DPS**.

Uma listagem só some quando **não existe nenhum grupo de 8 com vaga em que você cairia bem**. Na dúvida (dados incompletos, job desconhecido), ela continua visível.

**Exceção:** se você já está numa party formada **e ela já tem jobs repetidos**, a regra 2 fica pausada (o grupo final terá repetição de qualquer jeito). A regra 1 continua valendo.

Além disso:

- Janela com o seu job e a lista do seu grupo (nome, job, papel, mundo), com destaque em vermelho para quem tem o seu job.
- Aviso no chat quando alguém do seu grupo tem o mesmo job que você (dentro das regras acima).

### O que NÃO faz (de propósito)

- **Não entra em grupos sozinho.** Só mostra ou esconde.
- **Não muda quem o Duty Finder (fila automática) escolhe.** A formação ali é feita pelo servidor; o Twinless só avisa depois que o grupo se forma.
- Compara o **job exato**: Gladiador e Paladino contam como jobs diferentes.

## Idiomas

Português (padrão), English, 日本語, Deutsch e Français. Troque em `/twinless config`.

## Comandos

| Comando | Efeito |
|---|---|
| `/twinless` | Abre ou fecha a janela principal |
| `/twinless on` / `off` | Liga ou desliga o filtro do Party Finder |
| `/twinless party` | Escreve o seu grupo no chat |
| `/twinless config` | Abre as configurações (idioma, aviso no chat) |

Depois de mudar uma opção, **atualize a janela do Party Finder** para valer.

## Instalar (repositório próprio)

1. No jogo: `/xlsettings` → **Experimental** → **Custom Plugin Repositories**.
2. Cole `https://github.com/yurammaruy/Twinless/releases/latest/download/repo.json`, marque **Enabled** e salve.
3. `/xlplugins` → **All Plugins** → instale **Twinless**.

## Desenvolver

Pré-requisitos: XIVLauncher + FFXIV + Dalamud já executados uma vez, e o SDK do .NET. (Se o Dalamud estiver em outra pasta, defina `DALAMUD_HOME`.)

```
Twinless/          plugin (Plugin.cs, Configuration.cs)
  Core/            lógica pura, sem Dalamud (regras do filtro, análise do grupo, textos)
  Services/        ponte com o Dalamud (Party Finder, lista de grupo, dados do jogo)
  Windows/         interface ImGui e tema
Twinless.Tests/    testes do Core, sem dependências externas
assets/            icon.png (512 px, usado no plugin), icon-source.png e banner.png (originais)
docs/reference/    o que foi verificado e o que ainda não foi (leia antes de mexer em APIs)
```

1. Abra `Twinless/Twinless.csproj` no Rider ou Visual Studio e compile (Debug).
2. No jogo: `/xlsettings` → **Experimental** → **Dev Plugin Locations** → adicione o caminho completo do `Twinless.dll`.
3. `/xlplugins` → **Dev Tools** → **Installed Dev Plugins** → ative o Twinless.

Testes do Core (não precisam do jogo nem do Dalamud):

```
dotnet run --project Twinless.Tests
```

## Publicar com o GitHub Desktop

**Primeira vez**

1. **File → Add local repository…** e escolha a pasta `Twinless` (se pedir, clique em *create a repository*).
2. Escreva a mensagem do commit (ex.: `feat: primeira versão do Twinless`) e clique em **Commit to main**.
3. **Publish repository** → conta `yurammaruy`, nome `Twinless`, desmarque *Keep this code private* se quiser público.

**Cada versão nova**

1. Atualize o `CHANGELOG.md` e, se quiser, o `<Version>` no `Twinless/Twinless.csproj`.
2. Commit e **Push origin**.
3. Aba **History** → clique com o botão direito no último commit → **Create Tag…** → `v0.1.1` (uma tag nova a cada versão; não reutilize uma tag que já falhou) → **Push origin** de novo (o GitHub Desktop envia a tag).
4. Na aba **Actions** do repositório, o fluxo `build` roda os testes, compila e cria o **Release** com `latest.zip` e `repo.json`.

Commits seguem [Conventional Commits](https://www.conventionalcommits.org/pt-br/) (`feat:`, `fix:`, `docs:`, `test:`, `refactor:`, `chore:`).

## Imagens

| Arquivo | Uso |
|---|---|
| `assets/banner.png` | arte original, sem recompressão (banner do README) |
| `assets/icon-source.png` | recorte quadrado 1024×1024 da arte, sem perdas |
| `assets/icon.png` | ícone de uso, 512×512 (PNG sem perdas, reamostragem Lanczos), mostrado no plugin e no `repo.json` |
| `assets/social-preview.jpg` | **cartão social** 1280×640 (436 KB, abaixo do limite de 1 MB do GitHub) |
| `assets/social-preview-full.png` | mesmo cartão em PNG, só como referência (passa de 1 MB, o GitHub não aceita) |
| `assets/alt/icon-pixel-source.png` | ícone anterior (arte pixelada), guardado caso queira voltar |

**Para ativar o cartão social:** no GitHub, **Settings → General → Social preview → Edit → Upload an image** e escolha `assets/social-preview.jpg`. Essa configuração fica no site, não no repositório.

Se trocar a arte, gere o `icon.png` de novo a partir do `icon-source.png`.

## English (short)

Twinless is for Full Party (8) and Alliance (24) content. In the Party Finder it hides listings that already have your job (tanks and healers; DPS optional) and listings whose tanks or healers share a job, even if you are a DPS. In an Alliance only the 8-player groups with room are considered. The second rule pauses if your pre-made party already has repeated jobs. It never joins groups for you. Commands: `/twinless`, `on`, `off`, `party`, `config`. UI languages: Português (default), English, 日本語, Deutsch, Français.
