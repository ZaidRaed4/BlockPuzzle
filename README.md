# Blockout

An 8x8 block puzzle for Android, made in Unity.
Drag shapes onto the grid, clear full rows or columns, score points.

## How to play

- Drag a shape onto the grid
- Fill a row or column → it clears
- Use all 3 shapes → 3 new ones
- No shape fits → game over

## Features

**Core**
- 8x8 grid, 3 shapes per turn
- Drag and drop with preview and snap
- Row + column clears
- Score + combo
- Start, game over, restart

**Bonus**
- High score
- Sound + settings
- Pause menu
- Line-clear animation
- Own UI art
- Arabic + English
- Score popup
- Firebase Analytics

**Power-ups**

| Power-up | What it does |
|---|---|
| Reroll | 3 new shapes |
| Hint | shows a good move |
| Undo | takes back the last move |
| Watch Ad | on game over: clears 2 lines, keep playing (once per game) |

Power-ups cost coins. Coins come from clearing lines.

## How I built it

### Logic separate from UI

| Folder | Job |
|---|---|
| `Core` | game rules, plain C#, no visuals |
| `View` | draws things, reports input |
| `Game` | GameController connects Core and View |
| `Ads` | ad code in one place |
| `Analytics` | Firebase events in one place |

### Shapes are data
- Each shape is a ScriptableObject with a text pattern of `X`s
- New shape = new asset, no code

### Drag and drop
- Unity pointer events
- Grid shows where the shape lands and which lines will clear
- Snaps when it fits, goes back to the tray when it doesn't

### Scoring
- +1 per block
- Line bonus = `10 × lines² × combo`
- Each clear raises the combo

### Extras
- New shapes always include at least one that fits
- Ads: Google test ads
- Arabic: Unity Localization + RTL TextMeshPro
- Saved with PlayerPrefs: high score, coins, sound, language

### Analytics (Firebase)

| Event | When |
|---|---|
| `game_start` | Play / Restart |
| `game_over` | score, high score |
| `lines_cleared` | lines, combo |
| `spend_virtual_currency` | Reroll / Hint / Undo |
| `ad_continue` | after Watch Ad |
| `language_change` | Settings → Language |

- Only sends from a device, not the Editor
- Errors are caught, so analytics can't break the game

## Note

Prices are set very low on purpose, so every power-up is easy to try.

## What I would improve with more time

- More animations
- Better UI art
- More player engagement.
