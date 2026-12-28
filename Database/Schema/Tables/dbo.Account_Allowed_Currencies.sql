-- Table: [dbo].[Account_Allowed_Currencies] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Account_Allowed_Currencies', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Account_Allowed_Currencies] (
    [Account_Currency_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Acc_ID] [nvarchar](100) NOT NULL,
    [Cur_ID] [int] NOT NULL,
    [Is_Active] [bit] NOT NULL CONSTRAINT [DF__Account_A__Is_Ac__473C8FC7] DEFAULT ((1)),
    [Is_Frozen] [bit] NOT NULL CONSTRAINT [DF__Account_A__Is_Fr__4830B400] DEFAULT ((0)),
    [Is_Default] [bit] NOT NULL CONSTRAINT [DF__Account_A__Is_De__1387E197] DEFAULT ((0)),
    CONSTRAINT [PK_Account_Allowed_Currencies_Final] PRIMARY KEY CLUSTERED ([Account_Currency_ID] ASC)
);
END;
GO
