-- Crear base de datos si no existe
IF DB_ID('MantenimientoAutomotriz') IS NULL
BEGIN
    CREATE DATABASE MantenimientoAutomotriz;
END
GO

USE MantenimientoAutomotriz;
GO

-- Tabla Vehiculos
IF OBJECT_ID('Vehiculos', 'U') IS NULL
BEGIN
    CREATE TABLE Vehiculos (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Placa NVARCHAR(10) NOT NULL UNIQUE,
        Marca NVARCHAR(50) NOT NULL,
        Modelo NVARCHAR(50) NOT NULL,
        Anio INT NOT NULL CHECK (Anio BETWEEN 1900 AND 2100),
        Kilometraje INT NOT NULL CHECK (Kilometraje >= 0)
    );
END
GO

-- Tabla TiposMantenimiento
IF OBJECT_ID('TiposMantenimiento', 'U') IS NULL
BEGIN
    CREATE TABLE TiposMantenimiento (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(80) NOT NULL,
        Descripcion NVARCHAR(200) NULL
    );
END
GO

-- Tabla Mantenimientos
IF OBJECT_ID('Mantenimientos', 'U') IS NULL
BEGIN
    CREATE TABLE Mantenimientos (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        IdVehiculo INT NOT NULL,
        IdTipoMantenimiento INT NOT NULL,
        Fecha DATE NOT NULL,
        Hora TIME(0) NOT NULL,
        Kilometraje INT NOT NULL CHECK (Kilometraje >= 0),
        Estado NVARCHAR(20) NOT NULL CHECK (Estado IN ('Pendiente','En Proceso','Finalizado','Cancelado')),
        Observaciones NVARCHAR(500) NULL,
        CONSTRAINT FK_Mantenimientos_Vehiculos FOREIGN KEY (IdVehiculo)
            REFERENCES Vehiculos(Id) ON DELETE NO ACTION,
        CONSTRAINT FK_Mantenimientos_Tipos FOREIGN KEY (IdTipoMantenimiento)
            REFERENCES TiposMantenimiento(Id) ON DELETE NO ACTION
    );
END
GO

-- Insertar Vehículos
IF NOT EXISTS (SELECT 1 FROM Vehiculos)
BEGIN
    INSERT INTO Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje) VALUES
    ('ABC-1234', 'Toyota', 'Corolla', 2019, 45000),
    ('XYZ-5678', 'Chevrolet', 'Aveo', 2021, 22000),
    ('PQR-9012', 'Hyundai', 'Tucson', 2020, 38000),
    ('LMN-3456', 'Kia', 'Rio', 2018, 67000),
    ('DEF-7890', 'Mazda', 'CX-5', 2022, 15000);
END
GO

-- Insertar Tipos de Mantenimiento
IF NOT EXISTS (SELECT 1 FROM TiposMantenimiento)
BEGIN
    INSERT INTO TiposMantenimiento (Nombre, Descripcion) VALUES
    ('Cambio de aceite', 'Cambio de aceite y filtro'),
    ('Alineación y balanceo', 'Ajuste de suspensión y neumáticos'),
    ('Revisión de frenos', 'Inspección y cambio de pastillas'),
    ('Mantenimiento preventivo', 'Revisión general de 10 puntos'),
    ('Cambio de batería', 'Reemplazo de batería');
END
GO

- ================================================================================== -

USE MantenimientoAutomotriz;
GO

-- Ver los vehículos
SELECT * FROM Vehiculos;
GO

-- Ver los tipos de mantenimiento
SELECT * FROM TiposMantenimiento;
GO

-- Ver los mantenimientos guardados (con el JOIN para ver la placa y el nombre en vez del ID)
SELECT 
    m.Id, 
    v.Placa AS Vehiculo, 
    t.Nombre AS TipoMantenimiento, 
    m.Fecha, 
    m.Hora, 
    m.Kilometraje, 
    m.Estado, 
    m.Observaciones
FROM Mantenimientos m
INNER JOIN Vehiculos v ON m.IdVehiculo = v.Id
INNER JOIN TiposMantenimiento t ON m.IdTipoMantenimiento = t.Id;
GO