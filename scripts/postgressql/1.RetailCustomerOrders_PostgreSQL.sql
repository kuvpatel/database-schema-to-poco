
-- DROP TABLES
-- =====================================================

DROP TABLE IF EXISTS orders;
DROP TABLE IF EXISTS products;
DROP TABLE IF EXISTS categories;
DROP TABLE IF EXISTS customers;

-- =====================================================
-- CUSTOMERS
-- =====================================================

CREATE TABLE customers (
    customer_id SERIAL PRIMARY KEY,
    first_name VARCHAR(50) NOT NULL,
    last_name VARCHAR(50) NOT NULL,
    email VARCHAR(100) NOT NULL UNIQUE,
    city VARCHAR(50),
    country VARCHAR(50),
    created_date TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- =====================================================
-- CATEGORIES
-- =====================================================

CREATE TABLE categories (
    category_id SERIAL PRIMARY KEY,
    category_name VARCHAR(50) NOT NULL UNIQUE
);

-- =====================================================
-- PRODUCTS
-- =====================================================

CREATE TABLE products (
    product_id SERIAL PRIMARY KEY,
    product_name VARCHAR(100) NOT NULL,
    category_id INT NOT NULL,
    price NUMERIC(10,2) NOT NULL,

    CONSTRAINT fk_products_category
        FOREIGN KEY (category_id)
        REFERENCES categories(category_id)
);

-- =====================================================
-- ORDERS
-- =====================================================

CREATE TABLE orders (
    order_id SERIAL PRIMARY KEY,
    customer_id INT NOT NULL,
    order_date TIMESTAMP NOT NULL,
    total_amount NUMERIC(10,2) NOT NULL,

    CONSTRAINT fk_orders_customer
        FOREIGN KEY (customer_id)
        REFERENCES customers(customer_id)
);

-- =====================================================
-- ORDERS ITEMS
-- =====================================================

CREATE TABLE order_items (
    order_item_id SERIAL PRIMARY KEY,
    order_id INT NOT NULL,
    product_id INT NOT NULL,
    quantity INT NOT NULL,
    unit_price NUMERIC(10,2) NOT NULL,
    line_total NUMERIC(10,2) NOT NULL,

    CONSTRAINT fk_order_items_order
        FOREIGN KEY (order_id)
        REFERENCES orders(order_id)
        ON DELETE CASCADE,

    CONSTRAINT fk_order_items_product
        FOREIGN KEY (product_id)
        REFERENCES products(product_id)
);

-- =====================================================
-- INSERT CATEGORIES
-- =====================================================

INSERT INTO categories (category_name)
VALUES
('Electronics'),
('Accessories'),
('Audio'),
('Wearables'),
('Storage'),
('Furniture'),
('Office');

-- =====================================================
-- INSERT PRODUCTS
-- =====================================================

INSERT INTO products
(
    product_name,
    category_id,
    price
)
VALUES
('Laptop Pro 15', 1, 1299.99),
('Laptop Air 13', 1, 999.99),
('Wireless Mouse', 2, 29.99),
('Mechanical Keyboard', 2, 89.99),
('Monitor 27 Inch', 1, 249.99),
('USB-C Dock', 2, 79.99),
('Webcam HD', 2, 59.99),
('Noise Cancelling Headphones', 3, 199.99),
('Bluetooth Speaker', 3, 99.99),
('Tablet 10 Inch', 1, 499.99),
('Smart Watch', 4, 299.99),
('Fitness Tracker', 4, 129.99),
('External SSD 1TB', 5, 149.99),
('External SSD 2TB', 5, 249.99),
('Gaming Mouse', 2, 69.99),
('Gaming Chair', 6, 349.99),
('Office Chair', 6, 199.99),
('Desk Lamp', 6, 39.99),
('Printer', 7, 179.99),
('Scanner', 7, 159.99);

-- =====================================================
-- INSERT CUSTOMERS (30)
-- =====================================================

INSERT INTO customers
(
    first_name,
    last_name,
    email,
    city,
    country
)
VALUES
('John','Smith','john.smith@email.com','London','UK'),
('Emma','Jones','emma.jones@email.com','Manchester','UK'),
('Liam','Brown','liam.brown@email.com','Birmingham','UK'),
('Olivia','Taylor','olivia.taylor@email.com','Leeds','UK'),
('Noah','Wilson','noah.wilson@email.com','Liverpool','UK'),
('Ava','Davies','ava.davies@email.com','Bristol','UK'),
('Sophia','Thomas','sophia.thomas@email.com','Leicester','UK'),
('James','Evans','james.evans@email.com','Nottingham','UK'),
('Mia','Roberts','mia.roberts@email.com','Sheffield','UK'),
('Lucas','Johnson','lucas.johnson@email.com','Newcastle','UK'),
('Charlotte','Walker','charlotte.walker@email.com','York','UK'),
('Benjamin','White','ben.white@email.com','Cardiff','UK'),
('Amelia','Hall','amelia.hall@email.com','Glasgow','UK'),
('Henry','Green','henry.green@email.com','Edinburgh','UK'),
('Isla','Clark','isla.clark@email.com','Aberdeen','UK'),
('Jack','Lewis','jack.lewis@email.com','Oxford','UK'),
('Grace','Young','grace.young@email.com','Cambridge','UK'),
('William','King','will.king@email.com','Norwich','UK'),
('Ella','Wright','ella.wright@email.com','Reading','UK'),
('Thomas','Scott','thomas.scott@email.com','Southampton','UK'),
('Emily','Adams','emily.adams@email.com','Coventry','UK'),
('Daniel','Baker','daniel.baker@email.com','Derby','UK'),
('Poppy','Nelson','poppy.nelson@email.com','Hull','UK'),
('Harry','Carter','harry.carter@email.com','Swansea','UK'),
('Jessica','Mitchell','jessica.mitchell@email.com','Bath','UK'),
('George','Perez','george.perez@email.com','Exeter','UK'),
('Lily','Turner','lily.turner@email.com','Plymouth','UK'),
('Oscar','Phillips','oscar.phillips@email.com','Brighton','UK'),
('Sophie','Campbell','sophie.campbell@email.com','Portsmouth','UK'),
('Leo','Parker','leo.parker@email.com','Leeds','UK');

-- =====================================================
-- GENERATE RANDOM ORDERS
-- Each customer gets between 1 and 10 orders
-- =====================================================

DO $$
DECLARE
    v_customer_id INT;
    v_order_id INT;
    v_order_count INT;
    v_item_count INT;
    v_product_id INT;
    v_quantity INT;
    v_price NUMERIC(10,2);
    v_total NUMERIC(10,2);
    i INT;
    j INT;
BEGIN

FOR v_customer_id IN SELECT customer_id FROM customers LOOP

    -- each customer gets 3–8 orders
    v_order_count := FLOOR(RANDOM() * 6 + 3);

    FOR i IN 1..v_order_count LOOP

        -- create order first (temporary total = 0)
        INSERT INTO orders (customer_id, order_date, total_amount)
        VALUES (
            v_customer_id,
            CURRENT_DATE - FLOOR(RANDOM() * 365)::INT,
            0
        )
        RETURNING order_id INTO v_order_id;

        v_total := 0;

        -- each order has 1–4 items
        v_item_count := FLOOR(RANDOM() * 4 + 1);

        FOR j IN 1..v_item_count LOOP

            v_product_id := FLOOR(RANDOM() * 19 + 1);

            SELECT price INTO v_price
            FROM products
            WHERE product_id = v_product_id;

            v_quantity := FLOOR(RANDOM() * 3 + 1);

            INSERT INTO order_items (
                order_id,
                product_id,
                quantity,
                unit_price,
                line_total
            )
            VALUES (
                v_order_id,
                v_product_id,
                v_quantity,
                v_price,
                ROUND(v_price * v_quantity, 2)
            );

            v_total := v_total + (v_price * v_quantity);

        END LOOP;

        -- update order total
        UPDATE orders
        SET total_amount = ROUND(v_total, 2)
        WHERE order_id = v_order_id;

    END LOOP;

END LOOP;

END $$;

-- =====================================================
-- USEFUL INDEXES
-- =====================================================

CREATE INDEX idx_orders_customer_id ON orders(customer_id);
CREATE INDEX idx_order_items_order_id ON order_items(order_id);
CREATE INDEX idx_order_items_product_id ON order_items(product_id);
CREATE INDEX idx_products_category_id ON products(category_id);

-- =====================================================
-- VERIFICATION QUERIES
-- =====================================================

-- Customer Count
SELECT COUNT(*) AS customer_count
FROM customers;

-- Product Count
SELECT COUNT(*) AS product_count
FROM products;

-- Category Count
SELECT COUNT(*) AS category_count
FROM categories;

-- Order Count
SELECT COUNT(*) AS order_count
FROM orders;

-- Orders Per Customer
SELECT
    c.customer_id,
    c.first_name,
    c.last_name,
    COUNT(o.order_id) AS total_orders
FROM customers c
LEFT JOIN orders o
    ON c.customer_id = o.customer_id
GROUP BY
    c.customer_id,
    c.first_name,
    c.last_name
ORDER BY total_orders DESC;

-- Customer Spend
SELECT
    c.customer_id,
    c.first_name || ' ' || c.last_name AS customer_name,
    SUM(o.total_amount) AS total_spend
FROM customers c
JOIN orders o
    ON c.customer_id = o.customer_id
GROUP BY
    c.customer_id,
    customer_name
ORDER BY total_spend DESC;

-- Product Sales By Category
SELECT
    cat.category_name,
    COUNT(o.order_id) AS total_orders,
    SUM(o.quantity) AS units_sold,
    SUM(o.total_amount) AS revenue
FROM orders o
JOIN products p
    ON o.product_id = p.product_id
JOIN categories cat
    ON p.category_id = cat.category_id
GROUP BY cat.category_name
ORDER BY revenue DESC;

-- Detailed Order Report
SELECT
    o.order_id,
    o.order_date,
    c.first_name || ' ' || c.last_name AS customer_name,
    p.product_name,
    cat.category_name,
    o.quantity,
    o.total_amount
FROM orders o
JOIN customers c
    ON o.customer_id = c.customer_id
JOIN products p
    ON o.product_id = p.product_id
JOIN categories cat
    ON p.category_id = cat.category_id
ORDER BY o.order_date DESC;