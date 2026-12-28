-- Table: [dbo].[User_Permissions] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.User_Permissions', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[User_Permissions] (
    [User_ID] [int] NOT NULL,
    [Permission_Code] [nvarchar](100) NOT NULL,
    [Can_View] [bit] NOT NULL CONSTRAINT [DF_UserPerm_View] DEFAULT ((0)),
    [Can_Add] [bit] NOT NULL CONSTRAINT [DF_UserPerm_Add] DEFAULT ((0)),
    [Can_Edit] [bit] NOT NULL CONSTRAINT [DF_UserPerm_Edit] DEFAULT ((0)),
    [Can_Delete] [bit] NOT NULL CONSTRAINT [DF_UserPerm_Delete] DEFAULT ((0)),
    [Can_Print] [bit] NOT NULL CONSTRAINT [DF_UserPerm_Print] DEFAULT ((0)),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NOT NULL CONSTRAINT [DF_UserPerm_UpdatedAt] DEFAULT (getdate()),
    CONSTRAINT [PK_User_Permissions] PRIMARY KEY CLUSTERED ([User_ID] ASC, [Permission_Code] ASC)
);
END;
GO
