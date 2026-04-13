# act2mid — Student Information System (Fixed + Enhanced)

## What was fixed
1. Program.cs          - UseStaticFiles() moved before UseRouting()
2. AppDbContext.cs      - Removed ValueGeneratedNever() — Id is now auto-incremented
3. All Controllers      - Delete() changed from GET to POST (CSRF fix)
4. StudentController    - Added ModelState.IsValid to Index POST and Edit POST
5. All POST forms       - Added @Html.AntiForgeryToken()
6. Student/Index form   - Removed manual ID field (DB handles it now)
7. _Layout.cshtml       - Replaced local ~/lib/ with Bootstrap 5 + Icons CDN
8. DashboardController(1).cs - DELETED (duplicate caused compile error)
9. All <select> tags    - Changed class="form-control" to class="form-select" (Bootstrap 5)
10. _ValidationScriptsPartial - Added (CDN-based, no local lib needed)

## UI Enhancements
- Active sidebar link highlighting
- Toast notifications for all Create/Edit/Delete actions
- Mobile-responsive sidebar with hamburger menu
- Bootstrap Icons throughout all views
- Password show/hide toggle on Registration forms
- Enrollment table shows running total at footer
- User list shows avatar initials
- Dashboard stat cards with color-coded icons
- Improved card layouts, consistent color system via CSS variables

## Setup Instructions

### Step 1 — Create the project
1. Open Visual Studio
2. Create new ASP.NET Core Web App (MVC)
3. Name it: act2mid
4. Select .NET 8 or .NET 10

### Step 2 — Copy the files
Copy all files from this zip into your project, replacing existing ones.
⚠️  DELETE "DashboardController(1).cs" if it still exists in your project.

### Step 3 — Install NuGet Packages
Open Package Manager Console and run:
  Install-Package Microsoft.EntityFrameworkCore.SqlServer
  Install-Package Microsoft.EntityFrameworkCore.Tools

### Step 4 — Run Migrations
  Add-Migration InitialCreate
  Update-Database
  (No manual migration edits needed — ValueGeneratedNever is gone!)

### Step 5 — Run the project
Click the green arrow button in Visual Studio!
