# TaskFlow - C# Windows Forms (.NET Framework 4.7.2)

Desktop forms for the TaskFlowDB SQL Server database (masterfile: `Database/TaskFlow.sql`).

## Setup (5 minutes)

1. **Create the database.** Open `Database/TaskFlow.sql` in SSMS and press F5.
2. **Open the project.** Double-click `TaskFlow.sln` (Visual Studio 2019 or 2022).
3. **Set your server name.** Open `TaskFlow/Data/Db.cs` and change `localhost`
   to the server name from the SSMS "Connect to Server" window, for example `.\SQLEXPRESS`.
4. **Run.** Press F5, click **Register here**, create an account, then log in.
5. **Optional: load example data.** Open `Database/SampleData.sql` in SSMS, set `@email`
   to the account you just registered, and press F5. It adds 6 projects (one archived)
   and 18 tasks across the Study and Work workspaces, with due dates relative to today.

## Forms

| Form | What it does | Tables used |
|---|---|---|
| LoginForm | Log in with email + password | USERS |
| RegisterForm | Create account (password is hashed); adds Study and Work workspaces | USERS, WORKSPACE |
| MainForm | Dashboard: open / overdue / due this week / done this week, upcoming deadlines | TASK, WORKSPACE, PROJECT |
| WorkspaceForm | Add, update, delete, search workspaces | WORKSPACE |
| ProjectForm | Add, update, delete, search, archive projects | PROJECT, TASK |
| TagForm | Add, update, delete, search tags | TAG, TASK_TAG |
| TaskForm | Add, update, delete tasks; filter by workspace, status, priority, due; assign tags | TASK, TASK_TAG |
| SubtaskForm | Checklist steps for one task | SUBTASK |
| BoardForm | Kanban board; drag tasks between columns or use Move Left / Right | TASK |

## Project layout

```
TaskFlow.sln
Database/TaskFlow.sql      masterfile (tables + trigger)
Database/SampleData.sql    example projects and tasks for one account
TaskFlow/
  Data/Db.cs               connection string + Query / Execute / Scalar helpers
  Data/Session.cs          logged-in user
  Data/PasswordHasher.cs   PBKDF2 hashing for USERS.encrypted_password
  Data/Ui.cs               message boxes, grid/combo helpers, color picker
  Forms/*.cs               one form = Form.cs (code) + Form.Designer.cs (layout)
```

## How it follows the database rules

- Every query filters by the logged-in user's `user_id`.
- Status and priority combos only offer the values allowed by the CHECK constraints.
- The Project list on the Task form only shows projects from the chosen workspace.
- Deleting a project first sets `project_id = NULL` on its tasks (the FK is NO ACTION).
- `completed_at` and `updated_at` are filled by the trigger `trg_task_timestamps`.
- All SQL uses parameters (`@name`), never string concatenation of user input.
