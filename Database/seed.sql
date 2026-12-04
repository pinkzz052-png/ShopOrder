-- Hãy thực hiện theo thứ tự

INSERT INTO categories (name) VALUES
    ('Điện thoại'),
    ('Laptop'),
    ('Phụ kiện');

INSERT INTO products (category_id, name, stock_quantity, price, is_active, description) VALUES
    (1, 'iPhone 16 Pro Max', 20, 32990000.00, true, '256GB Titan'),
    (1, 'Samsung Galaxy S25 Ultra', 15, 30500000.00, true, 'Camera 200MP'),
    (2, 'MacBook Air M3', 10, 26490000.00, true, 'RAM 16GB, SSD 256GB'),
    (2, 'Dell XPS 13', 0, 38900000.00, false, 'Hết hàng'),
    (3, 'Cáp sạc USB-C Anker', 50, 350000.00, true, '');

INSERT INTO customers (full_name, phone, email, address) VALUES
    ('Nguyễn Văn An', '0901234567', 'an@example.com', 'Quận 1, TP.HCM'),
    ('Trần Thị Bình', '0912345678', 'binh@example.com', 'Đống Đa, Hà Nội'),
    ('Lê Hoàng Cường', '0987654321', 'cuong@example.com', 'Hải Châu, Đà Nẵng');

INSERT INTO orders (customer_id, total_amount, status, note) VALUES
    (1, 33690000.00, 'paid', 'Giao giờ hành chính'),
    (2, 26490000.00, 'pending', NULL),
    (3, 30500000.00, 'cancelled', 'Khách đổi ý');

INSERT INTO order_items (order_id, product_id, quantity, unit_price) VALUES
    (1, 1, 1, 32990000.00),
    (1, 5, 2, 350000.00),
    (2, 3, 1, 26490000.00),
    (3, 2, 1, 30500000.00);

