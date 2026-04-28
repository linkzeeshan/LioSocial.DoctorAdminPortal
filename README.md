# LioSocial Doctor / Admin / Super Admin Portal UI

Full UI/UX workflow prototype in ASP.NET Core MVC (.NET 10). No database connection and no business logic integration. All pages use mock data through an in-memory service so the portal can run immediately after download.

## Run
```bash
cd src/LioSocial.DoctorAdminPortal
dotnet restore
dotnet run
```

## Demo Login
Open `/Auth/Login`. Use any email/password and select one role:
- Doctor
- Admin
- SuperAdmin

## Included Workflow Pages
### Doctor
- Dashboard
- Services & Pricing
- Appointments
- Conversations
- Session Reports
- Availability
- Profile Settings

### Admin
- Dashboard
- Doctor Management
- User Management
- Appointment Oversight
- Content Moderation
- Reports

### Super Admin
- Dashboard
- System Configuration
- Roles & Permissions
- Audit Logs
- Provider Settings

## Notes
- This is UI-first and production-style layout only.
- Next phase: connect controllers/service layer with PostgreSQL database and microservices.
