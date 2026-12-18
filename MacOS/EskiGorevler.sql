-- SQL Server 2016 ve üzeri. Eski veritabanında çalıştırın.
SELECT Id, name, topic, body, CONVERT(char(10), startingDate, 23) AS startingDate,
       CONVERT(char(10), endDate, 23) AS endDate, [ısConfirmed] AS confirmed, FeedBack
FROM dbo.Duty ORDER BY Id FOR JSON PATH;
