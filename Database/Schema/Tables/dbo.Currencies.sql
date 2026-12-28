-- Table: [dbo].[Currencies] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Currencies', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Currencies] (
    [Cur_ID] [int] NOT NULL,
    [Cur_Name] [nvarchar](100) NOT NULL,
    [Exchange_Rate] [decimal](18, 4) NOT NULL CONSTRAINT [DF_Currencies_Exchange_Rate] DEFAULT ((1.0000)),
    [Cur_Symbol] [nvarchar](20) NOT NULL,
    [Is_Active] [bit] NOT NULL CONSTRAINT [DF_Currencies_Is_Active] DEFAULT ((1)),
    [Min_Exchange_Rate] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Currencie__Min_E__636EBA21] DEFAULT ((1)),
    [Max_Exchange_Rate] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Currencie__Max_E__6462DE5A] DEFAULT ((1)),
    [Is_Base_Currency] [bit] NOT NULL CONSTRAINT [DF__Currencie__Is_Ba__65570293] DEFAULT ((0)),
    [Is_Local_Currency] [bit] NOT NULL CONSTRAINT [DF__Currencie__Is_Lo__6A1BB7B0] DEFAULT ((0)),
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Currencie__Creat__06B7F65E] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [RowVersion] rowversion NOT NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF__Currencie__Is_De__5C8CB268] DEFAULT ((0)),
    CONSTRAINT [PK_Currencies] PRIMARY KEY CLUSTERED ([Cur_ID] ASC),
    CONSTRAINT [UQ_Currencies_Symbol] UNIQUE NONCLUSTERED ([Cur_Symbol] ASC),
    CONSTRAINT [CHK_Currencies_ExchangeRate_Bounds] CHECK (([Exchange_Rate]>=[Min_Exchange_Rate] AND [Exchange_Rate]<=[Max_Exchange_Rate])),
    CONSTRAINT [CHK_Currencies_MinMax] CHECK (([Min_Exchange_Rate]<=[Max_Exchange_Rate]))
);
END;
GO
