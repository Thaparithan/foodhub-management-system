
CREATE DATABASE food_hub;
USE food_hub;

CREATE TABLE customer_table (
    customer_id INT PRIMARY KEY,
    NIC VARCHAR(15) NOT NULL UNIQUE,
	customer_name VARCHAR(100) NOT NULL,
    contact_no VARCHAR(15) NOT NULL,
    location_no VARCHAR(10),
    lane VARCHAR(50),
    street VARCHAR(50),
    city VARCHAR(50),
    DOB DATE NOT NULL
);

CREATE TABLE order_table (
    order_no INT PRIMARY KEY,
    order_status VARCHAR(50) NOT NULL,
    order_amount DECIMAL(10,2) NOT NULL,
    payment_method VARCHAR(50) NOT NULL,
    order_date DATE NOT NULL,
    order_time TIME NOT NULL,
    dispatch_time TIME,
    customer_id INT NOT NULL,
    employee_id INT,
    staff_id INT,
    FOREIGN KEY (customer_id) REFERENCES customer_table(customer_id),
    FOREIGN KEY (employee_id) REFERENCES rider_table(employee_id),
    FOREIGN KEY (staff_id) REFERENCES staff_table(staff_id)
);


CREATE TABLE order_item_table (
    order_item_id INT PRIMARY KEY,
    order_no INT NOT NULL,
    item_no INT NOT NULL,
    quantity INT NOT NULL CHECK (quantity > 0),
    FOREIGN KEY (order_no) REFERENCES order_table(order_no),
    FOREIGN KEY (item_no) REFERENCES item_table(item_no)
);



 CREATE TABLE rider_assignment_table (
    assignment_id INT PRIMARY KEY,
    assign_date DATE NOT NULL,
    start_meter INT NOT NULL,
    end_meter INT NOT NULL,
    employee_id INT NOT NULL,
    bike_no VARCHAR(20) NOT NULL,
    FOREIGN KEY (employee_id) REFERENCES rider_table(employee_id),
    FOREIGN KEY (bike_no) REFERENCES bike_table(bike_no)
);

CREATE TABLE item_ingredient_table (
    item_ingredient_id INT PRIMARY KEY,
    item_no INT NOT NULL,
    ingredient_no INT NOT NULL,
    FOREIGN KEY (item_no) REFERENCES item_table(item_no),
    FOREIGN KEY (ingredient_no) REFERENCES ingredient_table(ingredient_no)
);


CREATE TABLE ingredient_table (
    ingredient_no INT PRIMARY KEY,
    ingredient_name VARCHAR(100) NOT NULL
);


 CREATE TABLE item_table (
    item_no INT PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    category VARCHAR(50) NOT NULL,
    price DECIMAL(10,2) NOT NULL CHECK (price > 0)
);

CREATE TABLE dependent_table (
    employee_id INT NOT NULL,
    dependent_name VARCHAR(100) NOT NULL,
    DOB DATE NOT NULL,
    relationship VARCHAR(50) NOT NULL,
    PRIMARY KEY (employee_id, dependent_name),
    FOREIGN KEY (employee_id) REFERENCES rider_table(employee_id)
);

CREATE TABLE rider_table (
    employee_id INT PRIMARY KEY,
    first_name VARCHAR(50) NOT NULL,
    middle_name VARCHAR(50),
    last_name VARCHAR(50) NOT NULL,
    NIC VARCHAR(15) NOT NULL UNIQUE,
    contact_no VARCHAR(15) NOT NULL,
    license_no VARCHAR(20) NOT NULL UNIQUE,
    location_no VARCHAR(10),
    lane VARCHAR(50),
    street VARCHAR(50),
    city VARCHAR(50),
    DOB DATE NOT NULL,
    age INT CHECK (age >= 18)
);

CREATE TABLE staff_table (
    staff_id INT PRIMARY KEY,
    staffname VARCHAR(100) NOT NULL,
    email VARCHAR(100) NOT NULL UNIQUE,
    contact VARCHAR(15) NOT NULL,
    password VARCHAR(50) NOT NULL
);


CREATE TABLE theme_table (
    theme_id INT PRIMARY KEY,
    color_name VARCHAR(50) NOT NULL,
    color_description VARCHAR(100)
);

CREATE TABLE bike_table (
    bike_no VARCHAR(20) PRIMARY KEY,
    brand VARCHAR(50) NOT NULL,
    model VARCHAR(50) NOT NULL,
    engine_no VARCHAR(50) NOT NULL UNIQUE,
    register_date DATE NOT NULL,
    theme_id INT,
    FOREIGN KEY (theme_id) REFERENCES theme_table(theme_id)
);




SELECT * FROM bike_table;
SELECT * FROM staff_table;
SELECT * FROM theme_table;
SELECT * FROM rider_table;
SELECT * FROM item_table;
 SELECT * FROM ingredient_table;
 SELECT * FROM rider_assignment_table;
 SELECT * FROM dependent_table;
 SELECT * FROM order_table;
 select * from customer_table;
 SELECT * FROM item_ingredient_table;
  SELECT * FROM order_item_table;


  INSERT INTO staff_table (
    staff_id,
    staffname,
    email,
    contact,
    password
)
VALUES (
    1,
    'Admin User',
    'admin@foodhub.lk',
    '0771234567',
    '2008'
);