# iHSE 2.0 — Fire Protection Readiness (Web + API)

An ASP.NET Core web app and REST API for HSE (health, safety, environment) teams. They use it to track fire-protection readiness: fire equipment, safety-critical equipment (SCE) inspections, equipment damage reports, incident reports, unsafe acts and conditions, fire procedures and reminders. It is the backend for the [iHSE mobile app](https://github.com/dhiazrionaldo/ihse-2.0_mobile).

## Modules

| Area | API controller |
|---|---|
| Fire equipment and SCE equipment | `FireEquipmentController`, `SCEEquipmentController` |
| Equipment damage | `EquipmentDamageReportController` |
| Incidents | `IncidentReportController`, `IncidentReportNewController` |
| Unsafe act / condition | `UnsafeActCondition` |
| Procedures and reminders | `FireProcedureController`, `ReminderController` |
| People, settings, reports | `HumanController`, `MasterSettingController`, `ReportController` |

## Tech stack

C# · ASP.NET Core MVC + Web API · Entity Framework Core · ASP.NET Identity · SQL Server · Application Insights

## Run locally

```bash
git clone https://github.com/dhiazrionaldo/ihse-2.0.git
cd ihse-2.0
# set ConnectionStrings:DefaultConnection in appsettings.Development.json
dotnet restore
dotnet ef database update --project FireProtectionReadiness
dotnet run --project FireProtectionReadiness
```

## Author

**Dhiaz Rionaldo**
