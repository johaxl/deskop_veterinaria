CREATE DATABASE Veterinaria;
USE Veterinaria;

-- CLIENTES
CREATE TABLE clientes (
    num_cliente INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL,
    apellido VARCHAR(50) NOT NULL,
    cedula VARCHAR(15) NOT NULL UNIQUE,
    telefono VARCHAR(15),
    direccion VARCHAR(100)
);

-- MASCOTAS
-- Cliente 1 ── * Mascotas
CREATE TABLE mascotas (
    num_mascota INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL,
    especie VARCHAR(50),
    raza VARCHAR(50),
    caracteristicas TEXT,
    fecha_nacimiento DATE,
    sexo VARCHAR(10),
    imagen VARCHAR(255),     
    num_cliente INT NOT NULL,

    FOREIGN KEY (num_cliente)
        REFERENCES clientes(num_cliente)
);

-- VETERINARIOS
CREATE TABLE veterinarios (
    id_veterinario INT AUTO_INCREMENT PRIMARY KEY,
    cedula VARCHAR(15) NOT NULL UNIQUE,
    nombre VARCHAR(50) NOT NULL,
    apellido VARCHAR(50) NOT NULL,
    direccion VARCHAR(100),
    telefono VARCHAR(15),
    foto VARCHAR(255)      
);


-- CONSULTAS
-- Cliente 1 ── * Consultas
-- Mascota 1 ── * Consultas
-- Veterinario 1 ── * Consultas

CREATE TABLE consultas (
    id_consulta INT AUTO_INCREMENT PRIMARY KEY,
    num_cliente INT NOT NULL,
    num_mascota INT NOT NULL,
    id_veterinario INT NOT NULL,
    sintomas TEXT,
    motivo_consulta TEXT,
    tratamiento TEXT,
    fecha_consulta DATETIME DEFAULT CURRENT_TIMESTAMP,

    FOREIGN KEY (num_cliente)
        REFERENCES clientes(num_cliente),

    FOREIGN KEY (num_mascota)
        REFERENCES mascotas(num_mascota),

    FOREIGN KEY (id_veterinario)
        REFERENCES veterinarios(id_veterinario)
);
