USE SmartLibraryDB;
GO

INSERT INTO Categories (Name, Description)
VALUES
('Programming', 'Programming Books'),
('Algorithms', 'Algorithms Books'),
('Software Engineering', 'Software Engineering Books');
GO

INSERT INTO Users (Name, PhoneNumber, Email, Role)
VALUES
('Youssef Abu Jbarah', '011075299129', 'youssef123@gmail.com', 1),
('Ahmed Mohamed', '0238328231', 'ahmed123@gmail.com', 2);
GO

INSERT INTO Books
(
    Title,
    Author,
    ISBN,
    PublishedYear,
    Quantity,
    AvailableQuantity,
    CategoryId
)
VALUES
('Clean Code',
 'Robert C. Martin',
 '9780132350884',
 2008,
 5,
 5,
 3),

('CLR via C#',
 'Jeffrey Richter',
 '9780735667457',
 2012,
 12,
 12,
 3),

('Introduction to Algorithms',
 'Thomas H. Cormen',
 '9780262033848',
 2009,
 9,
 9,
 2),

('The Pragmatic Programmer',
 'Andrew Hunt',
 '9780201616224',
 1999,
 7,
 7,
 3),

('Design Patterns',
 'Erich Gamma',
 '9780201633610',
 1994,
 6,
 6,
 3);
GO