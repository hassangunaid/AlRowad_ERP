-- Table: [dbo].[User_Favorite_Screens] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.User_Favorite_Screens', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[User_Favorite_Screens] (
    [Favorite_ID] [int] IDENTITY(1, 1) NOT NULL,
    [User_ID] [int] NOT NULL,
    [Permission_Code] [nvarchar](100) NOT NULL,
    [Sort_Order] [int] NOT NULL CONSTRAINT [DF__User_Favo__Sort___02333863] DEFAULT ((100)),
    [Created_At] [datetime] NOT NULL CONSTRAINT [DF__User_Favo__Creat__03275C9C] DEFAULT (getdate()),
    CONSTRAINT [PK__User_Fav__749FA5A7AD3D5226] PRIMARY KEY CLUSTERED ([Favorite_ID] ASC),
    CONSTRAINT [UQ_User_Favorite_Screens] UNIQUE NONCLUSTERED ([User_ID] ASC, [Permission_Code] ASC)
);
END;
GO
