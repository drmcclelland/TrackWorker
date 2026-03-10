CREATE TABLE [dbo].[Athletes] (
    [Id]   BIGINT        IDENTITY (1, 1) NOT NULL,
    [Name] NVARCHAR (50) NOT NULL,
    [Code] BIGINT        NOT NULL,
    CONSTRAINT [PK_Athletes] PRIMARY KEY CLUSTERED ([Id] ASC)
);

