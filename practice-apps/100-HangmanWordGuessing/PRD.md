# Hangman / Word Guessing Game – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Classic Hangman word guessing game with word lists, lives, and statistics.

**In Scope:**
- Word selection from list or DB
- Letter guessing
- Hangman drawing progress
- Win/lose
- Score or stats
- Custom word add

**Out of Scope:**
- Multiplayer
- Hints advanced

## 2. Target Users

- All ages
- Language learners
- Casual players

## 3. Core End-User Workflows & Features

- Start game with random word.
- Guess letters.
- Update display and hangman.
- Win on complete word or lose on max wrong.
- Track wins.
- Add custom words.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Words (
    WordId INTEGER PRIMARY KEY,
    Word TEXT UNIQUE,
    Category TEXT
);
CREATE TABLE GameStats (
    StatId INTEGER PRIMARY KEY,
    Wins INTEGER,
    Losses INTEGER,
    LastPlayed TEXT
);
```

## 5. WinForms UI Screens & Controls

- GameForm (word display Labels, letter buttons A-Z, hangman PictureBox or draw)
- New Game
- Stats Label
- WordManagerForm

## 6. Acceptance Criteria

1. Word loaded and blanks shown.
2. Correct guesses reveal letters.
3. Wrong guesses advance hangman.
4. Win and lose detected correctly.
5. Stats updated.
6. Custom words usable.

---
*End of PRD – Hangman / Word Guessing Game*