# Ping Pong with AI Opponent – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Pong-style game with player vs simple AI, score tracking.

**In Scope:**
- Paddle control
- Ball physics basic
- AI opponent
- Scoring
- High score or match win

**Out of Scope:**
- Two-player local advanced
- Power-ups

## 2. Target Users

- Casual gamers
- Retro fans

## 3. Core End-User Workflows & Features

- Start match.
- Control paddle.
- AI responds to ball.
- Score points.
- Game to set points.
- Save results.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE MatchResults (
    MatchId INTEGER PRIMARY KEY,
    PlayerScore INTEGER,
    AIScore INTEGER,
    PlayDate TEXT
);
```

## 5. WinForms UI Screens & Controls

- GameForm (custom draw, Timer)
- Paddle (keyboard or mouse)
- Score Labels
- Start/Restart

## 6. Acceptance Criteria

1. Ball moves and bounces.
2. Player paddle controllable.
3. AI tracks ball reasonably.
4. Scoring works on miss.
5. Match ends at target score.
6. Results saved.

---
*End of PRD – Ping Pong with AI Opponent*