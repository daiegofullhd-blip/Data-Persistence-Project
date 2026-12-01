# Mission 7 — Manage Scene Flow and Data

Unity Junior Programmer submission for **Manage Scene Flow and Data**: a Breakout game with scene-to-scene player data and persistent high scores.

## Project

- Unity: `6000.3.8f1`
- Menu scene: `Assets/Scenes/Menu.unity`
- Game scene: `Assets/Scenes/main.unity`
- Focus: scene flow, singleton data management, player-name persistence and JSON high-score persistence.

## Features

- Start menu with editable player name.
- Player name displayed during the game.
- Current score and best score with the record holder's name.
- Best score saved as JSON in `Application.persistentDataPath`.
- Restart and return-to-menu flow.

## Verification

The project was validated with Unity 6.3: the menu and game scenes load correctly, scores update through gameplay, lower scores do not replace the record, and higher scores persist across sessions. See `MISSION_07_REPORT.md` and `MISSION_07_STATUS.md`.

Official mission: https://learn.unity.com/pathway/junior-programmer/unit/manage-scene-flow-and-data?version=6.3
