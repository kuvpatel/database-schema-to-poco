-- Seed data

INSERT INTO categories(category_name) VALUES

('Electronics'),
('Accessories'),
('Audio'),
('Wearables'),
('Storage'),
('Furniture'),
('Office');

INSERT INTO products(product_name,category_id,price) VALUES

('Laptop Pro 15',1,1299.99),
('Laptop Air 13',1,999.99),
('Wireless Mouse',2,29.99),
('Mechanical Keyboard',2,89.99),
('Monitor 27 Inch',1,249.99),
('USB-C Dock',2,79.99),
('Webcam HD',2,59.99),
('Noise Cancelling Headphones',3,199.99),
('Bluetooth Speaker',3,99.99),
('Tablet 10 Inch',1,499.99),
('Smart Watch',4,299.99),
('Fitness Tracker',4,129.99),
('External SSD 1TB',5,149.99),
('External SSD 2TB',5,249.99),
('Gaming Mouse',2,69.99),
('Gaming Chair',6,349.99),
('Office Chair',6,199.99),
('Desk Lamp',6,39.99),
('Printer',7,179.99),
('Scanner',7,159.99);

INSERT INTO customers(first_name,last_name,email,city,country) VALUES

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
('Benjamin','White','benjamin.white@email.com','Cardiff','UK'),
('Amelia','Hall','amelia.hall@email.com','Glasgow','UK'),
('Henry','Green','henry.green@email.com','Edinburgh','UK'),
('Isla','Clark','isla.clark@email.com','Aberdeen','UK'),
('Jack','Lewis','jack.lewis@email.com','Oxford','UK'),
('Grace','Young','grace.young@email.com','Cambridge','UK'),
('William','King','william.king@email.com','Norwich','UK'),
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


DECLARE @c INT=1,@o INT,@p1 INT,@p2 INT,@q1 INT,@q2 INT,@pr1 DECIMAL(10,2),@pr2 DECIMAL(10,2),@tot DECIMAL(10,2);
WHILE @c<=30
BEGIN
 DECLARE @n INT=1;
 WHILE @n<=CASE WHEN @c%3=0 THEN 3 WHEN @c%2=0 THEN 2 ELSE 1 END
 BEGIN
  INSERT INTO orders(customer_id,order_date,total_amount) VALUES(@c,DATEADD(day,-(@c*7+@n),GETDATE()),0);
  SET @o=SCOPE_IDENTITY();
  SET @p1=((@c+@n)%20)+1; SET @q1=((@c+@n)%3)+1;
  SELECT @pr1=price FROM products WHERE product_id=@p1;
  INSERT INTO order_items(order_id,product_id,quantity,unit_price,line_total)
  VALUES(@o,@p1,@q1,@pr1,@pr1*@q1);
  SET @tot=@pr1*@q1;
  IF @n%2=0
  BEGIN
    SET @p2=((@c+@n+5)%20)+1; SET @q2=2;
    SELECT @pr2=price FROM products WHERE product_id=@p2;
    INSERT INTO order_items(order_id,product_id,quantity,unit_price,line_total)
    VALUES(@o,@p2,@q2,@pr2,@pr2*@q2);
    SET @tot=@tot+@pr2*@q2;
  END
  UPDATE orders SET total_amount=@tot WHERE order_id=@o;
  SET @n=@n+1;
 END
 SET @c=@c+1;
END;
