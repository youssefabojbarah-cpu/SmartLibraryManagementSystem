USE SmartLibraryDB;
GO

ALTER TABLE Books
ADD CONSTRAINT FK_Books_Categories
FOREIGN KEY (CategoryId)
REFERENCES Categories(CategoryId);
GO

ALTER TABLE BorrowRecords
ADD CONSTRAINT FK_BorrowRecords_Books
FOREIGN KEY (BookId)
REFERENCES Books(BookId);
GO

ALTER TABLE BorrowRecords
ADD CONSTRAINT FK_BorrowRecords_Users
FOREIGN KEY (UserId)
REFERENCES Users(UserId);
GO

ALTER TABLE Users
ADD CONSTRAINT UQ_Users_Email
UNIQUE (Email);
GO

ALTER TABLE Users
ADD CONSTRAINT UQ_Users_PhoneNumber
UNIQUE (PhoneNumber);
GO

ALTER TABLE Books
ADD CONSTRAINT UQ_Books_ISBN
UNIQUE (ISBN);
GO

ALTER TABLE Categories
ADD CONSTRAINT UQ_Categories_Name
UNIQUE (Name);
GO

ALTER TABLE Books
ADD CONSTRAINT CK_Books_Quantity
CHECK (Quantity >= 0);
GO

ALTER TABLE Books
ADD CONSTRAINT CK_Books_AvailableQuantity
CHECK (AvailableQuantity >= 0);
GO

ALTER TABLE Books
ADD CONSTRAINT CK_Books_AvailableQuantity_LessThanOrEqual_Quantity
CHECK (Quantity >= AvailableQuantity);
GO

ALTER TABLE Books
ADD CONSTRAINT CK_Books_PublishedYear
CHECK 
(
	PublishedYear BETWEEN 1900 AND YEAR(GETDATE())
);
GO

ALTER TABLE Users
ADD CONSTRAINT CK_Users_Role
CHECK (Role IN (1,2));
GO

ALTER TABLE BorrowRecords
ADD CONSTRAINT DF_BorrowRecords_BorrowDate
DEFAULT SYSDATETIME() FOR BorrowDate;
GO