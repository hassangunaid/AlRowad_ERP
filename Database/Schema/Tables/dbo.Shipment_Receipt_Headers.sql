-- Table: [dbo].[Shipment_Receipt_Headers] (schema-only executable DDL)
IF OBJECT_ID(N'dbo.Shipment_Receipt_Headers', N'U') IS NULL
BEGIN
CREATE TABLE [dbo].[Shipment_Receipt_Headers] (
    [Shipment_ID] [int] IDENTITY(1, 1) NOT NULL,
    [Shipment_Code] [nvarchar](30) NOT NULL,
    [Receipt_Date] [datetime] NOT NULL CONSTRAINT [DF__Shipment___Recei__1F4E99FE] DEFAULT (getdate()),
    [Driver_Name] [nvarchar](120) NOT NULL,
    [Vehicle_Number] [nvarchar](50) NULL,
    [Driver_Phone] [nvarchar](50) NULL,
    [Status_Code] [nvarchar](20) NOT NULL CONSTRAINT [DF__Shipment___Statu__2042BE37] DEFAULT ('ESTIMATED'),
    [Total_Estimated_Value] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Shipment___Total__2136E270] DEFAULT ((0.00)),
    [Total_Actual_Value] [decimal](18, 4) NOT NULL CONSTRAINT [DF__Shipment___Total__222B06A9] DEFAULT ((0.00)),
    [Notes] [nvarchar](300) NULL,
    [Created_By] [int] NULL,
    [Created_At] [datetime] NULL CONSTRAINT [DF__Shipment___Creat__231F2AE2] DEFAULT (getdate()),
    [Updated_By] [int] NULL,
    [Updated_At] [datetime] NULL,
    [Is_Deleted] [bit] NOT NULL CONSTRAINT [DF_Shipment_IsDeleted] DEFAULT ((0)),
    [RowVersion] rowversion NOT NULL,
    CONSTRAINT [PK__Shipment__438FE282C06FEC1A] PRIMARY KEY CLUSTERED ([Shipment_ID] ASC),
    CONSTRAINT [UQ__Shipment__39F73035F2E6FC73] UNIQUE NONCLUSTERED ([Shipment_Code] ASC)
);
END;
GO
