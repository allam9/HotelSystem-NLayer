CREATE TABLE [dbo].[Reservations] (
    [Id]           INT           IDENTITY (1, 1) NOT NULL,
    [CustomerId]   INT           NOT NULL,
    [RoomId]       INT           NOT NULL,
    [CheckInDate]  DATETIME      NULL,
    [CheckOutDate] NVARCHAR (50) NULL,
    [TotalAmount]  INT           NULL,
    [Status]       NVARCHAR (50) NULL,
    CONSTRAINT [PK_Reservations] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Reservations_Customers] FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers] ([Id]),
    CONSTRAINT [FK_Reservations_Rooms] FOREIGN KEY ([RoomId]) REFERENCES [dbo].[Rooms] ([Id])
);

