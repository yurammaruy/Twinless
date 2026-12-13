<div align="center">

<img src="assets/icon.png" width="128" alt="Twinless">

# Twinless

**Pas de jumeaux dans votre groupe.**

[![Release](https://img.shields.io/github/v/release/yurammaruy/Twinless?style=for-the-badge&color=2F4A8A)](https://github.com/yurammaruy/Twinless/releases/latest) [![Build](https://img.shields.io/github/actions/workflow/status/yurammaruy/Twinless/build.yml?style=for-the-badge)](https://github.com/yurammaruy/Twinless/actions) [![MIT](https://img.shields.io/github/license/yurammaruy/Twinless?style=for-the-badge&color=C9A04A)](LICENSE)

[Português](README.md) · [English](README.en.md) · [日本語](README.ja.md) · [Deutsch](README.de.md) · **Français**

<img src="assets/cards/fr.jpg" alt="Twinless" width="100%">

</div>

Deux Paladins. Deux Mages blancs. Un groupe qui commence mal.
**Twinless masque ces groupes dans la recherche de groupe avant que vous ne cliquiez sur Rejoindre.**

| ❌ Sans Twinless | ✅ Avec Twinless |
|:--|:--|
| 🛡️ PLD + 🛡️ PLD | 🛡️ PLD + 🛡️ WAR |
| 💚 WHM + 💚 WHM | 💚 WHM + 💚 SCH |
| ⚠️ Groupe déséquilibré | 🎯 Groupe varié |

## ✨ Ce qu'il fait

1. **Évite votre job.** Vous êtes tank ou soigneur ? Les groupes qui ont déjà votre job disparaissent de la liste. Pour les DPS, c'est facultatif.
2. **Évite les tanks et soigneurs jumeaux.** Les groupes dont les tanks ou soigneurs ont le même job disparaissent aussi, même si vous êtes DPS.
3. **Affiche votre groupe.** Nom, job, rôle et monde de chaque membre, avec un avertissement dans le chat si quelqu'un joue le même job que vous.

> [!NOTE]
> En alliance, chaque groupe de 8 est évalué séparément. Une annonce n'est masquée que s'il n'existe aucun groupe avec une place libre qui convienne ; dans le doute, elle reste visible.

> [!TIP]
> Vous êtes déjà dans un groupe avec des jobs en double ? La règle des tanks et soigneurs jumeaux est alors suspendue, car le groupe final aura des doublons de toute façon.

## 🎯 Où ça marche

| Format | Places | Twinless |
|:--|:-:|:-:|
| Groupe de 4 (donjons) | 4 | ❌ ignoré |
| Groupe de 8 (épreuves, raids, ultimes) | 8 | ✅ actif |
| Alliance (standard) | 24 (3×8) | ✅ actif |
| Alliance (chaotique) | 24 (3×8) | ✅ actif |

## 📥 Installation en 3 étapes

1. Dans le jeu : `/xlsettings` → onglet **Experimental** → **Custom Plugin Repositories**.
2. Collez l'adresse ci-dessous, cochez **Enabled** et enregistrez :

   ```
   https://github.com/yurammaruy/Twinless/releases/latest/download/repo.json
   ```

3. Tapez `/xlplugins`, cherchez **Twinless** dans *All Plugins* et installez-le. Ouvrez-le avec `/twinless`.

## ⌨️ Commandes

| Commande | Effet |
|:--|:--|
| `/twinless` | Ouvre ou ferme la fenêtre |
| `/twinless on` · `/twinless off` | Active ou désactive le filtre de recherche de groupe |
| `/twinless party` | Affiche votre groupe dans le chat |
| `/twinless config` | Réglages (langue, avertissement dans le chat) |

Après un changement, actualisez la fenêtre de recherche de groupe.

## 🌍 Langues

L'interface existe en **Português** (par défaut), **English**, **日本語**, **Deutsch** et **Français**. Changez avec `/twinless config`.

## ❓ Questions rapides

<details>
<summary><b>Rejoint-il des groupes tout seul ?</b></summary>

Non. Il affiche ou masque seulement des annonces ; c'est vous qui cliquez sur Rejoindre.

</details>

<details>
<summary><b>Fonctionne-t-il avec l'Outil de recherche de contenu (Duty Finder) ?</b></summary>

Le serveur forme le groupe, le plugin ne peut pas choisir. Il vous prévient dans le chat une fois le groupe formé.

</details>

<details>
<summary><b>Gladiateur et Paladin comptent-ils comme le même job ?</b></summary>

Non. Le job exact est comparé.

</details>

<details>
<summary><b>Est-ce officiel ?</b></summary>

Non. Dalamud et les plugins tiers ne sont pas pris en charge par Square Enix. À utiliser à vos risques.

</details>

---

<div align="center">

[Português](README.md) · [English](README.en.md) · [日本語](README.ja.md) · [Deutsch](README.de.md) · **Français**

<sub>Licence MIT · Pour la communauté FFXIV</sub>

</div>
