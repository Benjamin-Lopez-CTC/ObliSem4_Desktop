# Memorias — Frontend Architecture, Routes & UI Decisions (`ObliSem4Desktop`)

## 1. Routes & Pages
- **Public (`AuthLayout`):**
  - `/login` — Login (`POST /api/users/login`), with show/hide password toggle.
  - `/register` — Register (`POST /api/users/register`), with client-side confirm password validation and show/hide password toggles.
- **Authenticated (`MainLayout` + collapsible `NavMenu` sidebar):**
  - `/` (`Home.razor`) — **Dashboard (`Panel`)**: stats strip, quick filter bar, horizontal scrollable projects strip, 3-column task board (`Vencidas`, `Hoy`, `Próximas`, max 3 per column + link to `/tasks`), `+ Nueva tarea` modal, and an **Admin-only button** to `/admin` (visible only when `user.role == "Admin"`).
  - `/tasks` (`TaskViews/Tasks.razor`) — **All Tasks**: full `TaskFilterDto` toolbar (supports `?q=` from sidebar search and `?projectId=`), paginated list (`PagedResult.totalPagina`), `+ Nueva tarea` modal, click task → `TaskDetailModal`.
  - `/projects` (`ProjectViews/Projects.razor`) — **Projects**: `ProjectFilterDto` filter/sort bar, project cards (`ProjectCard`) with quick status cycle (`PATCH /api/projects/{id}/status`), soft-delete, `+ Nuevo proyecto` modal, click card → `/projects/{id}`.
  - `/projects/{Id:int}` (`ProjectViews/ProjectDetail.razor`) — **Dedicated Project Detail**: project header, status selector, color picker (`PATCH /api/projects/{id}/color`), progress bar, soft-delete, `+ Nueva tarea` (preselects project), and paginated list of the project's tasks.
  - `/trash` (`Trash.razor`) — **Trash**: tabs for deleted Tasks and Projects (`?isDeleted=true`), restore (`PATCH .../restore`), plus Admin hard-delete (`DELETE .../hard`).
  - `/admin` (`Admin.razor`) — **Admin Panel** (Admin-only guard, redirects non-admins to `/`): tabs for Users (`GET /api/users`), Tasks (`GET /api/tasks/admin` with `userId` filter + `creatorEmail` + hard-delete), and Projects (`GET /api/projects/admin` + hard-delete).
- **Cleanup:** Remove default Blazor template pages (`Counter.razor`, `Weather.razor`).
- **Admin Navigation Rule:** Do **not** place `/admin` in `NavMenu.razor`; Admins access it via the Admin-only button on the Dashboard (`Home.razor`).
- **Note:** Search input for projects and tasks has been unified to allow for searching either by name or by description.

## 2. Modals & Reusable Components (`Components/Shared/`)
All task creation, project creation, and task details are **popups/modals** (no separate routes):
- `CreateTaskModal.razor`:
  - Subtasks are behind an explicit **toggle** (`Agregar subtareas`) revealing the `-T` input + live parsed preview chips.
  - **No location/geofence selector on desktop** (mobile-only feature).
  - Hides the color picker when `projectId != null` (inherits project `accentColor`).
  - Allows selecting **1 optional file (max 10 MB)** in the same form; uploaded via `POST /api/tasks/{id}/attachment` right after `POST /api/tasks` succeeds (skipped if no file is chosen).
- `CreateProjectModal.razor`:
  - Initial status restricted strictly to **`"Pendiente"`** and **`"En progreso"`** (no `"Completado"` or `"Archivado"` on creation).
  - Color picker uses `AccentColorPicker` (**crossed-out circle icon** for `null` / no color + the 6 allowed accents).
- `TaskDetailModal.razor` + `AttachmentPreview.razor`:
  - Full description, metadata, interactive subtasks (`PATCH .../toggle`), single attachment upload if none exists yet, complete task (zoned tasks show mobile-only notice on desktop), and soft-delete (`ConfirmModal`).
  - Attachment rendering by `attachmentType` MIME type:
    - **Audio (`audio/*`):** inline HTML5 `<audio controls>` player.
    - **Image (`image/*`):** clickable preview opening a full-screen lightbox with darkened backdrop.
    - **PDF (`application/pdf`):** compact embedded preview frame + "Abrir PDF" link.
    - **Compressed (`.zip`, `.rar`, `.7z`, `.tar`, `.gz`):** custom stacked-archive SVG icon + download link.
    - **Other:** generic attachment chip + open link.
- `TaskCard.razor`, `ProjectCard.razor`, `AccentColorPicker.razor`, `ConfirmModal.razor` — shared across all pages for strict Swiss Precision consistency.

## 3. Styling & Layout Rules
- **Tailwind CSS v4** (`Styles/app.css` → compiled to `wwwroot/app.css`, Bootstrap removed) using semantic Swiss Precision tokens (`design/tokens.json` & `design/globals.css`), `.dark` class on `<html>` synced via `PATCH /api/users/theme`, zero raw hex/RGB in components.
- **NavMenu.razor:** Collapsible left sidebar with **Memorias** logo/title, quick search, views, projects list, and bottom-left **Usuario** tab opening a non-overlapping floating menu (email, role, 3 theme buttons `Sistema`/`Claro`/`Oscuro`, and `Cerrar sesión`).
- **Desktop-only guard:** Narrow/mobile viewports hide the UI and show a Spanish notice directing users to desktop or the mobile app.