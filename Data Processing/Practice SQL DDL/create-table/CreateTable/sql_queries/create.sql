CREATE TABLE Employee
(
    EmployeeId INTEGER PRIMARY KEY,
    FirstName TEXT NOT NULL,
    LastName TEXT NOT NULL,
    Email TEXT NOT NULL UNIQUE
);

CREATE TABLE ProjectStatus
(
    ProjectStatusId INTEGER PRIMARY KEY,
    Name TEXT NOT NULL UNIQUE
);

CREATE TABLE Project
(
    ProjectId INTEGER PRIMARY KEY,
    Name TEXT NOT NULL,
    CreationDate TEXT NOT NULL,
    ProjectStatusId INTEGER NOT NULL,
    ClosureDate TEXT,
    FOREIGN KEY (ProjectStatusId) REFERENCES ProjectStatus(ProjectStatusId)
);

CREATE TABLE Position
(
    PositionId INTEGER PRIMARY KEY,
    Name TEXT NOT NULL UNIQUE
);

CREATE TABLE EmployeeProject
(
    EmployeeProjectId INTEGER PRIMARY KEY,
    EmployeeId INTEGER NOT NULL,
    ProjectId INTEGER NOT NULL,
    PositionId INTEGER NOT NULL,
    FOREIGN KEY (EmployeeId) REFERENCES Employee(EmployeeId),
    FOREIGN KEY (ProjectId) REFERENCES Project(ProjectId),
    FOREIGN KEY (PositionId) REFERENCES Position(PositionId)
);

CREATE TABLE TaskStatus
(
    TaskStatusId INTEGER PRIMARY KEY,
    Name TEXT NOT NULL UNIQUE
);

CREATE TABLE Task
(
    TaskId INTEGER PRIMARY KEY,
    ProjectId INTEGER NOT NULL,
    EmployeeId INTEGER NOT NULL,
    Title TEXT NOT NULL,
    Deadline TEXT NOT NULL,
    FOREIGN KEY (ProjectId) REFERENCES Project(ProjectId),
    FOREIGN KEY (EmployeeId) REFERENCES Employee(EmployeeId)
);

CREATE TABLE TaskStatusHistory
(
    TaskStatusHistoryId INTEGER PRIMARY KEY,
    TaskId INTEGER NOT NULL,
    TaskStatusId INTEGER NOT NULL,
    StatusDate TEXT NOT NULL,
    EmployeeId INTEGER NOT NULL,
    FOREIGN KEY (TaskId) REFERENCES Task(TaskId),
    FOREIGN KEY (TaskStatusId) REFERENCES TaskStatus(TaskStatusId),
    FOREIGN KEY (EmployeeId) REFERENCES Employee(EmployeeId)
);
