-- 1) Verifica la estructura actual (ejecuta en tu cliente MySQL)
SHOW CREATE TABLE productos;

-- 2) Si la columna Nombre está definida como entero y debe contener texto, cámbiala a VARCHAR:
ALTER TABLE productos MODIFY COLUMN Nombre VARCHAR(255) NOT NULL;