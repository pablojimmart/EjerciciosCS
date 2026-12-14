-- Base de datos de Cinekistan (SQLite)
CREATE TABLE IF NOT EXISTS Peliculas (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    Titulo    TEXT    NOT NULL,
    Director  TEXT    NOT NULL,
    Anio      INTEGER NOT NULL,
    Pin       TEXT    NOT NULL,
    Formato   TEXT    NOT NULL,   -- Streaming | DVD | Blu-ray
    Precio    REAL    NOT NULL,   -- 3.99 | 9.99 | 14.99 según el formato
    Estado    TEXT    NOT NULL,   -- Vista | Pendiente
    Nota      INTEGER NOT NULL DEFAULT 0
);

INSERT INTO Peliculas (Titulo, Director, Anio, Pin, Formato, Precio, Estado, Nota) VALUES
('Interstellar',      'Christopher Nolan',      2014, '1234', 'Blu-ray',   14.99, 'Vista',     9),
('Blade Runner 2049', 'Denis Villeneuve',       2017, '1234', 'DVD',        9.99, 'Vista',     8),
('Dune: Parte Dos',   'Denis Villeneuve',       2024, '1234', 'Streaming',  3.99, 'Pendiente', 0),
('Matrix',            'Lana y Lilly Wachowski', 1999, '1234', 'DVD',        9.99, 'Vista',     9),
('La llegada',        'Denis Villeneuve',       2016, '1234', 'Streaming',  3.99, 'Pendiente', 0),
('Memento',           'Christopher Nolan',      2000, '1234', 'Blu-ray',   14.99, 'Pendiente', 0);
