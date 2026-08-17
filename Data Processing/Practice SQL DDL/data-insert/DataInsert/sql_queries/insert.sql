INSERT INTO city (id, name) VALUES (1, 'Kyiv');
INSERT INTO city (id, name) VALUES (2, 'Lviv');
INSERT INTO city (id, name) VALUES (3, 'Odesa');

INSERT INTO street (id, name, city_id) VALUES (1, 'Shevchenko Street', 1);
INSERT INTO street (id, name, city_id) VALUES (2, 'Franko Street', 1);
INSERT INTO street (id, name, city_id) VALUES (3, 'Bandera Avenue', 2);
INSERT INTO street (id, name, city_id) VALUES (4, 'Central Street', 3);
INSERT INTO street (id, name, city_id) VALUES (5, 'Green Street', 3);

INSERT INTO supermarket (id, name, street_id, house_number) VALUES (1, 'ATB Kyiv', 1, '10');
INSERT INTO supermarket (id, name, street_id, house_number) VALUES (2, 'Silpo Kyiv', 2, '15');
INSERT INTO supermarket (id, name, street_id, house_number) VALUES (3, 'Novus Kyiv', 1, '20');
INSERT INTO supermarket (id, name, street_id, house_number) VALUES (4, 'ATB Lviv', 3, '8');
INSERT INTO supermarket (id, name, street_id, house_number) VALUES (5, 'Silpo Lviv', 3, '18');
INSERT INTO supermarket (id, name, street_id, house_number) VALUES (6, 'ATB Odesa', 4, '25');
INSERT INTO supermarket (id, name, street_id, house_number) VALUES (7, 'Metro Odesa', 5, '30');

INSERT INTO person (id, name, surname, birth_date) VALUES (1, 'Ivan', 'Petrenko', '1990-01-10');
INSERT INTO person (id, name, surname, birth_date) VALUES (2, 'Olena', 'Ivanenko', '1992-03-15');
INSERT INTO person (id, name, surname, birth_date) VALUES (3, 'Andrii', 'Shevchenko', '1988-07-20');
INSERT INTO person (id, name, surname, birth_date) VALUES (4, 'Maria', 'Koval', '1995-05-18');
INSERT INTO person (id, name, surname, birth_date) VALUES (5, 'Petro', 'Bondarenko', '1987-09-02');
INSERT INTO person (id, name, surname, birth_date) VALUES (6, 'Svitlana', 'Tkachenko', '1991-11-30');
INSERT INTO person (id, name, surname, birth_date) VALUES (7, 'Oleh', 'Melnyk', '1993-02-14');
INSERT INTO person (id, name, surname, birth_date) VALUES (8, 'Natalia', 'Kravets', '1994-06-08');
INSERT INTO person (id, name, surname, birth_date) VALUES (9, 'Dmytro', 'Savchenko', '1989-12-12');
INSERT INTO person (id, name, surname, birth_date) VALUES (10, 'Iryna', 'Hnatiuk', '1996-08-27');

INSERT INTO contact_type (id, name) VALUES (1, 'Phone');
INSERT INTO contact_type (id, name) VALUES (2, 'Email');

INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (1, 1, 1, '+380501111111');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (2, 1, 2, 'ivan@example.com');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (3, 2, 1, '+380502222222');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (4, 2, 2, 'olena@example.com');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (5, 3, 1, '+380503333333');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (6, 3, 2, 'andrii@example.com');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (7, 4, 1, '+380504444444');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (8, 4, 2, 'maria@example.com');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (9, 5, 1, '+380505555555');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (10, 5, 2, 'petro@example.com');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (11, 6, 1, '+380506666666');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (12, 6, 2, 'svitlana@example.com');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (13, 7, 1, '+380507777777');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (14, 7, 2, 'oleh@example.com');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (15, 8, 1, '+380508888888');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (16, 8, 2, 'natalia@example.com');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (17, 9, 1, '+380509999999');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (18, 9, 2, 'dmytro@example.com');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (19, 10, 1, '+380501234567');
INSERT INTO person_contact (id, person_id, contact_type_id, contact_value) VALUES (20, 10, 2, 'iryna@example.com');

INSERT INTO customer (person_id, card_number, discount) VALUES (1, '100000000001', 5);
INSERT INTO customer (person_id, card_number, discount) VALUES (2, '100000000002', 10);
INSERT INTO customer (person_id, card_number, discount) VALUES (3, '100000000003', 0);
INSERT INTO customer (person_id, card_number, discount) VALUES (4, '100000000004', 7);
INSERT INTO customer (person_id, card_number, discount) VALUES (5, '100000000005', 3);
INSERT INTO customer (person_id, card_number, discount) VALUES (6, '100000000006', 12);
INSERT INTO customer (person_id, card_number, discount) VALUES (7, '100000000007', 5);
INSERT INTO customer (person_id, card_number, discount) VALUES (8, '100000000008', 15);
INSERT INTO customer (person_id, card_number, discount) VALUES (9, '100000000009', 8);
INSERT INTO customer (person_id, card_number, discount) VALUES (10, '100000000010', 2);

INSERT INTO product_category (id, name) VALUES (1, 'Dairy');
INSERT INTO product_category (id, name) VALUES (2, 'Bakery');
INSERT INTO product_category (id, name) VALUES (3, 'Beverages');

