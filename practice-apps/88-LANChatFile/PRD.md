# LAN Chat & File Transfer Application – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Simple local network chat and file transfer between computers on the same LAN.

**In Scope:**
- Discover or connect by IP
- Text chat
- Send/receive files
- Chat history local
- User nickname

**Out of Scope:**
- Internet relay
- Encryption advanced
- Group chat complex

## 2. Target Users

- Office teams
- Home users
- Students on LAN

## 3. Core End-User Workflows & Features

- Set nickname and listen/connect.
- Send and receive messages.
- Transfer files.
- View local chat log.
- Connection status.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE ChatMessages (
    MsgId INTEGER PRIMARY KEY,
    Sender TEXT,
    Message TEXT,
    MsgTime TEXT,
    IsFile INTEGER DEFAULT 0
);
```

## 5. WinForms UI Screens & Controls

- ConnectionForm (IP TextBox, Connect button)
- ChatForm (RichTextBox log, input TextBox, Send)
- FileTransfer progress
- User list simple

## 6. Acceptance Criteria

1. Connection established on LAN.
2. Messages sent and received.
3. Files transferred successfully.
4. Local history saved.
5. Disconnect handled gracefully.
6. Nickname displayed.

---
*End of PRD – LAN Chat & File Transfer Application*