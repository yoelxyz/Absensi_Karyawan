CREATE DATABASE SistemKaryawanDB;
GO

USE SistemKaryawanDB;
GO

-- Tabel Admin
CREATE TABLE Admin (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL,
    Password NVARCHAR(50) NOT NULL
);

-- Tabel Karyawan
CREATE TABLE Karyawan (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nama NVARCHAR(100),
    Username NVARCHAR(50),
    Password NVARCHAR(50)
  
);

-- Insert untuk Admin (2 data)
INSERT INTO Admin (Username, Password)
VALUES 
('admin1', 'admin123'),
('superadmin', 'securepass');

-- Insert untuk Karyawan (5 data, termasuk Taura dan Yoel)
INSERT INTO Karyawan (Nama, Username, Password)
VALUES 
('Taura Aydinarafa', 'taura_a', 'taura123'),
('Yoel Hizkia Yacob', 'yoelhz', 'yoelpass'),
('Laras Putri', 'laras_p', 'laras456'),
('Rizky Ramadhan', 'rizky_r', 'rizky789'),
('Michelle Tania', 'michelle_t', 'michelle321');


-- Tabel Absensi
CREATE TABLE Absensi (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IdKaryawan INT NOT NULL,
    Tanggal DATETIME NOT NULL,
    JamMasuk TIME,
    JamKeluar TIME,
    FOREIGN KEY (IdKaryawan) REFERENCES Karyawan(Id)
);

CREATE TABLE PengajuanIzin (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    IdKaryawan INT FOREIGN KEY REFERENCES Karyawan(Id),
    JenisIzin VARCHAR(50), -- Sakit / Dinas / Cuti
    TanggalAwal DATE,
    TanggalAkhir DATE,
    Keterangan TEXT
);

select*from Karyawan ;
select*from Admin ;
select*from Absensi ;

SELECT * FROM Absensi;
SELECT * FROM PengajuanIzin;

SELECT 
    A.Id,
    K.Nama AS NamaKaryawan,
    A.Tanggal,
    A.JamMasuk,
    A.JamKeluar
FROM Absensi A
JOIN Karyawan K ON A.IdKaryawan = K.Id;

CREATE TABLE AbsensiNamaKaryawan (
    Id INT PRIMARY KEY,
    NamaKaryawan NVARCHAR(100),
    Tanggal DATETIME,
    JamMasuk TIME,
    JamKeluar TIME
);

INSERT INTO AbsensiNamaKaryawan (Id, NamaKaryawan, Tanggal, JamMasuk, JamKeluar)
SELECT 
    A.Id,
    K.Nama,
    A.Tanggal,
    A.JamMasuk,
    A.JamKeluar
FROM Absensi A
JOIN Karyawan K ON A.IdKaryawan = K.Id;

SELECT * FROM AbsensiNamaKaryawan;

SELECT 
    A.Id,
    K.Nama AS NamaKaryawan,
    A.Tanggal,
    ISNULL(A.JamMasuk, '00:00:00') AS JamMasuk,
    ISNULL(A.JamKeluar, '00:00:00') AS JamKeluar
FROM Absensi A
JOIN Karyawan K ON A.IdKaryawan = K.Id

INSERT INTO AbsensiNamaKaryawan (Id, NamaKaryawan, Tanggal, JamMasuk, JamKeluar)
SELECT 
    A.Id,
    K.Nama,
    A.Tanggal,
    A.JamMasuk,
    A.JamKeluar
FROM Absensi A
JOIN Karyawan K ON A.IdKaryawan = K.Id
WHERE NOT EXISTS (
    SELECT 1 FROM AbsensiNamaKaryawan ANK WHERE ANK.Id = A.Id
);