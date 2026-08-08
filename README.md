# ToDoListApp — ASP.NET Core MVC + EF Core

Rebuilt to match the reference video: Home page, Tasks list with pagination
(`CurrentPage`) and deadline search (`SearchDeadline`), urgent-row red
highlighting, file upload/download, and full CRUD.

## Prerequisites
- .NET 8 SDK
- SQL Server (LocalDB/Express/full)
- `dotnet tool install --global dotnet-ef` (if not already installed)

## Setup
1. Update the connection string in `appsettings.json` if needed.
2. From the project folder:
   ```bash
   dotnet restore
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   dotnet run
   ```
3. Open the URL shown in the console (e.g. `https://localhost:xxxx`).

## What's implemented
- **Home** (`/`) — welcome page with "View Your Tasks" button.
- **Tasks** (`/TodoItem`) — list view:
  - Pagination via `?CurrentPage=` (5 items/page)
  - Search by deadline via `?SearchDeadline=yyyy-MM-dd`
  - Rows highlighted red when `Deadline.Date <= Today + 1 day` (overdue, due today, or due tomorrow) — matches the behavior in the reference video
- **Create / Edit** (`/TodoItem/Create`, `/TodoItem/Edit/{id}`) — Title,
  Description, Deadline (datetime-local), optional file upload
- **Download** (`/TodoItem/Download/{id}`) — downloads the attached file
- **Delete** (POST, with confirm dialog)

Uploaded files are stored in `wwwroot/uploads/` with a generated GUID filename;
the original filename is kept in the DB (`FileName`) and used for the download.

## Notes / things to double check against your exact assignment brief
- Field lengths (`Title` 150, `Description` 1000) are reasonable defaults —
  adjust if your assignment specifies exact limits.
- The "urgent" highlight rule was inferred from the video (dates today/tomorrow/
  overdue turn red) — tell me if your brief specifies an exact day threshold
  and I'll adjust `Views/TodoItem/Index.cshtml`.
- No authentication/authorization was shown in the video, so none is implemented.
