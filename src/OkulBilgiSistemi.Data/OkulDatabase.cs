using System;
using System.Data;
using System.Data.SqlClient;

namespace OkulBilgiSistemi.Data
{
    public static class OkulDatabase
    {
        private static readonly object LockObject = new object();
        private static bool checkedOnce;

        public static void EnsureCreated()
        {
            if (checkedOnce)
            {
                return;
            }

            lock (LockObject)
            {
                if (checkedOnce)
                {
                    return;
                }

                var builder = new SqlConnectionStringBuilder(ConnectionStringProvider.ProviderConnectionString);
                var databaseName = builder.InitialCatalog;

                if (string.IsNullOrWhiteSpace(databaseName))
                {
                    throw new InvalidOperationException("Bağlantı cümlesinde veritabanı adı bulunamadı.");
                }

                CreateDatabaseIfNeeded(builder, databaseName);
                CreateTablesIfNeeded(builder);
                SeedDataIfNeeded(builder);
                checkedOnce = true;
            }
        }

        private static void CreateDatabaseIfNeeded(SqlConnectionStringBuilder builder, string databaseName)
        {
            var masterBuilder = new SqlConnectionStringBuilder(builder.ConnectionString)
            {
                InitialCatalog = "master"
            };

            using (var connection = new SqlConnection(masterBuilder.ConnectionString))
            using (var command = connection.CreateCommand())
            {
                connection.Open();
                command.CommandText = "SELECT DB_ID(@name)";
                command.Parameters.Add("@name", SqlDbType.NVarChar, 128).Value = databaseName;
                var exists = command.ExecuteScalar() != DBNull.Value;

                if (!exists)
                {
                    command.Parameters.Clear();
                    command.CommandText = "CREATE DATABASE " + Bracket(databaseName);
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void CreateTablesIfNeeded(SqlConnectionStringBuilder builder)
        {
            Execute(builder.ConnectionString, @"
IF OBJECT_ID(N'dbo.Faculties', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Faculties
    (
        FacultyId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Faculties PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        DeanName NVARCHAR(100) NULL,
        Phone NVARCHAR(25) NULL,
        Email NVARCHAR(120) NULL,
        EstablishedYear INT NOT NULL
    )
END

IF OBJECT_ID(N'dbo.Departments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Departments
    (
        DepartmentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Departments PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        FacultyId INT NOT NULL,
        Quota INT NOT NULL,
        Phone NVARCHAR(25) NULL
    )
END

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        StudentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Students PRIMARY KEY,
        StudentNumber NVARCHAR(20) NOT NULL,
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL,
        DepartmentId INT NOT NULL,
        RegistrationYear INT NOT NULL,
        Email NVARCHAR(120) NULL,
        Status NVARCHAR(30) NOT NULL
    )
END

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Departments_Faculties')
BEGIN
    ALTER TABLE dbo.Departments
    ADD CONSTRAINT FK_Departments_Faculties FOREIGN KEY (FacultyId) REFERENCES dbo.Faculties(FacultyId)
END

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Students_Departments')
BEGIN
    ALTER TABLE dbo.Students
    ADD CONSTRAINT FK_Students_Departments FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments(DepartmentId)
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Faculties_Name' AND object_id = OBJECT_ID(N'dbo.Faculties'))
BEGIN
    CREATE UNIQUE INDEX UX_Faculties_Name ON dbo.Faculties(Name)
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Departments_Faculty_Name' AND object_id = OBJECT_ID(N'dbo.Departments'))
BEGIN
    CREATE UNIQUE INDEX UX_Departments_Faculty_Name ON dbo.Departments(FacultyId, Name)
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Students_Number' AND object_id = OBJECT_ID(N'dbo.Students'))
BEGIN
    CREATE UNIQUE INDEX UX_Students_Number ON dbo.Students(StudentNumber)
END");
        }

        private static void SeedDataIfNeeded(SqlConnectionStringBuilder builder)
        {
            Execute(builder.ConnectionString, @"
IF NOT EXISTS (SELECT 1 FROM dbo.Faculties)
BEGIN
    INSERT INTO dbo.Faculties (Name, DeanName, Phone, Email, EstablishedYear)
    VALUES
    (N'Mühendislik Fakültesi', N'Prof. Dr. Selin Karaca', N'0212 450 10 10', N'muhendislik@okul.edu.tr', 1998),
    (N'İktisadi ve İdari Bilimler Fakültesi', N'Prof. Dr. Murat Aydın', N'0212 450 20 20', N'iibf@okul.edu.tr', 2001),
    (N'Eğitim Fakültesi', N'Prof. Dr. Aylin Şahin', N'0212 450 30 30', N'egitim@okul.edu.tr', 2005),
    (N'Fen Edebiyat Fakültesi', N'Prof. Dr. Kemal Güneş', N'0212 450 40 40', N'fenedebiyat@okul.edu.tr', 1995)

    DECLARE @muhendislik INT = (SELECT FacultyId FROM dbo.Faculties WHERE Name = N'Mühendislik Fakültesi')
    DECLARE @iibf INT = (SELECT FacultyId FROM dbo.Faculties WHERE Name = N'İktisadi ve İdari Bilimler Fakültesi')
    DECLARE @egitim INT = (SELECT FacultyId FROM dbo.Faculties WHERE Name = N'Eğitim Fakültesi')
    DECLARE @fen INT = (SELECT FacultyId FROM dbo.Faculties WHERE Name = N'Fen Edebiyat Fakültesi')

    INSERT INTO dbo.Departments (Name, FacultyId, Quota, Phone)
    VALUES
    (N'Bilgisayar Mühendisliği', @muhendislik, 70, N'0212 450 11 01'),
    (N'Elektrik Elektronik Mühendisliği', @muhendislik, 60, N'0212 450 11 02'),
    (N'İşletme', @iibf, 90, N'0212 450 21 01'),
    (N'Uluslararası Ticaret', @iibf, 65, N'0212 450 21 02'),
    (N'Rehberlik ve Psikolojik Danışmanlık', @egitim, 55, N'0212 450 31 01'),
    (N'Türk Dili ve Edebiyatı', @fen, 50, N'0212 450 41 01')

    DECLARE @bilgisayar INT = (SELECT DepartmentId FROM dbo.Departments WHERE Name = N'Bilgisayar Mühendisliği')
    DECLARE @elektrik INT = (SELECT DepartmentId FROM dbo.Departments WHERE Name = N'Elektrik Elektronik Mühendisliği')
    DECLARE @isletme INT = (SELECT DepartmentId FROM dbo.Departments WHERE Name = N'İşletme')
    DECLARE @ticaret INT = (SELECT DepartmentId FROM dbo.Departments WHERE Name = N'Uluslararası Ticaret')
    DECLARE @pdr INT = (SELECT DepartmentId FROM dbo.Departments WHERE Name = N'Rehberlik ve Psikolojik Danışmanlık')
    DECLARE @edebiyat INT = (SELECT DepartmentId FROM dbo.Departments WHERE Name = N'Türk Dili ve Edebiyatı')

    INSERT INTO dbo.Students (StudentNumber, FirstName, LastName, DepartmentId, RegistrationYear, Email, Status)
    VALUES
    (N'20240001', N'Zeynep', N'Çelik', @bilgisayar, 2024, N'zeynep.celik@ogr.okul.edu.tr', N'Aktif'),
    (N'20240002', N'Emir', N'Yılmaz', @bilgisayar, 2024, N'emir.yilmaz@ogr.okul.edu.tr', N'Aktif'),
    (N'20230017', N'Deniz', N'Öztürk', @elektrik, 2023, N'deniz.ozturk@ogr.okul.edu.tr', N'Aktif'),
    (N'20220031', N'Ece', N'Şimşek', @isletme, 2022, N'ece.simsek@ogr.okul.edu.tr', N'Aktif'),
    (N'20210044', N'Kerem', N'Arslan', @ticaret, 2021, N'kerem.arslan@ogr.okul.edu.tr', N'Mezun'),
    (N'20230052', N'Elif', N'Kaya', @pdr, 2023, N'elif.kaya@ogr.okul.edu.tr', N'Aktif'),
    (N'20220078', N'Burak', N'Güven', @edebiyat, 2022, N'burak.guven@ogr.okul.edu.tr', N'Aktif')
END");
        }

        private static void Execute(string connectionString, string sql)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = connection.CreateCommand())
            {
                connection.Open();
                command.CommandText = sql;
                command.CommandTimeout = 60;
                command.ExecuteNonQuery();
            }
        }

        private static string Bracket(string value)
        {
            return "[" + value.Replace("]", "]]") + "]";
        }
    }
}
