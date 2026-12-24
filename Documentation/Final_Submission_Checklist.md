# IsoTech – Final Academic Submission Checklist

**Project:** IsoTech – Mobile Shop Management System  
**Audit Date:** 2026-12-17  
**Build Status:** 0 Warning(s), 0 Error(s) (`IsoTech.Web.dll`)  
**QA Status:** 15 / 15 End-to-End Test Cases Passed (`QA-01` – `QA-15`)  

---

## 1. Source Code & Database Verification
- [x] `IsoTech.sln` and `IsoTech.Web.csproj` (.NET 9.0, ASP.NET Core MVC) build cleanly with 0 errors and 0 warnings.
- [x] Entity Framework Core Code First migration (`20261216201108_InitialCreate`) applied to SQL Server LocalDB (`IsoTechMobileShopDb`).
- [x] All 13 application tables + `__EFMigrationsHistory` and 12 foreign keys verified in SQL Server.
- [x] All 20 seeded products use verified real product photographs stored locally under `IsoTech.Web/wwwroot/images/` (0 broken image links).
- [x] Exact brand spelling **IsoTech** verified consistently across UI, code, invoices, and documentation.

---

## 2. Documentation Deliverables (`Documentation/`)
- [x] `Documentation/IsoTech_Complete_Project_Documentation.md` — Complete 10-chapter academic report (Certificate, Declaration, Acknowledgement, Abstract, TOC, Chapters 1–10, Mermaid diagrams, 15 QA test cases, Bibliography).
- [x] `Documentation/IsoTech_Project_Report.pdf` — Print-ready PDF version with Title Page, Table of Contents with page numbers, rendered vector diagrams, figure captions, tables, and page numbering.
- [x] `Documentation/README.md` — Prerequisites, Visual Studio & CLI setup instructions, and staff account roles (`admin`, `inventory`, `billing`, configured via User Secrets).
- [x] `Documentation/SQL_Server_Backup_And_Restore_Guide.md` — `sqlcmd` and SSMS `.bak` backup & restore instructions for `IsoTechMobileShopDb`.
- [x] `Documentation/User_Manual.md` — Role-based manual for Admin, Inventory Manager, and Billing Staff matching exact application routes.
- [x] `Documentation/Demo_Sequence_And_Screenshots_Checklist.md` — 5-step live viva demonstration script and list of 19 required report screenshots (`Fig 1.1` – `Fig 7.1`).
- [x] `Documentation/Final_Submission_Checklist.md` — This final audit checklist.

---

## 3. Pre-Viva / Submission Actions for Student
- [ ] Capture the 19 live screenshots listed in `Demo_Sequence_And_Screenshots_Checklist.md` and insert them into the printed report if required by your institution.
- [ ] Fill in Student Name, Roll/Seat No., Guide Name, and HOD Name on the Certificate & Declaration pages.
- [ ] Optionally create a `.bak` database backup using `SQL_Server_Backup_And_Restore_Guide.md` to include alongside the source code archive.
