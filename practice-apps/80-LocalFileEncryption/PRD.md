# Local File Encryption & Decryption Utility – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Encrypt and decrypt local files using password-based encryption, with operation log (no password storage).

**In Scope:**
- Select files
- Password-based AES encryption
- Decrypt with correct password
- Batch support
- Operation history (metadata only)

**Out of Scope:**
- Cloud key management
- Full disk encryption

## 2. Target Users

- Privacy-conscious users
- Small businesses
- Developers

## 3. Core End-User Workflows & Features

- Select file(s).
- Enter password and encrypt.
- Decrypt with password.
- Verify success.
- View past operations (file names, dates only).

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE EncryptionLog (
    LogId INTEGER PRIMARY KEY,
    FileName TEXT,
    Operation TEXT, -- Encrypt, Decrypt
    OperationDate TEXT,
    Success INTEGER
);
```

## 5. WinForms UI Screens & Controls

- FileSelectForm (OpenFileDialog multi)
- PasswordEntryForm (masked TextBox, confirm)
- ProgressForm
- LogViewerForm
- Settings

## 6. Acceptance Criteria

1. File encrypted and original optionally removed or kept.
2. Correct password decrypts successfully.
3. Wrong password fails gracefully.
4. Batch processing works.
5. Log records operations without storing passwords.
6. Encrypted file not readable as plain text.

---
*End of PRD – Local File Encryption & Decryption Utility*