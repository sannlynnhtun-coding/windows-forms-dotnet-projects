# Minesweeper Clone – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Classic Minesweeper with difficulties, timer, and best times.

**In Scope:**
- Grid with mines
- Reveal and flag
- Number hints
- Win/lose
- Timer
- Best times per difficulty

**Out of Scope:**
- Custom large grids advanced
- Online

## 2. Target Users

- Puzzle fans
- Casual gamers

## 3. Core End-User Workflows & Features

- Select difficulty.
- Click to reveal.
- Right-click flag.
- Chord or auto-reveal basic.
- Timer runs.
- Save best time on win.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE BestTimes (
    TimeId INTEGER PRIMARY KEY,
    Difficulty TEXT,
    TimeSeconds INTEGER,
    PlayerName TEXT,
    PlayDate TEXT
);
```

## 5. WinForms UI Screens & Controls

- GameForm (button grid)
- Timer Label
- Mine counter
- Difficulty menu
- Smiley restart button

## 6. Acceptance Criteria

1. Mines placed correctly.
2. Reveal shows numbers or mine.
3. Flagging works.
4. Win when all safe cells revealed.
5. Timer accurate.
6. Best times saved per difficulty.

---
*End of PRD – Minesweeper Clone*