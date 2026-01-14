CREATE OR REPLACE FUNCTION sp_get_users()
RETURNS TABLE (
    id INT,
    full_name VARCHAR,
    phone VARCHAR,
    address VARCHAR,
    country VARCHAR,
    department VARCHAR,
    city VARCHAR
)
AS $$
BEGIN
    RETURN QUERY
    SELECT 
        u.id,
        u.full_name,
        u.phone,
        u.address,
        c.name  AS country,
        d.name  AS department,
        ci.name AS city
    FROM app_user u
    INNER JOIN country c     ON c.id = u.country_id
    INNER JOIN department d  ON d.id = u.department_id
    INNER JOIN city ci       ON ci.id = u.city_id
    ORDER BY u.id;
END;
$$ LANGUAGE plpgsql;
