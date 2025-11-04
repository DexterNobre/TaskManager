-- TaskManager Database Schema
-- Script de criação das tabelas para o sistema de gerenciamento de tarefas

-- Criação do banco de dados (opcional - pode ser criado via EF Core)
-- CREATE DATABASE TaskManagerDb;
-- USE TaskManagerDb;

-- Tabela de Projetos
CREATE TABLE [Projects] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name] nvarchar(200) NOT NULL,
    [Description] nvarchar(1000) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [OwnerUserId] int NOT NULL,
    CONSTRAINT [PK_Projects] PRIMARY KEY ([Id])
);

-- Tabela de Tarefas
CREATE TABLE [Tasks] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [ProjectId] int NOT NULL,
    [Title] nvarchar(200) NOT NULL,
    [Description] nvarchar(1000) NULL,
    [DueDate] datetime2 NULL,
    [Status] int NOT NULL, -- 1=Pendente, 2=EmAndamento, 3=Concluida
    [Priority] int NOT NULL, -- 1=Baixa, 2=Media, 3=Alta
    [CreatedDate] datetime2 NOT NULL,
    [LastUpdatedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Tasks] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Tasks_Projects_ProjectId] FOREIGN KEY ([ProjectId]) 
        REFERENCES [Projects] ([Id]) ON DELETE CASCADE
);

-- Tabela de Comentários de Tarefas
CREATE TABLE [TaskComments] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [TaskId] int NOT NULL,
    [AuthorUserId] int NOT NULL,
    [Text] nvarchar(2000) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_TaskComments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_TaskComments_Tasks_TaskId] FOREIGN KEY ([TaskId]) 
        REFERENCES [Tasks] ([Id]) ON DELETE CASCADE
);

-- Tabela de Histórico de Alterações
CREATE TABLE [TaskHistories] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [TaskId] int NOT NULL,
    [UserId] int NOT NULL,
    [ModificationDate] datetime2 NOT NULL,
    [ChangeDescription] nvarchar(500) NOT NULL,
    [FieldChanged] nvarchar(100) NULL,
    [PreviousValue] nvarchar(500) NULL,
    [NewValue] nvarchar(500) NULL,
    CONSTRAINT [PK_TaskHistories] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_TaskHistories_Tasks_TaskId] FOREIGN KEY ([TaskId]) 
        REFERENCES [Tasks] ([Id]) ON DELETE CASCADE
);

-- Índices para melhor performance
CREATE INDEX [IX_Tasks_ProjectId] ON [Tasks] ([ProjectId]);
CREATE INDEX [IX_TaskComments_TaskId] ON [TaskComments] ([TaskId]);
CREATE INDEX [IX_TaskHistories_TaskId] ON [TaskHistories] ([TaskId]);

-- Índices adicionais recomendados
CREATE INDEX [IX_Projects_OwnerUserId] ON [Projects] ([OwnerUserId]);
CREATE INDEX [IX_Tasks_Status] ON [Tasks] ([Status]);
CREATE INDEX [IX_Tasks_Priority] ON [Tasks] ([Priority]);
CREATE INDEX [IX_TaskHistories_ModificationDate] ON [TaskHistories] ([ModificationDate]);

-- Dados de exemplo (opcional)
/*
INSERT INTO [Projects] ([Name], [Description], [CreatedDate], [OwnerUserId])
VALUES 
    ('Projeto Exemplo', 'Descrição do projeto exemplo', GETDATE(), 1),
    ('Sistema Web', 'Desenvolvimento de sistema web', GETDATE(), 1);

INSERT INTO [Tasks] ([ProjectId], [Title], [Description], [Status], [Priority], [CreatedDate], [LastUpdatedDate])
VALUES 
    (1, 'Implementar API', 'Criar endpoints REST', 1, 2, GETDATE(), GETDATE()),
    (1, 'Criar testes', 'Implementar testes unitários', 1, 1, GETDATE(), GETDATE());
*/