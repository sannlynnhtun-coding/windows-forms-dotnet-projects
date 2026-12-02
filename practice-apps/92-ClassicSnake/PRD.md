# Classic Snake Game – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Classic Snake game with growing snake, food, and high scores.

**In Scope:**
- Snake movement
- Food spawn
- Growth and score
- Wall/self collision
- High score
- Speed increase optional

**Out of Scope:**
- Multiplayer
- Power-ups advanced

## 2. Target Users

- Casual gamers
- Retro game fans

## 3. Core End-User Workflows & Features

- Start game.
- Control snake with arrows.
- Eat food to grow and score.
- Avoid walls and self.
- Save high score.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE HighScores (
    ScoreId INTEGER PRIMARY KEY,
    PlayerName TEXT,
    Score INTEGER,
    PlayDate TEXT
);
```

## 5. WinForms UI Screens & Controls

- GameForm (grid paint via Timer and Paint event)
- Direction controls (keyboard)
- Score display
- GameOver dialog

## 6. Acceptance Criteria

1. Snake moves continuously.
2. Direction changes work.
3. Food eaten increases length and score.
4. Collision ends game.
5. High score saved.
6. Restart available.

---
*End of PRD – Classic Snake Game*