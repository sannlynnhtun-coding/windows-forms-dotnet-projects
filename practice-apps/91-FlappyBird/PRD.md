# Flappy Bird Clone – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Classic Flappy Bird style endless flyer game with score tracking.

**In Scope:**
- Bird flap control
- Obstacles (pipes)
- Score
- Game over and restart
- High score save

**Out of Scope:**
- Multiplayer
- Power-ups complex

## 2. Target Users

- Casual gamers
- Students learning game dev

## 3. Core End-User Workflows & Features

- Start game.
- Flap to avoid pipes.
- Score increases on pass.
- Game over on collision.
- Save and display high score.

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

- GameForm (custom paint or PictureBox, Timer for game loop)
- Start/GameOver screens
- Score Label
- HighScoreForm

## 6. Acceptance Criteria

1. Bird responds to input.
2. Pipes move and collide correctly.
3. Score increments.
4. Game over triggers properly.
5. High score persisted.
6. Restart works smoothly.

---
*End of PRD – Flappy Bird Clone*