# Automated Exam & Quiz Application – MVP Product Requirements Document

**Technology Stack:** .NET 10 Windows Forms + Turso SQLite (libSQL)  
**Version:** 1.0 MVP  
**Date:** December 2026

## 1. Product Vision & Scope

**Vision:** Desktop application for teachers to create quizzes/exams and for students (or lab) to take timed multiple-choice tests with auto-grading.

**In Scope:**
- Question bank (MCQ)
- Exam creation with time limit
- Student exam taking interface
- Auto scoring
- Result view

**Out of Scope:**
- Essay questions
- Online remote proctoring
- Complex question types

## 2. Target Users

- Teachers (create exams)
- Students (take exams in lab)
- Exam administrators

## 3. Core End-User Workflows & Features

- Teacher adds questions with options and correct answer.
- Create exam by selecting questions and set duration.
- Student logs in / selects exam → starts timer → answers.
- Auto-submit on time end or manual submit.
- Instant score display and review.

## 4. Turso SQLite Database Tables

```sql
CREATE TABLE Questions (
    QuestionId INTEGER PRIMARY KEY,
    QuestionText TEXT,
    OptionA TEXT, OptionB TEXT, OptionC TEXT, OptionD TEXT,
    CorrectOption TEXT, -- A/B/C/D
    Marks INTEGER DEFAULT 1,
    Subject TEXT
);
CREATE TABLE Exams (
    ExamId INTEGER PRIMARY KEY,
    ExamName TEXT,
    DurationMinutes INTEGER,
    TotalMarks INTEGER,
    CreatedBy INTEGER
);
CREATE TABLE ExamQuestions (
    ExamId INTEGER, QuestionId INTEGER
);
CREATE TABLE ExamAttempts (
    AttemptId INTEGER PRIMARY KEY,
    ExamId INTEGER,
    StudentId INTEGER,
    StartTime TEXT,
    EndTime TEXT,
    Score REAL,
    Status TEXT
);
CREATE TABLE Answers (
    AnswerId INTEGER PRIMARY KEY,
    AttemptId INTEGER,
    QuestionId INTEGER,
    SelectedOption TEXT
);
```

## 5. WinForms UI Screens & Controls

- QuestionBankForm (DataGridView + edit form)
- ExamBuilderForm (select questions)
- StudentExamForm (question display, radio buttons, timer Label, Next/Submit)
- ResultForm
- TeacherResultViewForm

## 6. Acceptance Criteria

1. Questions can be added with correct answer.
2. Exam created with selected questions and time limit.
3. Student can take exam; timer works.
4. Auto-grading calculates score correctly.
5. Results stored and viewable.
6. Cannot retake same exam (or configurable).

---
*End of PRD – Automated Exam & Quiz Application*