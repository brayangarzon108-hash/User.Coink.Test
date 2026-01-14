

	CREATE OR REPLACE PROCEDURE sp_create_user(
    IN p_full_name VARCHAR,
    IN p_phone VARCHAR,
    IN p_address VARCHAR,
    IN p_country_id INT,
    IN p_department_id INT,
    IN p_city_id INT,
    OUT p_new_id INT
)
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO app_user(full_name, phone, address, country_id, department_id, city_id)
    VALUES (p_full_name, p_phone, p_address, p_country_id, p_department_id, p_city_id)
    RETURNING id INTO p_new_id;
END;
$$;