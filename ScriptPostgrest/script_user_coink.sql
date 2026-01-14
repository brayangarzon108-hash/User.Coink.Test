-- Tabla de Países
CREATE TABLE country (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE
);

-- Tabla de Departamentos
CREATE TABLE department (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    country_id INT NOT NULL,
    CONSTRAINT fk_department_country
        FOREIGN KEY (country_id)
        REFERENCES country(id)
        ON DELETE RESTRICT
);

-- Tabla de Municipios
CREATE TABLE city (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    department_id INT NOT NULL,
    CONSTRAINT fk_city_department
        FOREIGN KEY (department_id)
        REFERENCES department(id)
        ON DELETE RESTRICT
);

-- Tabla de Usuarios
CREATE TABLE app_user (
    id SERIAL PRIMARY KEY,
    full_name VARCHAR(150) NOT NULL,
    phone VARCHAR(20),
    address VARCHAR(200),
    country_id INT NOT NULL,
    department_id INT NOT NULL,
    city_id INT NOT NULL,
    CONSTRAINT fk_user_country
        FOREIGN KEY (country_id)
        REFERENCES country(id),
    CONSTRAINT fk_user_department
        FOREIGN KEY (department_id)
        REFERENCES department(id),
    CONSTRAINT fk_user_city
        FOREIGN KEY (city_id)
        REFERENCES city(id)
);
