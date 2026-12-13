<div align="center">

<img src="assets/icon.png" width="128" alt="Twinless">

# Twinless

**No twins in your party.**

[![Release](https://img.shields.io/github/v/release/yurammaruy/Twinless?style=for-the-badge&color=2F4A8A)](https://github.com/yurammaruy/Twinless/releases/latest) [![Build](https://img.shields.io/github/actions/workflow/status/yurammaruy/Twinless/build.yml?style=for-the-badge)](https://github.com/yurammaruy/Twinless/actions) [![MIT](https://img.shields.io/github/license/yurammaruy/Twinless?style=for-the-badge&color=C9A04A)](LICENSE)

[Português](README.md) · **English** · [日本語](README.ja.md) · [Deutsch](README.de.md) · [Français](README.fr.md)

<img src="assets/cards/en.jpg" alt="Twinless" width="100%">

</div>

Two Paladins. Two White Mages. A party that started badly before the first pull.
**Twinless hides those groups from the Party Finder before you click Join.**

| ❌ Without Twinless | ✅ With Twinless |
|:--|:--|
| 🛡️ PLD + 🛡️ PLD | 🛡️ PLD + 🛡️ WAR |
| 💚 WHM + 💚 WHM | 💚 WHM + 💚 SCH |
| ⚠️ Unbalanced party | 🎯 Varied party |

## ✨ What it does

1. **Avoids your job.** Playing a tank or healer? Groups that already have your job disappear from the list. For DPS it is optional.
2. **Avoids twin tanks and healers.** Groups whose tanks or healers share the same job also disappear, even if you are a DPS.
3. **Shows your party.** Name, job, role and world of every member, with a chat warning when someone plays the same job as you.

> [!NOTE]
> In an Alliance, each 8-player group is judged on its own. A listing is only hidden when there is no decent group with room left; when in doubt, it stays visible.

> [!TIP]
> Already in a party with repeated jobs? The twin tank/healer rule pauses, because the final group will have repeats anyway.

## 🎯 Where it works

| Format | Slots | Twinless |
|:--|:-:|:-:|
| Light Party (dungeons, guildhests) | 4 | ❌ ignored |
| Full Party (trials, raids, ultimates) | 8 | ✅ active |
| Alliance (standard) | 24 (3×8) | ✅ active |
| Alliance (Chaotic) | 24 (3×8) | ✅ active |

## 📥 Install in 3 steps

1. In game, type `/xlsettings` → **Experimental** tab → **Custom Plugin Repositories**.
2. Paste the address below, tick **Enabled** and save:

   ```
   https://github.com/yurammaruy/Twinless/releases/latest/download/repo.json
   ```

3. Type `/xlplugins`, find **Twinless** under *All Plugins* and install it. Open it with `/twinless`.

## ⌨️ Commands

| Command | Effect |
|:--|:--|
| `/twinless` | Opens or closes the window |
| `/twinless on` · `/twinless off` | Turns the Party Finder filter on or off |
| `/twinless party` | Prints your party in chat |
| `/twinless config` | Settings (language, chat warning) |

After changing an option, refresh the Party Finder window.

## 🌍 Languages

The interface comes in **Português** (default), **English**, **日本語**, **Deutsch** and **Français**. Switch with `/twinless config`.

## ❓ Quick questions

<details>
<summary><b>Does it join groups by itself?</b></summary>

No. It only shows or hides listings; you are the one who clicks Join.

</details>

<details>
<summary><b>Does it work with the Duty Finder queue?</b></summary>

It cannot choose who joins: the server forms the group. Twinless warns you in chat once the group is formed.

</details>

<details>
<summary><b>Do Gladiator and Paladin count as the same job?</b></summary>

No. The plugin compares the exact job.

</details>

<details>
<summary><b>Is it official?</b></summary>

No. Dalamud and third-party plugins are not supported by Square Enix. Use at your own risk.

</details>

---

<div align="center">

[Português](README.md) · **English** · [日本語](README.ja.md) · [Deutsch](README.de.md) · [Français](README.fr.md)

<sub>MIT License · Made for the FFXIV community</sub>

</div>
