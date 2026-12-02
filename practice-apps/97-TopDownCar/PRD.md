# Top-Down Car Racing Game – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Simple top-down racing game with obstacles or AI cars, lap or distance scoring.

**In Scope:**
- Car control (steer, accelerate)
- Track or endless road
- Obstacles/AI
- Score or time
- High score

**Out of Scope:**
- 3D
- Multiplayer
- Complex physics

## 2. Target Users

- Casual gamers

## 3. Core End-User Workflows & Features

- Start race.
- Control car.
- Avoid crashes.
- Score based on distance or laps.
- Game over on crash.
- Save best score.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE HighScores (
    ScoreId INTEGER PRIMARY KEY,
    PlayerName TEXT,
    Score INTEGER, -- distance or time
    PlayDate TEXT
);
```

## 5. WinForms UI Screens & Controls

- GameForm (top-down render)
- Keyboard controls
- Speed/Score display
- Restart

## 6. Acceptance Criteria

1. Car controllable.
2. Movement and collision work.
3. Scoring progresses.
4. Crash ends game.
5. High score saved.
6. Playable loop.

---
*End of PRD – Top-Down Car Racing Game*