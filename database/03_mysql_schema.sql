CREATE DATABASE sistema_becas

CREATE TABLE tipos_beca (
    id_tipo INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    monto_mensual DECIMAL(10, 2) NOT NULL,
    cupo_anual INT NOT NULL,
    activo TINYINT(1) DEFAULT 1
);


CREATE TABLE aspirantes (
    id_aspirante INT AUTO_INCREMENT PRIMARY KEY,
    dui VARCHAR(10) UNIQUE NOT NULL,
    nombres VARCHAR(100) NOT NULL,
    apellidos VARCHAR(100) NOT NULL,
    fecha_nacimiento DATE NOT NULL,
    sexo CHAR(1) NOT NULL,
    telefono VARCHAR(9) NOT NULL,
    correo VARCHAR(100) NULL,
    institucion_estudio VARCHAR(150) NOT NULL,
    promedio DECIMAL(4, 2) NOT NULL,
    ingreso_familiar DECIMAL(10, 2) NOT NULL,
    id_tipo INT,
    FOREIGN KEY (id_tipo) REFERENCES tipos_beca(id_tipo)
);