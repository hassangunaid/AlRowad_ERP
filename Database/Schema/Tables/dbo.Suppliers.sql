-- Table: [dbo].[Suppliers] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Suppliers', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Suppliers] (
    [Supp_ID] [nvarchar](50) NOT NULL,
    [Supp_Name] [nvarchar](250) NOT NULL,
    [Supp_Phone] [nvarchar](20) NULL,
    [Supp_Address] [nvarchar](500) NULL,
    [Acc_ID] [nvarchar](100) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Suppliers__Creat__04CFADEC] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF__Suppliers__Is_De__5AA469F6] DEFAULT ((0)),
    [Is_Farmer] [bit] NOT NULL CONSTRAINT [DF_Suppliers_IsFarmer] DEFAULT ((0)),
    [Default_Commission_Rate] [decimal](5, 2) NULL CONSTRAINT [DF_Suppliers_DefComm] DEFAULT ((0.00)),
    [Default_Handling_Fee] [decimal](18, 4) NULL CONSTRAINT [DF_Suppliers_DefHandling] DEFAULT ((0.00)),
    CONSTRAINT [PK_Suppliers] PRIMARY KEY CLUSTERED ([Supp_ID] ASC)
);
END;
GO
