CREATE LOGIN admin_user 
WITH PASSWORD = 'CHANGE_ME_STRONG_PASSWORD';

USE food_hub;

CREATE USER admin_user FOR LOGIN admin_user;

GRANT SELECT, INSERT, UPDATE, DELETE ON customer_table TO admin_user;

SELECT * FROM customer_table;

REVOKE DELETE ON customer_table FROM admin_user;