INSERT INTO product_title (id, title, product_category_id) VALUES (1, 'Milk', 1);
INSERT INTO product_title (id, title, product_category_id) VALUES (2, 'Cheese', 1);
INSERT INTO product_title (id, title, product_category_id) VALUES (3, 'Butter', 1);

INSERT INTO product_title (id, title, product_category_id) VALUES (4, 'Bread', 2);
INSERT INTO product_title (id, title, product_category_id) VALUES (5, 'Croissant', 2);
INSERT INTO product_title (id, title, product_category_id) VALUES (6, 'Bun', 2);

INSERT INTO product_title (id, title, product_category_id) VALUES (7, 'Water', 3);
INSERT INTO product_title (id, title, product_category_id) VALUES (8, 'Juice', 3);
INSERT INTO product_title (id, title, product_category_id) VALUES (9, 'Cola', 3);
INSERT INTO product_title (id, title, product_category_id) VALUES (10, 'Tea', 3);

INSERT INTO manufacturer (id, name) VALUES (1, 'Nestle');
INSERT INTO manufacturer (id, name) VALUES (2, 'Coca-Cola');
INSERT INTO manufacturer (id, name) VALUES (3, 'Roshen');
INSERT INTO manufacturer (id, name) VALUES (4, 'Local Farm');

INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (1, 1, 1, 42.50, '1L');
INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (2, 2, 1, 120.00, '200g');
INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (3, 3, 4, 85.00, '180g');
INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (4, 4, 3, 30.00, 'White bread');
INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (5, 5, 3, 38.00, 'Butter croissant');
INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (6, 6, 3, 18.00, 'Sweet bun');
INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (7, 7, 2, 22.00, 'Still water');
INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (8, 8, 2, 55.00, 'Orange juice');
INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (9, 9, 2, 48.00, 'Classic cola');
INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (10, 10, 1, 70.00, 'Black tea');

INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (11, 1, 4, 39.00, '0.5L');
INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (12, 2, 4, 135.00, '400g');
INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (13, 3, 1, 90.00, 'Premium');
INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (14, 4, 3, 28.00, 'Rye bread');
INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (15, 5, 3, 40.00, 'Chocolate');
INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (16, 6, 3, 20.00, 'Vanilla');
INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (17, 7, 2, 18.00, 'Sparkling');
INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (18, 8, 2, 60.00, 'Apple juice');
INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (19, 9, 2, 50.00, 'Zero sugar');
INSERT INTO product (id, product_title_id, manufacturer_id, price, comment) VALUES (20, 10, 1, 75.00, 'Green tea');

INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (1, '2026-01-01 10:00:00', 1, 1);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (2, '2026-01-02 11:00:00', 2, 2);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (3, '2026-01-03 12:00:00', 3, 3);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (4, '2026-01-04 13:00:00', 4, 4);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (5, '2026-01-05 14:00:00', 5, 5);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (6, '2026-01-06 15:00:00', 6, 6);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (7, '2026-01-07 16:00:00', 7, 7);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (8, '2026-01-08 17:00:00', 1, 8);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (9, '2026-01-09 18:00:00', 2, 9);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (10, '2026-01-10 19:00:00', 3, 10);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (11, '2026-01-11 10:30:00', 4, 1);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (12, '2026-01-12 11:30:00', 5, 2);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (13, '2026-01-13 12:30:00', 6, 3);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (14, '2026-01-14 13:30:00', 7, 4);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (15, '2026-01-15 14:30:00', 1, 5);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (16, '2026-01-16 15:30:00', 2, 6);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (17, '2026-01-17 16:30:00', 3, 7);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (18, '2026-01-18 17:30:00', 4, 8);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (19, '2026-01-19 18:30:00', 5, 9);
INSERT INTO customer_order (id, operation_time, supermarket_id, customer_id) VALUES (20, '2026-01-20 19:30:00', 6, 10);

INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (1, 1, 1, 42.50, 40.38, 2);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (2, 2, 2, 120.00, 108.00, 1);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (3, 3, 3, 85.00, 85.00, 1);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (4, 4, 4, 30.00, 27.90, 3);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (5, 5, 5, 38.00, 36.86, 2);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (6, 6, 6, 18.00, 15.84, 5);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (7, 7, 7, 22.00, 20.90, 4);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (8, 8, 8, 55.00, 46.75, 2);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (9, 9, 9, 48.00, 44.16, 3);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (10, 10, 10, 70.00, 68.60, 1);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (11, 11, 11, 39.00, 37.05, 2);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (12, 12, 12, 135.00, 121.50, 1);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (13, 13, 13, 90.00, 90.00, 2);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (14, 14, 14, 28.00, 26.04, 4);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (15, 15, 15, 40.00, 38.80, 2);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (16, 16, 16, 20.00, 17.60, 3);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (17, 17, 17, 18.00, 17.10, 5);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (18, 18, 18, 60.00, 51.00, 2);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (19, 19, 19, 50.00, 46.00, 3);
INSERT INTO order_details (id, customer_order_id, product_id, price, price_with_discount, product_amount) VALUES (20, 20, 20, 75.00, 73.50, 1);
