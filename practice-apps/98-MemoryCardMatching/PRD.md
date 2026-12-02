# Memory Card Matching Game – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Classic memory matching card game with pairs, moves counter, and best scores.

**In Scope:**
- Grid of cards
- Flip and match logic
- Moves and time tracking
- Win detection
- High score (fewest moves)

**Out of Scope:**
- Themes advanced
- Multiplayer

## 2. Target Users

- All ages
- Casual players
- Kids

## 3. Core End-User Workflows & Features

- Start new game (shuffle cards).
- Flip two cards.
- Match removes or keeps them.
- Count moves.
- Win when all matched.
- Save best score.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE BestScores (
    ScoreId INTEGER PRIMARY KEY,
    PlayerName TEXT,
    Moves INTEGER,
    TimeSeconds INTEGER,
    GridSize TEXT,
    PlayDate TEXT
);
```

## 5. WinForms UI Screens & Controls

- GameForm (button grid for cards)
- Moves/Time Labels
- New Game button
- Win dialog

## 6. Acceptance Criteria

1. Cards shuffle and hide.
2. Flip shows symbol.
3. Match logic correct.
4. Moves counted.
5. Win detected.
6. Best score saved.

---
*End of PRD – Memory Card Matching Game*