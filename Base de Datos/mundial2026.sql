-- Crear Base de Datos
CREATE DATABASE IF NOT EXISTS mundial2026;
USE mundial2026;

-- Tabla de Equipos
CREATE TABLE IF NOT EXISTS Equipos (
    IdEquipo INT AUTO_INCREMENT PRIMARY KEY,
    NombreEquipo VARCHAR(100) NOT NULL,
    Pais VARCHAR(100) NOT NULL,
    Confederacion VARCHAR(50),
    DirectorTecnico VARCHAR(100),
    FechaRegistro DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- Tabla de Jugadores
CREATE TABLE IF NOT EXISTS Jugadores (
    IdJugador INT AUTO_INCREMENT PRIMARY KEY,
    NombreJugador VARCHAR(100) NOT NULL,
    Apellido VARCHAR(100) NOT NULL,
    Posicion VARCHAR(50),
    Numero INT,
    FechaNacimiento DATE,
    IdEquipo INT NOT NULL,
    FechaRegistro DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (IdEquipo) REFERENCES Equipos(IdEquipo) ON DELETE CASCADE
);

-- Insertar datos de ejemplo
INSERT INTO Equipos (NombreEquipo, Pais, Confederacion, DirectorTecnico) VALUES
('Argentina', 'Argentina', 'CONMEBOL', 'Lionel Scaloni'),
('Brasil', 'Brasil', 'CONMEBOL', 'Dorival Júnior'),
('Francia', 'Francia', 'UEFA', 'Didier Deschamps'),
('Alemania', 'Alemania', 'UEFA', 'Julian Nagelsmann');

INSERT INTO Jugadores (NombreJugador, Apellido, Posicion, Numero, FechaNacimiento, IdEquipo) VALUES
('Lionel', 'Messi', 'Delantero', 10, '1987-06-24', 1),
('Ángel', 'Di María', 'Extremo', 11, '1988-02-14', 1),
('Neymar', 'da Silva', 'Delantero', 10, '1992-02-05', 2),
('Vinícius', 'Júnior', 'Extremo', 7, '2000-07-12', 2),
('Kylian', 'Mbappé', 'Delantero', 10, '1998-12-20', 3),
('Jude', 'Bellingham', 'Centrocampista', 22, '2003-06-29', 4);
