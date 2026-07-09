-- SQL Server Retail Customer Orders Database
-- NOTE: This file contains the schema translated from PostgreSQL.
-- The INSERT statements for categories, products and customers are identical
-- to the PostgreSQL version and can be copied directly from the original script.

IF OBJECT_ID('dbo.order_items','U') IS NOT NULL DROP TABLE dbo.order_items;
IF OBJECT_ID('dbo.orders','U') IS NOT NULL DROP TABLE dbo.orders;
IF OBJECT_ID('dbo.products','U') IS NOT NULL DROP TABLE dbo.products;
IF OBJECT_ID('dbo.categories','U') IS NOT NULL DROP TABLE dbo.categories;
IF OBJECT_ID('dbo.customers','U') IS NOT NULL DROP TABLE dbo.customers;
GO

CREATE TABLE customers(
 customer_id INT IDENTITY(1,1) PRIMARY KEY,
 first_name VARCHAR(50) NOT NULL,
 last_name VARCHAR(50) NOT NULL,
 email VARCHAR(100) NOT NULL UNIQUE,
 city VARCHAR(50),
 country VARCHAR(50),
 created_date DATETIME2 NOT NULL CONSTRAINT DF_customers_created DEFAULT CURRENT_TIMESTAMP
);
GO

CREATE TABLE categories(
 category_id INT IDENTITY(1,1) PRIMARY KEY,
 category_name VARCHAR(50) NOT NULL UNIQUE
);
GO

CREATE TABLE products(
 product_id INT IDENTITY(1,1) PRIMARY KEY,
 product_name VARCHAR(100) NOT NULL,
 category_id INT NOT NULL,
 price DECIMAL(10,2) NOT NULL,
 CONSTRAINT FK_products_category FOREIGN KEY(category_id) REFERENCES categories(category_id)
);
GO

CREATE TABLE orders(
 order_id INT IDENTITY(1,1) PRIMARY KEY,
 customer_id INT NOT NULL,
 order_date DATETIME2 NOT NULL,
 total_amount DECIMAL(10,2) NOT NULL,
 CONSTRAINT FK_orders_customer FOREIGN KEY(customer_id) REFERENCES customers(customer_id)
);
GO

CREATE TABLE order_items(
 order_item_id INT IDENTITY(1,1) PRIMARY KEY,
 order_id INT NOT NULL,
 product_id INT NOT NULL,
 quantity INT NOT NULL,
 unit_price DECIMAL(10,2) NOT NULL,
 line_total DECIMAL(10,2) NOT NULL,
 CONSTRAINT FK_order_items_order FOREIGN KEY(order_id) REFERENCES orders(order_id) ON DELETE CASCADE,
 CONSTRAINT FK_order_items_product FOREIGN KEY(product_id) REFERENCES products(product_id)
);
GO

-- Paste the INSERT statements for categories, products and customers from your
-- PostgreSQL script here (they require no changes).

-- Random order generation (T-SQL)
DECLARE
 @CustomerId INT,@OrderId INT,@OrderCount INT,@ItemCount INT,
 @ProductId INT,@Quantity INT,@Price DECIMAL(10,2),
 @Total DECIMAL(10,2),@i INT,@j INT;

DECLARE c CURSOR FOR SELECT customer_id FROM customers;
OPEN c;
FETCH NEXT FROM c INTO @CustomerId;
WHILE @@FETCH_STATUS=0
BEGIN
 SET @OrderCount=ABS(CHECKSUM(NEWID()))%6+3;
 SET @i=1;
 WHILE @i<=@OrderCount
 BEGIN
  INSERT INTO orders(customer_id,order_date,total_amount)
  VALUES(@CustomerId,DATEADD(day,-ABS(CHECKSUM(NEWID()))%365,CAST(GETDATE() AS date)),0);
  SET @OrderId=SCOPE_IDENTITY();
  SET @Total=0;
  SET @ItemCount=ABS(CHECKSUM(NEWID()))%4+1;
  SET @j=1;
  WHILE @j<=@ItemCount
  BEGIN
   SET @ProductId=ABS(CHECKSUM(NEWID()))%20+1;
   SELECT @Price=price FROM products WHERE product_id=@ProductId;
   SET @Quantity=ABS(CHECKSUM(NEWID()))%3+1;
   INSERT INTO order_items(order_id,product_id,quantity,unit_price,line_total)
   VALUES(@OrderId,@ProductId,@Quantity,@Price,ROUND(@Price*@Quantity,2));
   SET @Total+=@Price*@Quantity;
   SET @j+=1;
  END
  UPDATE orders SET total_amount=ROUND(@Total,2) WHERE order_id=@OrderId;
  SET @i+=1;
 END
 FETCH NEXT FROM c INTO @CustomerId;
END
CLOSE c;
DEALLOCATE c;
GO

CREATE INDEX IX_orders_customer_id ON orders(customer_id);
CREATE INDEX IX_order_items_order_id ON order_items(order_id);
CREATE INDEX IX_order_items_product_id ON order_items(product_id);
CREATE INDEX IX_products_category_id ON products(category_id);
GO


