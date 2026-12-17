CREATE DATABASE StudentCabinetDB;
GO

USE StudentCabinetDB;
GO

-- 1. Таблиця вибіркових дисциплін
CREATE TABLE Disciplines (
    discipline_id INT IDENTITY(1,1) PRIMARY KEY,
    title NVARCHAR(100) NOT NULL,
    teacher NVARCHAR(100) NOT NULL,
    credits INT NOT NULL,
    max_seats INT NOT NULL,
    department NVARCHAR(50) NOT NULL
);
GO

-- 2. Таблиця студентів
CREATE TABLE Students (
    student_id INT IDENTITY(1,1) PRIMARY KEY,
    SNP NVARCHAR(100) NOT NULL,
    group_name NVARCHAR(20) NOT NULL,
    course_year INT NOT NULL,
    email NVARCHAR(100) NOT NULL
);
GO

-- 3. Підпорядкована таблиця заяв на вибір (зв'язок 1:M)
CREATE TABLE Selections (
    selection_id INT IDENTITY(1,1) PRIMARY KEY,
    student_id INT NOT NULL,
    discipline_id INT NOT NULL,
    selection_date DATE NOT NULL,
    priority INT NOT NULL,
    status NVARCHAR(50) NOT NULL,
    CONSTRAINT FK_Selections_Students FOREIGN KEY (student_id) 
        REFERENCES Students(student_id) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT FK_Selections_Disciplines FOREIGN KEY (discipline_id) 
        REFERENCES Disciplines(discipline_id) ON DELETE CASCADE ON UPDATE CASCADE
);
GO

-- Тестове наповнення (по 5 записів у кожну таблицю)
INSERT INTO Disciplines (title, teacher, credits, max_seats, department) VALUES
(N'Хмарні сервіси та DevOps', N'Коваленко О. В.', 5, 30, N'ПІ'),
(N'Проектування UI/UX інтерфейсів', N'Мельник І. С.', 4, 25, N'ІТ'),
(N'Машинне навчання та Data Science', N'Шевченко Д. М.', 6, 20, N'ШІ'),
(N'Безпека вебзастосунків', N'Бондаренко В. П.', 4, 30, N'КБ'),
(N'Розробка на C# .NET', N'Ткаченко Ю. В.', 5, 25, N'ПІ');

INSERT INTO Students (SNP, group_name, course_year, email) VALUES
(N'Михайличенко З. О.', N'ПЗПІ-24-1', 2, N'zlata.mykh@nure.ua'),
(N'Костенко Д. А.', N'ПЗПІ-24-1', 2, N'denys.kost@nure.ua'),
(N'Сидоренко А. С.', N'ПЗПІ-24-2', 2, N'anna.syd@nure.ua'),
(N'Кравчук М. І.', N'ПЗПІ-24-3', 2, N'maksym.krav@nure.ua'),
(N'Лисенко К. Ю.', N'ПЗПІ-24-2', 2, N'kateryna.lys@nure.ua');

INSERT INTO Selections (student_id, discipline_id, selection_date, priority, status) VALUES
(1, 1, '2026-10-15', 1, N'Підтверджено'),
(1, 2, '2026-10-15', 2, N'Підтверджено'),
(2, 1, '2026-10-16', 1, N'Підтверджено'),
(3, 3, '2026-10-17', 1, N'Очікує'),
(4, 4, '2026-10-18', 1, N'Очікує'),
(5, 5, '2026-10-19', 1, N'Підтверджено');
GO