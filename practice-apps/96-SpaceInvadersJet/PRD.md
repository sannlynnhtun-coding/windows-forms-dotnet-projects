# Space Invaders / Jet Fighter Shooter – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Classic space shooter with player ship, enemies, and shooting, plus high scores.

**In Scope:**
- Player movement and shooting
- Enemy waves
- Collision
- Score and lives
- High score

**Out of Scope:**
- Bosses complex
- Power-ups many

## 2. Target Users

- Casual and retro gamers

## 3. Core End-User Workflows & Features

- Move ship and shoot.
- Destroy enemies.
- Avoid enemy fire or collision.
- Increase score.
- Game over and high score.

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

- GameForm (sprite paint or simple shapes, Timer)
- Keyboard controls
- Score display
- Start/GameOver

## 6. Acceptance Criteria

1. Player moves and shoots.
2. Enemies move and can be destroyed.
3. Collisions detected.
4. Score and lives work.
5. Waves or continuous enemies.
6. High score persisted.

---
*End of PRD – Space Invaders / Jet Fighter Shooter*