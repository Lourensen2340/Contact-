CREATE TABLE Contacts (
    Id SERIAL PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    MobilePhone VARCHAR(20) NOT NULL,
    JobTitle VARCHAR(100),
    BirthDate DATE
);

INSERT INTO Contacts (Name, MobilePhone, JobTitle, BirthDate) VALUES
    ('Иван Иванов', '+375291234567', 'Разработчик', '1990-05-15'),
    ('Мария Петрова', '+375332345678', 'Дизайнер', '1985-08-22');
