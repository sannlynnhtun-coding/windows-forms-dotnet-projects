# Legacy Report System

## Overview

This x64 Windows Forms helper renders Crystal Reports for the applications in this repository. It targets .NET Framework 4.8 and uses the installed Crystal Reports 13.0.33 x64 runtime. Open [LegacyReportSystem.slnx](LegacyReportSystem.slnx) to work on the viewer.

## Workflow

Open a Crystal report from a calling application. The viewer receives the report template and a temporary data snapshot, opens the report in a dedicated window, then cleans up the snapshot on exit. In Solution Explorer, [Features → Home → ReportViewer](Features/Home/ReportViewer) contains the form and the open-report workflow.

## Sign-in

The viewer requires no application username or password. Any sign-in happens in the calling application.
