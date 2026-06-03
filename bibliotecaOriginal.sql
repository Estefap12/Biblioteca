USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'BibliotecaDB')
    DROP DATABASE BibliotecaDB;
GO

CREATE DATABASE BibliotecaDB;
GO

USE BibliotecaDB;
GO

CREATE TABLE usuarios(
    nombre VARCHAR(40) PRIMARY KEY,
    password VARCHAR(255) NOT NULL
);

CREATE TABLE libros(
    codigo INT PRIMARY KEY,
    titulo VARCHAR(40) NOT NULL,
    autor VARCHAR(80) NOT NULL
);

CREATE TABLE suscriptores(
    documento VARCHAR(15) PRIMARY KEY,
    nombre VARCHAR(30),
    direccion VARCHAR(30)
);

CREATE TABLE prestamos(
    docsuscriptor VARCHAR(15) NOT NULL,
    codigolibro INT,
    fechaprestamo DATE NOT NULL,
    fechadevolucion DATE,
    PRIMARY KEY (codigolibro, fechaprestamo),
    FOREIGN KEY (docsuscriptor) REFERENCES suscriptores(documento),
    FOREIGN KEY (codigolibro) REFERENCES libros(codigo)
);

INSERT INTO usuarios VALUES ('admin','123456789');

INSERT INTO suscriptores VALUES
    ('111','Juan Perez','Cra 1 #1-1'),
    ('222','Luis Lopez','Cra 2 #1-1'),
    ('333','Ana Herrero','Cra 3 #1-1');

INSERT INTO libros VALUES
    (1,'Cien años de soledad','Gabriel García Márquez'),
    (2,'María','Jorge Isaacs'),
    (25,'La Vorágine','José Eustasio Rivera'),
    (42,'La casa de las dos palmas','Manuel Mejía Vallejo');

INSERT INTO prestamos VALUES
    ('111',1,'2019-08-10','2019-08-12'),
    ('111',1,'2019-08-15',null),
    ('222',25,'2019-08-10','2019-08-13'),
    ('222',42,'2019-08-10',null),
    ('222',25,'2019-08-15',null),
    ('333',42,'2019-08-02','2019-08-05'),
    ('222',2,'2019-08-02','2019-08-05');
GO