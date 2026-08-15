CREATE TABLE [dbo].[Customers] (
    [Id]       INT           IDENTITY (1, 1) NOT NULL,
    [FullName] NVARCHAR (50) NULL,
    [Phone]    INT           NULL,
    [Email]    NVARCHAR (50) NULL,
    CONSTRAINT [PK_Customers] PRIMARY KEY CLUSTERED ([Id] ASC)
);

