# Brick Breaker / Arkanoid – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Classic brick breaker game with paddle, ball, and levels, plus high scores.

**In Scope:**
- Paddle and ball
- Brick layouts
- Collision and destruction
- Score and lives
- Multiple levels basic
- High score

**Out of Scope:**
- Power-ups many
- Level editor

## 2. Target Users

- Casual gamers

## 3. Core End-User Workflows & Features

- Launch ball.
- Control paddle.
- Break bricks.
- Lose life on miss.
- Advance levels.
- Save high score.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE HighScores (
    ScoreId INTEGER PRIMARY KEY,
    PlayerName TEXT,
    Score INTEGER,
    LevelReached INTEGER,
    PlayDate TEXT
);
```

## 5. WinForms UI Screens & Controls

- GameForm (paint loop)
- Paddle control
- Score/Lives Labels
- Level complete screen

## 6. Acceptance Criteria

1. Ball and paddle physics work.
2. Bricks break on hit.
3. Score increases.
4. Lives decrease on miss.
5. Levels progress.
6. High score saved.

---
*End of PRD – Brick Breaker / Arkanoid*