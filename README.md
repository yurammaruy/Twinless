<div align="center">

<img src="assets/icon.png" width="128" alt="Twinless">

# Twinless

**Sem gêmeos na sua party.**

[![Release](https://img.shields.io/github/v/release/yurammaruy/Twinless?style=for-the-badge&color=2F4A8A)](https://github.com/yurammaruy/Twinless/releases/latest) [![Build](https://img.shields.io/github/actions/workflow/status/yurammaruy/Twinless/build.yml?style=for-the-badge)](https://github.com/yurammaruy/Twinless/actions) [![MIT](https://img.shields.io/github/license/yurammaruy/Twinless?style=for-the-badge&color=C9A04A)](LICENSE)

**Português** · [English](README.en.md) · [日本語](README.ja.md) · [Deutsch](README.de.md) · [Français](README.fr.md)

<img src="assets/cards/pt.jpg" alt="Twinless" width="100%">

</div>

Dois Paladinos. Dois Mestres Brancos. Uma party que já começou mal.
**O Twinless esconde esses grupos do Party Finder antes de você clicar em Participar.**

| ❌ Sem o Twinless | ✅ Com o Twinless |
|:--|:--|
| 🛡️ PLD + 🛡️ PLD | 🛡️ PLD + 🛡️ WAR |
| 💚 WHM + 💚 WHM | 💚 WHM + 💚 SCH |
| ⚠️ Party desbalanceada | 🎯 Party variada |

## ✨ O que ele faz

1. **Evita o seu job.** Você é tanque ou curandeiro? Os grupos que já têm o seu job somem da lista. Para DPS, é opcional.
2. **Evita tanks e healers gêmeos.** Grupos cujos tanques ou curandeiros repetem o mesmo job também somem, mesmo que você seja DPS.
3. **Mostra o seu grupo.** Nome, job, papel e mundo de cada membro, com aviso no chat quando alguém joga o mesmo job que você.

> [!NOTE]
> Em Alliance, cada grupo de 8 é avaliado sozinho. Uma listagem só some quando não existe nenhum grupo com vaga que preste; na dúvida, ela continua visível.

> [!TIP]
> Já está numa party com jobs repetidos? A regra dos tanks e healers gêmeos fica pausada, porque o grupo final terá repetição de qualquer jeito.

## 🎯 Onde funciona

| Formação | Vagas | Twinless |
|:--|:-:|:-:|
| Light Party (dungeons, guildhests) | 4 | ❌ ignorada |
| Full Party (trials, raids, ultimates) | 8 | ✅ ativo |
| Alliance (padrão) | 24 (3×8) | ✅ ativo |
| Alliance (Chaotic) | 24 (3×8) | ✅ ativo |

## 📥 Instalação em 3 passos

1. No jogo, digite `/xlsettings` → aba **Experimental** → **Custom Plugin Repositories**.
2. Cole o endereço abaixo, marque **Enabled** e salve:

   ```
   https://github.com/yurammaruy/Twinless/releases/latest/download/repo.json
   ```

3. Digite `/xlplugins`, procure **Twinless** em *All Plugins* e instale. Abra com `/twinless`.

## ⌨️ Comandos

| Comando | Efeito |
|:--|:--|
| `/twinless` | Abre ou fecha a janela |
| `/twinless on` · `/twinless off` | Liga ou desliga o filtro do Party Finder |
| `/twinless party` | Escreve o seu grupo no chat |
| `/twinless config` | Configurações (idioma, aviso no chat) |

Depois de mudar uma opção, atualize a janela do Party Finder.

## 🌍 Idiomas

A interface vem em **Português** (padrão), **English**, **日本語**, **Deutsch** e **Français**. Troque em `/twinless config`.

## ❓ Perguntas rápidas

<details>
<summary><b>Ele entra em grupos sozinho?</b></summary>

Não. Ele só mostra ou esconde listagens; quem clica em Participar é você.

</details>

<details>
<summary><b>Funciona na fila automática (Duty Finder)?</b></summary>

Não consegue escolher quem entra: o servidor forma o grupo. O Twinless avisa no chat depois que o grupo se forma.

</details>

<details>
<summary><b>Gladiador e Paladino contam como o mesmo job?</b></summary>

Não. O plugin compara o job exato.

</details>

<details>
<summary><b>É oficial?</b></summary>

Não. Dalamud e plugins de terceiros não são suportados pela Square Enix. Use por sua conta e risco.

</details>

---

<div align="center">

**Português** · [English](README.en.md) · [日本語](README.ja.md) · [Deutsch](README.de.md) · [Français](README.fr.md)

<sub>Licença MIT · Feito para a comunidade de FFXIV</sub>

</div>
