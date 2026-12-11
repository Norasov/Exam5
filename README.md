# Clinique

## Что внедрено

| Лекция | Где в коде |
|---|---|
| ASP.NET Core Identity | `Infrastructure/Identity/AppUser.cs`, `AppDbContext : IdentityDbContext<AppUser>`, `AddIdentity` в `Program.cs`, `Infrastructure/Services/AuthService.cs` (register / login / logout) |
| Extended Identity | `SmtpEmailSender` (Gmail), `forgot-password` / `reset-password`, вход через Google/Facebook (`external-login`) |
| Role-Based Authorization | роли `Admin`, `Manager`, `User` (`IdentitySeeder`), роли и claims в JWT, `[Authorize(Roles = ...)]`, политика `RegistryDepartment` |
| Background tasks | только письмо после регистрации: `EmailQueue` + `BackgroundServices/EmailSenderWorker` |
| Caching | только `IMemoryCache` в GET: `DoctorService`, `PatientService`, `RoomService` (по id и списки по фильтру; при записи кэш сбрасывается) |
| CORS & API versioning | только версии: `Controllers/V1` и `Controllers/V2` |

## v1 и v2

| | v1 | v2 |
|---|---|---|
| Doctors | `hireDat` | `hireDate` (`DoctorV2Dto`, `SaveDoctorV2Dto`) |
| Patients | `fullName` | `name` (`PatientV2Dto`, `SavePatientV2Dto`) |
| Rooms | `name` | `title` (`RoomV2Dto`, `SaveRoomV2Dto`) |
| Auth | `token`, `me` с одной ролью | `accessToken`, `me` со всеми ролями и Department |

## Права

* GET — любой вошедший пользователь
* POST — `Admin` или `Manager`
* PUT — политика `RegistryDepartment` (claim `Department = Registry`, есть у администратора из `SeedAdmin`)
* PATCH `/deactivate` — `Admin`
* При регистрации пользователь получает роль `User`

## Запуск

```powershell
dotnet user-secrets set "Smtp:Username" "your.address@gmail.com" --project API
dotnet user-secrets set "Smtp:Password" "пароль приложения Google" --project API
dotnet user-secrets set "SeedAdmin:Email" "admin@clinique.local" --project API
dotnet user-secrets set "SeedAdmin:Password" "Admin123" --project API

dotnet ef migrations add AddIdentity -p Infrastructure -s API
dotnet ef database update -p Infrastructure -s API
dotnet run --project API
```
