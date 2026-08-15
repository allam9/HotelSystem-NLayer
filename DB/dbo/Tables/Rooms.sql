CREATE TABLE [dbo].[Rooms] (
    [Id]            INT           IDENTITY (1, 1) NOT NULL,
    [RoomNumber]    INT           NULL,
    [RoomType]      NVARCHAR (50) NULL,
    [PricePerNight] INT           NULL,
    [Status]        NVARCHAR (50) NULL,
    CONSTRAINT [PK_Rooms] PRIMARY KEY CLUSTERED ([Id] ASC)
);

