CREATE TABLE [dbo].[Data] (
    [Id]               BIGINT        IDENTITY (1, 1) NOT NULL,
    [RawData]          JSON          NOT NULL,
    [AthleteId]        BIGINT        NOT NULL,
    [SportId]          BIGINT        NOT NULL,
    [DownloadDateTime] DATETIME2 (7) CONSTRAINT [DF_Table_1_UpdatedDateTime] DEFAULT (getutcdate()) NOT NULL,
    CONSTRAINT [PK_Data] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Data_Athletes] FOREIGN KEY ([AthleteId]) REFERENCES [dbo].[Athletes] ([Id]),
    CONSTRAINT [FK_Data_Sports] FOREIGN KEY ([SportId]) REFERENCES [dbo].[Sports] ([Id])
);

