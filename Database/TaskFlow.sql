USE master;
GO
IF DB_ID(N'TaskFlowDB') IS NOT NULL
BEGIN
  ALTER DATABASE TaskFlowDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
  DROP DATABASE TaskFlowDB;
END;
GO
CREATE DATABASE TaskFlowDB;
GO
USE TaskFlowDB;
GO

CREATE TABLE USERS (
  id                 UNIQUEIDENTIFIER  PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
  email              VARCHAR(254)      NOT NULL UNIQUE,
  encrypted_password VARCHAR(255)      NOT NULL,
  created_at         DATETIMEOFFSET(0) NOT NULL DEFAULT SYSDATETIMEOFFSET()
);

CREATE TABLE WORKSPACE (
  id         UNIQUEIDENTIFIER  PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
  user_id    UNIQUEIDENTIFIER  NOT NULL
             CONSTRAINT FK_WORKSPACE_USERS REFERENCES USERS(id) ON DELETE CASCADE,
  name       NVARCHAR(60)      NOT NULL CHECK (LEN(LTRIM(name)) > 0),
  color      VARCHAR(7)        NOT NULL DEFAULT '#6B7280'
             CHECK (color LIKE '#' + REPLICATE('[0-9A-Fa-f]', 6)),
  position   INT               NOT NULL DEFAULT 0 CHECK (position >= 0),
  created_at DATETIMEOFFSET(0) NOT NULL DEFAULT SYSDATETIMEOFFSET(),
  UNIQUE (user_id, name)
);

CREATE TABLE PROJECT (
  id           UNIQUEIDENTIFIER  PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
  user_id      UNIQUEIDENTIFIER  NOT NULL
               CONSTRAINT FK_PROJECT_USERS REFERENCES USERS(id),
  workspace_id UNIQUEIDENTIFIER  NOT NULL
               CONSTRAINT FK_PROJECT_WORKSPACE REFERENCES WORKSPACE(id) ON DELETE CASCADE,
  name         NVARCHAR(100)     NOT NULL CHECK (LEN(LTRIM(name)) > 0),
  color        VARCHAR(7)        NULL
               CHECK (color LIKE '#' + REPLICATE('[0-9A-Fa-f]', 6)),
  archived     BIT               NOT NULL DEFAULT 0,
  created_at   DATETIMEOFFSET(0) NOT NULL DEFAULT SYSDATETIMEOFFSET()
);

CREATE TABLE TASK (
  id           UNIQUEIDENTIFIER  PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
  user_id      UNIQUEIDENTIFIER  NOT NULL
               CONSTRAINT FK_TASK_USERS REFERENCES USERS(id),
  workspace_id UNIQUEIDENTIFIER  NOT NULL
               CONSTRAINT FK_TASK_WORKSPACE REFERENCES WORKSPACE(id) ON DELETE CASCADE,
  project_id   UNIQUEIDENTIFIER  NULL
               CONSTRAINT FK_TASK_PROJECT REFERENCES PROJECT(id),
  title        NVARCHAR(200)     NOT NULL CHECK (LEN(LTRIM(title)) > 0),
  description  NVARCHAR(MAX)     NULL,
  status       VARCHAR(20)       NOT NULL DEFAULT 'todo'
               CHECK (status IN ('backlog','todo','in_progress','review','done')),
  priority     VARCHAR(10)       NOT NULL DEFAULT 'medium'
               CHECK (priority IN ('low','medium','high','urgent')),
  due_at       DATETIMEOFFSET(0) NULL,
  position     INT               NOT NULL DEFAULT 0 CHECK (position >= 0),
  completed_at DATETIMEOFFSET(0) NULL,
  source       VARCHAR(20)       NOT NULL DEFAULT 'manual'
               CHECK (source IN ('manual','email','moodle')),
  external_id  VARCHAR(255)      NULL,
  created_at   DATETIMEOFFSET(0) NOT NULL DEFAULT SYSDATETIMEOFFSET(),
  updated_at   DATETIMEOFFSET(0) NOT NULL DEFAULT SYSDATETIMEOFFSET()
);

CREATE UNIQUE INDEX UX_TASK_external
  ON TASK (user_id, source, external_id) WHERE external_id IS NOT NULL;

CREATE TABLE SUBTASK (
  id       UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
  user_id  UNIQUEIDENTIFIER NOT NULL
           CONSTRAINT FK_SUBTASK_USERS REFERENCES USERS(id),
  task_id  UNIQUEIDENTIFIER NOT NULL
           CONSTRAINT FK_SUBTASK_TASK REFERENCES TASK(id) ON DELETE CASCADE,
  title    NVARCHAR(200)    NOT NULL CHECK (LEN(LTRIM(title)) > 0),
  done     BIT              NOT NULL DEFAULT 0,
  position INT              NOT NULL DEFAULT 0 CHECK (position >= 0)
);

CREATE TABLE TAG (
  id      UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
  user_id UNIQUEIDENTIFIER NOT NULL
          CONSTRAINT FK_TAG_USERS REFERENCES USERS(id),
  name    NVARCHAR(40)     NOT NULL CHECK (LEN(LTRIM(name)) > 0),
  color   VARCHAR(7)       NOT NULL DEFAULT '#9CA3AF'
          CHECK (color LIKE '#' + REPLICATE('[0-9A-Fa-f]', 6)),
  UNIQUE (user_id, name)
);

CREATE TABLE TASK_TAG (
  task_id UNIQUEIDENTIFIER NOT NULL
          CONSTRAINT FK_TASK_TAG_TASK REFERENCES TASK(id) ON DELETE CASCADE,
  tag_id  UNIQUEIDENTIFIER NOT NULL
          CONSTRAINT FK_TASK_TAG_TAG REFERENCES TAG(id)  ON DELETE CASCADE,
  PRIMARY KEY (task_id, tag_id)
);
GO

CREATE TRIGGER trg_task_timestamps ON TASK
AFTER INSERT, UPDATE
AS
BEGIN
  SET NOCOUNT ON;
  IF TRIGGER_NESTLEVEL(@@PROCID) > 1 RETURN;

  UPDATE t
  SET t.updated_at   = SYSDATETIMEOFFSET(),
      t.completed_at = CASE
        WHEN i.status = 'done' AND (d.id IS NULL OR d.status <> 'done') THEN SYSDATETIMEOFFSET()
        WHEN i.status = 'done' THEN d.completed_at
        ELSE NULL
      END
  FROM TASK t
  JOIN inserted i ON i.id = t.id
  LEFT JOIN deleted d ON d.id = i.id;
END;
GO


SELECT TABLE_SCHEMA, TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH,
       NUMERIC_PRECISION, NUMERIC_SCALE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
ORDER BY TABLE_NAME, ORDINAL_POSITION;


SELECT fk.name                              AS foreign_key,
       OBJECT_NAME(fk.parent_object_id)     AS child_table,
       OBJECT_NAME(fk.referenced_object_id) AS parent_table,
       fk.update_referential_action_desc    AS on_update,
       fk.delete_referential_action_desc    AS on_delete
FROM sys.foreign_keys fk
ORDER BY child_table, foreign_key;
GO