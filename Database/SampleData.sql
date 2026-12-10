/*
  TaskFlow sample data: example projects and tasks for one account.

  1. Run TaskFlow.sql first, then register an account in the app.
  2. Put that account's email below and run this script (F5 in SSMS).

  Due dates are relative to today, so the dashboard always shows overdue,
  due-this-week and recently finished tasks. The script stops without changes
  if the account is missing or already has the sample projects.
*/
USE TaskFlowDB;
GO

DECLARE @email VARCHAR(254) = 'you@example.com';   -- <-- change this

SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @user UNIQUEIDENTIFIER = (SELECT id FROM USERS WHERE email = @email);
IF @user IS NULL
BEGIN
  RAISERROR('No account with email %s. Register it in the app first.', 16, 1, @email);
  RETURN;
END;

IF EXISTS (SELECT 1 FROM PROJECT WHERE user_id = @user AND name = N'Database Systems')
BEGIN
  RAISERROR('Sample data is already loaded for %s.', 16, 1, @email);
  RETURN;
END;

DECLARE @now DATETIMEOFFSET(0) = SYSDATETIMEOFFSET();

BEGIN TRANSACTION;

-- Workspaces: registration creates Study and Work; add them if they were deleted.
INSERT INTO WORKSPACE (user_id, name, color, position)
SELECT @user, w.name, w.color, w.position
FROM (VALUES (N'Study', '#4B5563', 0), (N'Work', '#9CA3AF', 1)) AS w(name, color, position)
WHERE NOT EXISTS (SELECT 1 FROM WORKSPACE x WHERE x.user_id = @user AND x.name = w.name);

DECLARE @study UNIQUEIDENTIFIER = (SELECT id FROM WORKSPACE WHERE user_id = @user AND name = N'Study');
DECLARE @work  UNIQUEIDENTIFIER = (SELECT id FROM WORKSPACE WHERE user_id = @user AND name = N'Work');

-- Projects
DECLARE @projects TABLE (name NVARCHAR(100) PRIMARY KEY, id UNIQUEIDENTIFIER);

INSERT INTO PROJECT (user_id, workspace_id, name, color, archived)
OUTPUT inserted.name, inserted.id INTO @projects (name, id)
VALUES
  (@user, @study, N'Database Systems',  '#4F46E5', 0),
  (@user, @study, N'Computer Networks', '#0EA5E9', 0),
  (@user, @study, N'Final Year Project','#8B5CF6', 0),
  (@user, @work,  N'Client Portal',     '#10B981', 0),
  (@user, @work,  N'Marketing Site',    '#F59E0B', 0),
  (@user, @work,  N'Old Intranet',      '#94A3B8', 1);   -- archived example

-- Tasks: (workspace, project, title, description, status, priority, due in days from now, position)
INSERT INTO TASK (user_id, workspace_id, project_id, title, description, status, priority, due_at, position)
SELECT @user, t.ws, p.id, t.title, t.descr, t.status, t.priority,
       CASE WHEN t.due_days IS NULL THEN NULL ELSE DATEADD(DAY, t.due_days, @now) END,
       t.pos
FROM (VALUES
  -- Study / Database Systems
  (@study, N'Database Systems',   N'Write the database report draft', N'Sections 1-3: ER model, normalisation, triggers.', 'in_progress', 'urgent', -1,   0),
  (@study, N'Database Systems',   N'Lab 5: stored procedures',        NULL,                                                'todo',        'high',    3,   1),
  (@study, N'Database Systems',   N'Revise SQL joins for the quiz',   NULL,                                                'backlog',     'medium',  9,   2),
  (@study, N'Database Systems',   N'Draw the ER diagram',             NULL,                                                'done',        'high',    NULL, 3),
  -- Study / Computer Networks
  (@study, N'Computer Networks',  N'Read chapter 7: routing',         NULL,                                                'todo',        'medium',  2,   0),
  (@study, N'Computer Networks',  N'Subnetting worksheet',            N'Questions 1-12.',                                  'review',      'medium',  1,   1),
  (@study, N'Computer Networks',  N'Wireshark capture assignment',    NULL,                                                'backlog',     'low',     14,  2),
  -- Study / Final Year Project
  (@study, N'Final Year Project', N'Send proposal to supervisor',     NULL,                                                'done',        'urgent',  NULL, 0),
  (@study, N'Final Year Project', N'Literature review: 10 sources',   NULL,                                                'in_progress', 'high',    6,   1),
  (@study, N'Final Year Project', N'Book the ethics review meeting',  NULL,                                                'todo',        'medium', -3,   2),
  -- Work / Client Portal
  (@work,  N'Client Portal',      N'Fix login timeout bug',           N'Users are logged out after 5 minutes.',            'todo',        'high',    1,   0),
  (@work,  N'Client Portal',      N'Sprint review slides',            NULL,                                                'review',      'medium',  4,   1),
  (@work,  N'Client Portal',      N'Add password reset email',        NULL,                                                'backlog',     'medium',  NULL, 2),
  (@work,  N'Client Portal',      N'Set up the project repository',   NULL,                                                'done',        'low',     NULL, 3),
  -- Work / Marketing Site
  (@work,  N'Marketing Site',     N'Update the pricing page',         NULL,                                                'in_progress', 'medium',  5,   0),
  (@work,  N'Marketing Site',     N'Compress hero images',            NULL,                                                'todo',        'low',     10,  1),
  -- Tasks without a project
  (@study, NULL,                  N'Return library books',            NULL,                                                'todo',        'low',    -2,   0),
  (@work,  NULL,                  N'Submit timesheet',                NULL,                                                'todo',        'medium',  0,   0)
) AS t(ws, project, title, descr, status, priority, due_days, pos)
LEFT JOIN @projects p ON p.name = t.project;

COMMIT TRANSACTION;

-- What was added
SELECT w.name AS [Workspace], p.name AS [Project], COUNT(t.id) AS [Tasks]
FROM TASK t
JOIN WORKSPACE w ON w.id = t.workspace_id
LEFT JOIN PROJECT p ON p.id = t.project_id
WHERE t.user_id = @user
GROUP BY w.name, p.name
ORDER BY w.name, p.name;
GO
