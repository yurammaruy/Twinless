<div align="center">

<img src="assets/icon.png" width="128" alt="Twinless">

# Twinless

**Keine Zwillinge in deiner Gruppe.**

[![Release](https://img.shields.io/github/v/release/yurammaruy/Twinless?style=for-the-badge&color=2F4A8A)](https://github.com/yurammaruy/Twinless/releases/latest) [![Build](https://img.shields.io/github/actions/workflow/status/yurammaruy/Twinless/build.yml?style=for-the-badge)](https://github.com/yurammaruy/Twinless/actions) [![MIT](https://img.shields.io/github/license/yurammaruy/Twinless?style=for-the-badge&color=C9A04A)](LICENSE)

[Português](README.md) · [English](README.en.md) · [日本語](README.ja.md) · **Deutsch** · [Français](README.fr.md)

<img src="assets/cards/de.jpg" alt="Twinless" width="100%">

</div>

Zwei Paladine. Zwei Weißmagier. Eine Gruppe, die schon schlecht startet.
**Twinless blendet solche Gruppen in der Gruppensuche aus, bevor du auf Beitreten klickst.**

| ❌ Ohne Twinless | ✅ Mit Twinless |
|:--|:--|
| 🛡️ PLD + 🛡️ PLD | 🛡️ PLD + 🛡️ WAR |
| 💚 WHM + 💚 WHM | 💚 WHM + 💚 SCH |
| ⚠️ Unausgewogene Gruppe | 🎯 Abwechslungsreiche Gruppe |

## ✨ Was es macht

1. **Meidet deinen Job.** Du bist Tank oder Heiler? Gruppen, die deinen Job schon haben, verschwinden aus der Liste. Für DPS optional.
2. **Meidet doppelte Tanks und Heiler.** Gruppen, deren Tanks oder Heiler denselben Job haben, verschwinden ebenfalls, auch wenn du DPS bist.
3. **Zeigt deine Gruppe.** Name, Job, Rolle und Welt jedes Mitglieds, mit Chat-Hinweis, wenn jemand deinen Job spielt.

> [!NOTE]
> In einer Allianz wird jede 8er-Gruppe einzeln bewertet. Ein Eintrag wird nur ausgeblendet, wenn es keine passende Gruppe mit freiem Platz gibt; im Zweifel bleibt er sichtbar.

> [!TIP]
> Du bist schon in einer Gruppe mit doppelten Jobs? Dann pausiert die Regel für doppelte Tanks und Heiler, weil die fertige Gruppe ohnehin Dopplungen hat.

## 🎯 Wo es funktioniert

| Format | Plätze | Twinless |
|:--|:-:|:-:|
| 4er-Gruppe (Dungeons, Gildengefechte) | 4 | ❌ ignoriert |
| 8er-Gruppe (Prüfungen, Raids, Ultimates) | 8 | ✅ aktiv |
| Allianz (Standard) | 24 (3×8) | ✅ aktiv |
| Allianz (Chaotisch) | 24 (3×8) | ✅ aktiv |

## 📥 Installation in 3 Schritten

1. Im Spiel `/xlsettings` → Reiter **Experimental** → **Custom Plugin Repositories**.
2. Füge die Adresse unten ein, setze **Enabled** und speichere:

   ```
   https://github.com/yurammaruy/Twinless/releases/latest/download/repo.json
   ```

3. Mit `/xlplugins` unter *All Plugins* **Twinless** suchen und installieren. Öffnen mit `/twinless`.

## ⌨️ Befehle

| Befehl | Wirkung |
|:--|:--|
| `/twinless` | Öffnet oder schließt das Fenster |
| `/twinless on` · `/twinless off` | Schaltet den Filter der Gruppensuche ein oder aus |
| `/twinless party` | Zeigt deine Gruppe im Chat |
| `/twinless config` | Einstellungen (Sprache, Chat-Hinweis) |

Aktualisiere nach einer Änderung das Fenster der Gruppensuche.

## 🌍 Sprachen

Die Oberfläche gibt es auf **Português** (Standard), **English**, **日本語**, **Deutsch** und **Français**. Wechsel mit `/twinless config`.

## ❓ Kurze Fragen

<details>
<summary><b>Tritt es Gruppen von selbst bei?</b></summary>

Nein. Es blendet Einträge nur ein oder aus; auf Beitreten klickst du.

</details>

<details>
<summary><b>Funktioniert es im Inhaltsfinder (Duty Finder)?</b></summary>

Dort stellt der Server die Gruppe zusammen, das kann das Plugin nicht beeinflussen. Es warnt dich im Chat, sobald die Gruppe steht.

</details>

<details>
<summary><b>Zählen Gladiator und Paladin als derselbe Job?</b></summary>

Nein. Verglichen wird der exakte Job.

</details>

<details>
<summary><b>Ist es offiziell?</b></summary>

Nein. Dalamud und Plugins von Drittanbietern werden von Square Enix nicht unterstützt. Nutzung auf eigene Gefahr.

</details>

---

<div align="center">

[Português](README.md) · [English](README.en.md) · [日本語](README.ja.md) · **Deutsch** · [Français](README.fr.md)

<sub>MIT-Lizenz · Für die FFXIV-Community</sub>

</div>
