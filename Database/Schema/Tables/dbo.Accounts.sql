-- Table: [dbo].[Accounts] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Accounts', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Accounts] (
    [Acc_ID] [nvarchar](100) NOT NULL,
    [Acc_Name] [nvarchar](250) NOT NULL,
    [Acc_Name_En] [nvarchar](250) NULL,
    [Parent_ID] [nvarchar](100) NULL,
    [Account_Level] [int] NOT NULL CONSTRAINT [DF__Accounts__Accoun__02084FDA] DEFAULT ((1)),
    [Acc_Type] [int] NULL,
    [Acc_Nature] [int] NULL,
    [Report_Type] [int] NULL,
    [Is_Stopped] [bit] NULL CONSTRAINT [DF__Accounts__Is_Sto__02FC7413] DEFAULT ((0)),
    [Cur_ID] [int] NULL CONSTRAINT [DF__Accounts__Cur_ID__2C538F61] DEFAULT ((1)),
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Accounts__Create__05C3D225] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    CONSTRAINT [PK__Accounts__49ACB9A4ADA4D022] PRIMARY KEY CLUSTERED ([Acc_ID] ASC),
    CONSTRAINT [UQ_Acc_ID] UNIQUE NONCLUSTERED ([Acc_ID] ASC),
    CONSTRAINT [UQ_Account_Name] UNIQUE NONCLUSTERED ([Acc_Name] ASC)
);
END;
GO
