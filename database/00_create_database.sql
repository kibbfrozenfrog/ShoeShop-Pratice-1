-- Выполнять через psql, подключившись к служебной базе postgres.
SELECT 'CREATE DATABASE shoe_order_db WITH ENCODING ''UTF8'' TEMPLATE template0'
WHERE NOT EXISTS (
    SELECT 1 FROM pg_database WHERE datname = 'shoe_order_db'
)\gexec
