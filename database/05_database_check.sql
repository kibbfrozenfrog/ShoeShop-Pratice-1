-- Сводка заполнения основных таблиц
SELECT 'categories' AS table_name, COUNT(*) AS records FROM categories
UNION ALL SELECT 'products', COUNT(*) FROM products
UNION ALL SELECT 'sizes', COUNT(*) FROM sizes
UNION ALL SELECT 'product_sizes', COUNT(*) FROM product_sizes
UNION ALL SELECT 'employees', COUNT(*) FROM employees
UNION ALL SELECT 'customers', COUNT(*) FROM customers
UNION ALL SELECT 'orders', COUNT(*) FROM orders
UNION ALL SELECT 'order_items', COUNT(*) FROM order_items
ORDER BY table_name;

-- Проверка заполненности обязательных атрибутов каталога и контактов
SELECT 'products_without_details' AS check_name, COUNT(*) AS records
FROM products
WHERE NULLIF(BTRIM(brand), '') IS NULL
   OR NULLIF(BTRIM(description), '') IS NULL
   OR NULLIF(BTRIM(image_path), '') IS NULL
UNION ALL
SELECT 'employees_without_contacts', COUNT(*)
FROM employees
WHERE NULLIF(BTRIM(phone), '') IS NULL OR NULLIF(BTRIM(email), '') IS NULL
UNION ALL
SELECT 'customers_without_contacts', COUNT(*)
FROM customers
WHERE NULLIF(BTRIM(phone), '') IS NULL OR NULLIF(BTRIM(email), '') IS NULL;

-- Проверка соответствия рассчитанного и сохранённого наличия
SELECT p.article, p.product_name, s.size_value,
       ps.stock_quantity AS stored_quantity,
       ps.initial_quantity - COALESCE(SUM(oi.quantity) FILTER (WHERE o.status <> 'Cancelled'), 0)::INTEGER AS calculated_quantity
FROM product_sizes ps
JOIN products p ON p.product_id = ps.product_id
JOIN sizes s ON s.size_id = ps.size_id
LEFT JOIN order_items oi ON oi.product_size_id = ps.product_size_id
LEFT JOIN orders o ON o.order_id = oi.order_id
GROUP BY p.article, p.product_name, s.size_value, ps.stock_quantity, ps.initial_quantity
HAVING ps.stock_quantity <> ps.initial_quantity - COALESCE(SUM(oi.quantity) FILTER (WHERE o.status <> 'Cancelled'), 0)::INTEGER;

-- Позиции каталога, для которых применяется скидка
SELECT article, product_name, base_price, display_price, quantity
FROM v_catalog
WHERE has_discount = TRUE
ORDER BY product_name;

-- Позиции каталога, где суммарный складской остаток требует красной подсветки
SELECT article, product_name, quantity
FROM v_catalog
WHERE quantity <= 3
ORDER BY quantity, product_name;
