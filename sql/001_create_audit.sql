CREATE DATABASE ComplaintTriage;
GO
USE ComplaintTriage;
GO

CREATE TABLE dbo.ComplaintAudit
(
    Id           BIGINT IDENTITY(1,1) PRIMARY KEY,
    MessageId    NVARCHAR(450)  NOT NULL,   -- email Message-ID header
    FromAddress  NVARCHAR(320)  NULL,
    Subject      NVARCHAR(500)  NULL,
    BodyText     NVARCHAR(MAX)  NULL,
    ReceivedUtc  DATETIME2(0)   NULL,
    Status       VARCHAR(20)    NOT NULL,   -- Processed | HumanReview
    Category     NVARCHAR(100)  NULL,
    Urgency      NVARCHAR(50)   NULL,
    Summary      NVARCHAR(200)  NULL,
    Attempts     TINYINT        NOT NULL DEFAULT 0,
    ErrorDetail  NVARCHAR(MAX)  NULL,
    ModelId      NVARCHAR(100)  NULL,
    ProcessedUtc DATETIME2(0)   NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_ComplaintAudit_MessageId UNIQUE (MessageId),
    CONSTRAINT CK_ComplaintAudit_Status CHECK (Status IN ('Processed','HumanReview'))
);
GO

SELECT COUNT(*) AS Rows FROM dbo.ComplaintAudit;