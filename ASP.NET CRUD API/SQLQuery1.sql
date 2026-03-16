CREATE DATABASE crud_api2406c2;
USE crud_api2406c2;
CREATE TABLE students(ID INT PRIMARY KEY IDENTITY(1,1), StdName VARCHAR(255), StdEmail VARCHAR(100))

INSERT INTO students VALUES('Abc', 'abc@gmail.com')
SELECT * FROM students;