# MP3 & Media Player with Playlist – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Play audio files with playlist management and basic controls.

**In Scope:**
- Play MP3/WAV
- Create and save playlists
- Play, pause, next, previous, seek
- Volume control
- Playlist persistence

**Out of Scope:**
- Video playback advanced
- Online streaming
- Equalizer complex

## 2. Target Users

- Music listeners
- General users

## 3. Core End-User Workflows & Features

- Add files to playlist.
- Play and control playback.
- Save/load playlists.
- Shuffle/repeat basic.
- View now playing.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Playlists (
    PlaylistId INTEGER PRIMARY KEY,
    Name TEXT,
    CreatedDate TEXT
);
CREATE TABLE PlaylistTracks (
    TrackId INTEGER PRIMARY KEY,
    PlaylistId INTEGER,
    FilePath TEXT,
    Title TEXT,
    Sequence INTEGER
);
```

## 5. WinForms UI Screens & Controls

- PlayerForm (play controls, progress bar, volume)
- PlaylistForm (ListBox or DataGridView)
- AddFiles button
- NowPlaying Label

## 6. Acceptance Criteria

1. Audio files play correctly.
2. Playlists created and saved.
3. Controls (play/pause/next) work.
4. Seek and volume functional.
5. Playlist reloads on restart.
6. Multiple formats supported basically.

---
*End of PRD – MP3 & Media Player with Playlist*