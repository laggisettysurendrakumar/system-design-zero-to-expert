CREATE ROLE orders_lab LOGIN PASSWORD 'orders_local';
CREATE ROLE inventory_lab LOGIN PASSWORD 'inventory_local';
CREATE ROLE payments_lab LOGIN PASSWORD 'payments_local';
CREATE DATABASE orders_lab OWNER orders_lab;
CREATE DATABASE inventory_lab OWNER inventory_lab;
CREATE DATABASE payments_lab OWNER payments_lab;
REVOKE ALL ON DATABASE orders_lab FROM PUBLIC;
REVOKE ALL ON DATABASE inventory_lab FROM PUBLIC;
REVOKE ALL ON DATABASE payments_lab FROM PUBLIC;
