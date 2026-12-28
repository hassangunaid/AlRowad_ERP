-- Table: [dbo].[Currency_Rates_History] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Currency_Rates_History', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Currency_Rates_History] (
    [History_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Cur_ID] [int] NOT NULL,
    [Exchange_Rate] [decimal](18, 4) NOT NULL,
    [Min_Exchange_Rate] [decimal](18, 4) NOT NULL,
    [Max_Exchange_Rate] [decimal](18, 4) NOT NULL,
    [Change_Date] [datetime] NULL CONSTRAINT [DF__Currency___Chang__68336F3E] DEFAULT (getdate()),
    [Modified_By] [int] NULL,
    CONSTRAINT [PK__Currency__A6BABA3752DF74FE] PRIMARY KEY CLUSTERED ([History_ID] ASC),
    CONSTRAINT [CHK_History_MinMax] CHECK (([Min_Exchange_Rate]<=[Max_Exchange_Rate]))
);
END;
GO
