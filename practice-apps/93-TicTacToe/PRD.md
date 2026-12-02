# Tic-Tac-Toe (Single & Two Player) – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Classic Tic-Tac-Toe with two-player local and single-player vs simple AI, plus win statistics.

**In Scope:**
- 3x3 board
- Two-player mode
- Single-player vs AI (basic)
- Win/draw detection
- Score tracking

**Out of Scope:**
- Online multiplayer
- Advanced AI

## 2. Target Users

- Casual players
- Families
- Students

## 3. Core End-User Workflows & Features

- Choose mode.
- Play turns on board.
- Detect winner or draw.
- Restart game.
- View stats.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE GameStats (
    StatId INTEGER PRIMARY KEY,
    Mode TEXT,
    WinsX INTEGER,
    WinsO INTEGER,
    Draws INTEGER
);
```

## 5. WinForms UI Screens & Controls

- GameForm (9 buttons grid)
- Mode select
- Status Label
- Restart button
- StatsForm

## 6. Acceptance Criteria

1. Moves placed correctly.
2. Win conditions detected (rows, columns, diagonals).
3. Draw detected.
4. AI makes valid moves in single player.
5. Stats updated.
6. Restart clears board.

---
*End of PRD – Tic-Tac-Toe*