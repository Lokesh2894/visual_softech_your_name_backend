-- Create Database
CREATE DATABASE IF NOT EXISTS StudentManagementDB;
USE StudentManagementDB;

-- Create Users Table
CREATE TABLE IF NOT EXISTS users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(100) NOT NULL UNIQUE,
    password VARCHAR(100) NOT NULL
);

-- Create State Name Table
CREATE TABLE IF NOT EXISTS state_name (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE
);

-- Create Student Master Table
CREATE TABLE IF NOT EXISTS student_master (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(200) NOT NULL,
    age INT NOT NULL,
    date_of_birth DATE NOT NULL,
    address VARCHAR(500) NULL,
    state_id INT NOT NULL,
    phone_number VARCHAR(20) NOT NULL,
    photos TEXT NULL,
    created_date DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_date DATETIME NULL,
    FOREIGN KEY (state_id) REFERENCES state_name(id)
);

-- Create Student Detail Table
CREATE TABLE IF NOT EXISTS student_detail (
    id INT AUTO_INCREMENT PRIMARY KEY,
    student_id INT NOT NULL,
    subject VARCHAR(100) NOT NULL,
    FOREIGN KEY (student_id) REFERENCES student_master(id) ON DELETE CASCADE
);

-- Insert Default User
INSERT INTO users (username, password) 
SELECT 'admin', 'admin123'
WHERE NOT EXISTS (SELECT 1 FROM users WHERE username = 'admin');

-- Insert Sample States
INSERT INTO state_name (name) 
SELECT 'Maharashtra'
WHERE NOT EXISTS (SELECT 1 FROM state_name WHERE name = 'Maharashtra');

INSERT INTO state_name (name) 
SELECT 'Gujarat'
WHERE NOT EXISTS (SELECT 1 FROM state_name WHERE name = 'Gujarat');

INSERT INTO state_name (name) 
SELECT 'Karnataka'
WHERE NOT EXISTS (SELECT 1 FROM state_name WHERE name = 'Karnataka');

INSERT INTO state_name (name) 
SELECT 'Tamil Nadu'
WHERE NOT EXISTS (SELECT 1 FROM state_name WHERE name = 'Tamil Nadu');
