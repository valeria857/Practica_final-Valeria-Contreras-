CREATE DATABASE sistema_becas;
GO
USE sistema_becas;

CREATE TABLE tipos_beca (
    id_tipo INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(60) NOT NULL UNIQUE,
    monto_mensual DECIMAL(8,2) NOT NULL,
    cupo_anual INT NOT NULL,
    activo BIT NOT NULL DEFAULT 1
);

CREATE TABLE aspirantes (
    id_aspirante INT IDENTITY(1,1) PRIMARY KEY,
    dui VARCHAR(10) NOT NULL UNIQUE,
    nombres VARCHAR(60) NOT NULL,
    apellidos VARCHAR(60) NOT NULL,
    fecha_nacimiento DATE NOT NULL,
    sexo CHAR(1) NOT NULL CHECK (sexo IN ('F', 'M')),
    telefono VARCHAR(9) NOT NULL,
    correo VARCHAR(80) NULL,
    institucion_estudio VARCHAR(100) NOT NULL,
    promedio DECIMAL(4,2) NOT NULL,
    ingreso_familiar DECIMAL(8,2) NOT NULL,
    id_tipo INT NOT NULL,
    fecha_registro DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (id_tipo) REFERENCES tipos_beca(id_tipo)
);
