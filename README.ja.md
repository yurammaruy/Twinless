<div align="center">

<img src="assets/icon.png" width="128" alt="Twinless">

# Twinless

**パーティに同じジョブを重ねない。**

[![Release](https://img.shields.io/github/v/release/yurammaruy/Twinless?style=for-the-badge&color=2F4A8A)](https://github.com/yurammaruy/Twinless/releases/latest) [![Build](https://img.shields.io/github/actions/workflow/status/yurammaruy/Twinless/build.yml?style=for-the-badge)](https://github.com/yurammaruy/Twinless/actions) [![MIT](https://img.shields.io/github/license/yurammaruy/Twinless?style=for-the-badge&color=C9A04A)](LICENSE)

[Português](README.md) · [English](README.en.md) · **日本語** · [Deutsch](README.de.md) · [Français](README.fr.md)

<img src="assets/cards/ja.jpg" alt="Twinless" width="100%">

</div>

パラディン2人。白魔道士2人。始まる前から崩れたパーティ。
**Twinlessは、「参加」を押す前にそんな募集をパーティ募集から隠します。**

| ❌ Twinlessなし | ✅ Twinlessあり |
|:--|:--|
| 🛡️ PLD + 🛡️ PLD | 🛡️ PLD + 🛡️ WAR |
| 💚 WHM + 💚 WHM | 💚 WHM + 💚 SCH |
| ⚠️ バランスの悪いPT | 🎯 バラエティのあるPT |

## ✨ できること

1. **自分のジョブを避ける。** タンクかヒーラーなら、すでに同じジョブがいる募集が一覧から消えます。DPSの場合は任意です。
2. **同じタンク・ヒーラーを避ける。** タンクやヒーラーが同じジョブの募集も、自分がDPSでも非表示になります。
3. **パーティを表示。** 各メンバーの名前・ジョブ・ロール・ワールドを表示し、同じジョブの人がいるとチャットで知らせます。

> [!NOTE]
> アライアンスでは、8人ごとのグループを個別に判定します。空きのある良いグループが1つもない場合にだけ募集を隠し、迷うときは表示したままにします。

> [!TIP]
> すでにジョブが重なったパーティにいる場合、タンク・ヒーラーの重複ルールは一時停止します(最終的に重複は避けられないため)。

## 🎯 対応コンテンツ

| 形式 | 人数 | Twinless |
|:--|:-:|:-:|
| 4人PT(ダンジョンなど) | 4 | ❌ 対象外 |
| 8人PT(討滅戦・零式・絶など) | 8 | ✅ 対応 |
| アライアンス(通常) | 24 (3×8) | ✅ 対応 |
| アライアンス(カオティック) | 24 (3×8) | ✅ 対応 |

## 📥 3ステップでインストール

1. ゲーム内で `/xlsettings` → **Experimental** タブ → **Custom Plugin Repositories** を開きます。
2. 下のURLを貼り付け、**Enabled** にチェックして保存します。

   ```
   https://github.com/yurammaruy/Twinless/releases/latest/download/repo.json
   ```

3. `/xlplugins` の *All Plugins* から **Twinless** を探してインストール。`/twinless` で開きます。

## ⌨️ コマンド

| コマンド | 動作 |
|:--|:--|
| `/twinless` | ウィンドウを開く/閉じる |
| `/twinless on` · `/twinless off` | パーティ募集フィルターのオン/オフ |
| `/twinless party` | パーティをチャットに表示 |
| `/twinless config` | 設定(言語・チャット通知) |

設定を変えたら、パーティ募集の画面を更新してください。

## 🌍 言語

UIは **Português**(初期設定)、**English**、**日本語**、**Deutsch**、**Français** に対応。`/twinless config` で切り替えます。

## ❓ よくある質問

<details>
<summary><b>勝手に募集へ参加しますか?</b></summary>

いいえ。募集を表示・非表示にするだけで、「参加」を押すのはあなたです。

</details>

<details>
<summary><b>コンテンツファインダー(自動マッチング)でも使えますか?</b></summary>

メンバーの選択はサーバーが行うため介入できません。パーティが組まれた後にチャットで知らせます。

</details>

<details>
<summary><b>グラディエーターとナイトは同じジョブ扱いですか?</b></summary>

いいえ。ジョブそのものを比較します。

</details>

<details>
<summary><b>公式ですか?</b></summary>

いいえ。Dalamudとサードパーティ製プラグインはスクウェア・エニックスの公式サポート対象外です。自己責任でご利用ください。

</details>

---

<div align="center">

[Português](README.md) · [English](README.en.md) · **日本語** · [Deutsch](README.de.md) · [Français](README.fr.md)

<sub>MITライセンス · FFXIVコミュニティのために</sub>

</div>
