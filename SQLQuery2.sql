
IF OBJECT_ID('dbo.Feedback', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Feedback
    (
        FeedbackID INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) NOT NULL,
        FeedbackType NVARCHAR(30) NOT NULL,
        Message NVARCHAR(1000) NOT NULL,
        SubmittedAt DATETIME NOT NULL
            DEFAULT GETDATE(),
        IsRead BIT NOT NULL
            DEFAULT 0,

        CONSTRAINT CK_Feedback_Type
        CHECK (FeedbackType IN
        (
            'General',
            'Website',
            'Service',
            'Delivery',
            'Suggestion',
            'Complaint'
        ))
    );
END;
