BEGIN;

-- Основные справочники
INSERT INTO categories (category_name) VALUES
    ('Кроссовки'),
    ('Ботинки'),
    ('Туфли'),
    ('Сандалии'),
    ('Кеды'),
    ('Мокасины')
ON CONFLICT (category_name) DO NOTHING;

INSERT INTO sizes (size_value) VALUES
    ('36'),
    ('37'),
    ('38'),
    ('39'),
    ('40'),
    ('41'),
    ('42'),
    ('43'),
    ('44'),
    ('45'),
    ('46')
ON CONFLICT (size_value) DO NOTHING;

-- Учётные записи сотрудников
UPDATE employees SET login='mira.valen', last_name='Вален', first_name='Мира', middle_name='Элин', phone='+1-202-555-0102', email='MiraValen@gmail.com', role='Manager', is_active=TRUE WHERE role='Manager' AND login LIKE 'manager_%' AND NOT EXISTS (SELECT 1 FROM employees WHERE login='mira.valen');
UPDATE employees SET login='lexx.traunt', last_name='Тронт', first_name='Алекс', middle_name='Рейн', phone='+1-202-555-0101', email='LexxTraunt@gmail.com', role='Administrator', is_active=TRUE WHERE role='Administrator' AND login LIKE 'admin_%' AND NOT EXISTS (SELECT 1 FROM employees WHERE login='lexx.traunt');

INSERT INTO employees (login, last_name, first_name, middle_name, phone, email, role, is_active) VALUES
    ('lexx.traunt', 'Тронт', 'Алекс', 'Рейн', '+1-202-555-0101', 'LexxTraunt@gmail.com', 'Administrator', TRUE),
    ('mira.valen', 'Вален', 'Мира', 'Элин', '+1-202-555-0102', 'MiraValen@gmail.com', 'Manager', TRUE),
    ('naya.ferro', 'Ферро', 'Ная', 'Селин', '+1-202-555-0103', 'NayaFerro@gmail.com', 'Manager', TRUE),
    ('kiran.vale', 'Вейл', 'Киран', 'Ори', '+1-202-555-0104', 'KiranVale@gmail.com', 'Manager', TRUE),
    ('orren.voss', 'Восс', 'Оррен', 'Майло', '+1-202-555-0105', 'OrrenVoss@gmail.com', 'Manager', TRUE),
    ('serah.wynn', 'Винн', 'Сера', 'Луис', '+1-202-555-0106', 'SerahWynn@gmail.com', 'Administrator', TRUE)
ON CONFLICT (login) DO UPDATE SET
    last_name=EXCLUDED.last_name, first_name=EXCLUDED.first_name, middle_name=EXCLUDED.middle_name,
    phone=EXCLUDED.phone, email=EXCLUDED.email, role=EXCLUDED.role, is_active=TRUE;

INSERT INTO customers (full_name, phone, email) VALUES
    ('Ari Voss', '+1-202-555-0111', 'AriVoss@gmail.com'),
    ('Elara Finch', '+1-202-555-0112', 'ElaraFinch@gmail.com'),
    ('Rian Solberg', '+1-202-555-0113', 'RianSolberg@gmail.com'),
    ('Kaia Merrow', '+1-202-555-0114', 'KaiaMerrow@gmail.com'),
    ('Dorian Kest', '+1-202-555-0115', 'DorianKest@gmail.com'),
    ('Mira Halden', '+1-202-555-0116', 'MiraHalden@gmail.com'),
    ('Soren Vale', '+1-202-555-0117', 'SorenVale@gmail.com'),
    ('Talia Venn', '+1-202-555-0118', 'TaliaVenn@gmail.com'),
    ('Cassian Rook', '+1-202-555-0119', 'CassianRook@gmail.com'),
    ('Lyra Noct', '+1-202-555-0120', 'LyraNoct@gmail.com'),
    ('Finn Ardent', '+1-202-555-0121', 'FinnArdent@gmail.com'),
    ('Nerys Callow', '+1-202-555-0122', 'NerysCallow@gmail.com'),
    ('Orin Mercer', '+1-202-555-0123', 'OrinMercer@gmail.com'),
    ('Sylvi Hart', '+1-202-555-0124', 'SylviHart@gmail.com'),
    ('Juno Rell', '+1-202-555-0125', 'JunoRell@gmail.com'),
    ('Arden Wells', '+1-202-555-0126', 'ArdenWells@gmail.com'),
    ('Reeve Sable', '+1-202-555-0127', 'ReeveSable@gmail.com'),
    ('Liora Wynn', '+1-202-555-0128', 'LioraWynn@gmail.com')
ON CONFLICT (email) DO UPDATE SET full_name=EXCLUDED.full_name, phone=EXCLUDED.phone;

-- Каталог обуви
INSERT INTO products (article, product_name, category_id, brand, description, price, image_path, is_active)
SELECT v.article, v.product_name, c.category_id, v.brand, v.description, v.price, v.image_path, TRUE
FROM (VALUES
    ('NV-4101', 'Asterion Cloudstep', 'Кроссовки', 'Asterion', 'Лёгкая городская пара с сетчатым верхом, амортизирующей подошвой и усиленной пяткой. Подходит для ежедневных маршрутов.', 8490.00, 'assets/shoes/NV-4101.png'),
    ('NV-4102', 'Vanta Pulse Mesh', 'Кроссовки', 'Vanta Forge', 'Дышащий верх из плотной сетки, мягкий воротник и упругая промежуточная подошва для продолжительной ходьбы.', 9290.00, 'assets/shoes/NV-4102.png'),
    ('NV-4103', 'Kairo Drift Runner', 'Кроссовки', 'Kairo', 'Модель с комбинированными панелями, рельефным протектором и стабилизирующей вставкой в задней части.', 7890.00, 'assets/shoes/NV-4103.png'),
    ('NV-4104', 'Serein Orbit Knit', 'Кроссовки', 'Serein', 'Трикотажный верх с эластичной посадкой, гибкая подошва и съёмная стелька для повседневного использования.', 10590.00, 'assets/shoes/NV-4104.png'),
    ('BT-5201', 'Northvale Ridge Mid', 'Ботинки', 'Northvale', 'Высокие ботинки с плотным верхом, металлическими петлями шнуровки и выраженным грунтозацепом.', 11990.00, 'assets/shoes/BT-5201.png'),
    ('BT-5202', 'Rookline Urban Trek', 'Ботинки', 'Rookline', 'Городская треккинговая модель с защитным носком, боковой стабилизацией и влагостойкой отделкой.', 13990.00, 'assets/shoes/BT-5202.png'),
    ('BT-5203', 'Morrow Frostguard', 'Ботинки', 'Morrow', 'Утеплённая пара с мягкой внутренней отделкой, фиксирующей шнуровкой и массивной подошвой.', 15490.00, 'assets/shoes/BT-5203.png'),
    ('BT-5204', 'Ardent Field Leather', 'Ботинки', 'Ardent', 'Кожаные ботинки с лаконичным силуэтом, усиленной пяткой и прошитой износостойкой подошвой.', 16990.00, 'assets/shoes/BT-5204.png'),
    ('DR-6301', 'Velora Contour', 'Туфли', 'Velora', 'Классические туфли с гладким верхом, аккуратной линией мыска и гибкой подошвой.', 12990.00, 'assets/shoes/DR-6301.png'),
    ('DR-6302', 'Avenor Classic 02', 'Туфли', 'Avenor', 'Модель на шнуровке с закрытой шнуровочной планкой, формованной стелькой и устойчивым каблуком.', 14590.00, 'assets/shoes/DR-6302.png'),
    ('DR-6303', 'Noxwell Derby', 'Туфли', 'Noxwell', 'Дерби с открытой шнуровкой, мягкой подкладкой и подошвой с небольшим рельефом.', 11890.00, 'assets/shoes/DR-6303.png'),
    ('DR-6304', 'Lysander Oxford', 'Туфли', 'Lysander', 'Оксфорды с закрытой шнуровкой, гладкой отделкой и формоустойчивой конструкцией верха.', 15990.00, 'assets/shoes/DR-6304.png'),
    ('SD-7401', 'Solara Trail', 'Сандалии', 'Solara', 'Сандалии с регулируемыми ремешками, мягкой стелькой и цепким рисунком подошвы.', 6990.00, 'assets/shoes/SD-7401.png'),
    ('SD-7402', 'Mira Coastline', 'Сандалии', 'Mirae', 'Лёгкая летняя модель с текстильными ремнями, регулируемой фиксацией и гибкой подошвой.', 5890.00, 'assets/shoes/SD-7402.png'),
    ('SD-7403', 'Terralux Trek', 'Сандалии', 'Terralux', 'Универсальная модель с тремя регулируемыми ремнями и амортизирующей подошвой.', 7790.00, 'assets/shoes/SD-7403.png'),
    ('SD-7404', 'Auralis Ridge', 'Сандалии', 'Auralis', 'Сандалии с анатомической стелькой, мягкими краями ремней и нескользящей подошвой.', 8290.00, 'assets/shoes/SD-7404.png'),
    ('CN-8501', 'Cinder Low Canvas', 'Кеды', 'Cinder', 'Низкие кеды с плотным текстильным верхом, усиленным мысом и вулканизированной подошвой.', 4890.00, 'assets/shoes/CN-8501.png'),
    ('CN-8502', 'Eldra Street Canvas', 'Кеды', 'Eldra', 'Текстильная модель с мягкой подкладкой, плоской шнуровкой и контрастной окантовкой подошвы.', 5290.00, 'assets/shoes/CN-8502.png'),
    ('CN-8503', 'Kestrel Court', 'Кеды', 'Kestrel', 'Кеды с лаконичным верхом из искусственной кожи, перфорацией и нескользящим протектором.', 6390.00, 'assets/shoes/CN-8503.png'),
    ('CN-8504', 'Orlin Retro Court', 'Кеды', 'Orlin', 'Ретро-модель с комбинированными панелями, мягким язычком и формованной подошвой.', 5790.00, 'assets/shoes/CN-8504.png'),
    ('MC-9601', 'Calder Softstep', 'Мокасины', 'Calder', 'Мокасины с мягким верхом, гибкой подошвой и декоративной строчкой по союзке.', 8990.00, 'assets/shoes/MC-9601.png'),
    ('MC-9602', 'Evoque Suede', 'Мокасины', 'Evoque', 'Замшевая модель с мягкой стелькой, низким профилем и нескользящей подошвой.', 9690.00, 'assets/shoes/MC-9602.png'),
    ('MC-9603', 'Tavren Loafer', 'Мокасины', 'Tavren', 'Лоферы с перемычкой на союзке, мягким задником и аккуратной окантовкой.', 10990.00, 'assets/shoes/MC-9603.png'),
    ('MC-9604', 'Eirden Harbor', 'Мокасины', 'Eirden', 'Повседневные мокасины с эластичной посадкой, текстурным верхом и гибкой подошвой.', 9250.00, 'assets/shoes/MC-9604.png')
) AS v(article, product_name, category_name, brand, description, price, image_path)
JOIN categories c ON c.category_name=v.category_name
ON CONFLICT (article) DO UPDATE SET
    product_name=EXCLUDED.product_name, category_id=EXCLUDED.category_id, brand=EXCLUDED.brand,
    description=EXCLUDED.description, price=EXCLUDED.price, image_path=EXCLUDED.image_path, is_active=TRUE;

-- Удаляются только строки набора NW-26, остальные заказы и их состав сохраняются.
DELETE FROM orders WHERE order_number LIKE 'NW-26-%' OR order_number LIKE 'NWC-26-%';

-- Наличие для каждого артикула и каждого размерного значения
INSERT INTO product_sizes (product_id, size_id, initial_quantity, stock_quantity)
SELECT p.product_id, s.size_id, v.qty, v.qty
FROM products p
CROSS JOIN sizes s
CROSS JOIN LATERAL (
    SELECT CASE
        WHEN p.article='BT-5204' THEN CASE WHEN s.size_value IN ('39','40','41') THEN 1 ELSE 0 END
        WHEN p.article='SD-7404' THEN CASE WHEN s.size_value IN ('38','39') THEN 1 ELSE 0 END
        WHEN p.article='MC-9604' THEN CASE WHEN s.size_value='42' THEN 2 WHEN s.size_value='43' THEN 1 ELSE 0 END
        ELSE 5 + ((p.product_id + s.size_id * 3) % 6)::INTEGER
    END AS qty
) v
WHERE p.article LIKE 'NV-%' OR p.article LIKE 'BT-%' OR p.article LIKE 'DR-%'
   OR p.article LIKE 'SD-%' OR p.article LIKE 'CN-%' OR p.article LIKE 'MC-%'
ON CONFLICT (product_id, size_id) DO UPDATE SET
    initial_quantity=EXCLUDED.initial_quantity, stock_quantity=EXCLUDED.stock_quantity;

-- Заказы с датами, распределёнными по предыдущему, текущему и более раннему периодам
INSERT INTO orders (order_number, order_date, customer_id, status, created_by)
SELECT v.order_number, v.order_date, c.customer_id, v.status, e.employee_id
FROM (VALUES
    ('NW-26-001', date_trunc('month', CURRENT_DATE - INTERVAL '1 month') + INTERVAL '2 days 10 hours', 'AriVoss@gmail.com', 'mira.valen', 'Completed'),
    ('NW-26-002', date_trunc('month', CURRENT_DATE - INTERVAL '1 month') + INTERVAL '4 days 12 hours', 'ElaraFinch@gmail.com', 'kiran.vale', 'Completed'),
    ('NW-26-003', date_trunc('month', CURRENT_DATE - INTERVAL '1 month') + INTERVAL '6 days 15 hours', 'RianSolberg@gmail.com', 'naya.ferro', 'Completed'),
    ('NW-26-004', date_trunc('month', CURRENT_DATE - INTERVAL '1 month') + INTERVAL '8 days 11 hours', 'KaiaMerrow@gmail.com', 'lexx.traunt', 'Completed'),
    ('NW-26-005', date_trunc('month', CURRENT_DATE - INTERVAL '1 month') + INTERVAL '10 days 16 hours', 'DorianKest@gmail.com', 'orren.voss', 'Completed'),
    ('NW-26-006', date_trunc('month', CURRENT_DATE - INTERVAL '1 month') + INTERVAL '12 days 13 hours', 'MiraHalden@gmail.com', 'mira.valen', 'Completed'),
    ('NW-26-007', date_trunc('month', CURRENT_DATE - INTERVAL '1 month') + INTERVAL '15 days 10 hours', 'SorenVale@gmail.com', 'kiran.vale', 'Completed'),
    ('NW-26-008', date_trunc('month', CURRENT_DATE - INTERVAL '1 month') + INTERVAL '18 days 14 hours', 'TaliaVenn@gmail.com', 'serah.wynn', 'Completed'),
    ('NW-26-009', date_trunc('month', CURRENT_DATE - INTERVAL '1 month') + INTERVAL '20 days 17 hours', 'CassianRook@gmail.com', 'naya.ferro', 'Cancelled'),
    ('NW-26-010', date_trunc('month', CURRENT_DATE - INTERVAL '2 months') + INTERVAL '5 days 11 hours', 'LyraNoct@gmail.com', 'orren.voss', 'Completed'),
    ('NW-26-011', date_trunc('month', CURRENT_DATE - INTERVAL '2 months') + INTERVAL '13 days 12 hours', 'FinnArdent@gmail.com', 'mira.valen', 'Completed'),
    ('NW-26-012', date_trunc('month', CURRENT_DATE - INTERVAL '2 months') + INTERVAL '19 days 16 hours', 'NerysCallow@gmail.com', 'lexx.traunt', 'Completed'),
    ('NW-26-013', (CURRENT_DATE - 14) + TIME '09:30', 'OrinMercer@gmail.com', 'kiran.vale', 'Completed'),
    ('NW-26-014', (CURRENT_DATE - 11) + TIME '12:20', 'SylviHart@gmail.com', 'serah.wynn', 'Completed'),
    ('NW-26-015', (CURRENT_DATE - 8) + TIME '15:10', 'JunoRell@gmail.com', 'naya.ferro', 'New'),
    ('NW-26-016', (CURRENT_DATE - 5) + TIME '10:45', 'ArdenWells@gmail.com', 'orren.voss', 'New'),
    ('NW-26-017', (CURRENT_DATE - 3) + TIME '16:05', 'ReeveSable@gmail.com', 'mira.valen', 'Completed'),
    ('NW-26-018', (CURRENT_DATE - 1) + TIME '13:15', 'LioraWynn@gmail.com', 'lexx.traunt', 'New'),
    ('NW-26-019', date_trunc('month', CURRENT_DATE - INTERVAL '1 month') + INTERVAL '22 days 10 hours', 'AriVoss@gmail.com', 'kiran.vale', 'Completed'),
    ('NW-26-020', (CURRENT_DATE - 2) + TIME '11:00', 'ElaraFinch@gmail.com', 'serah.wynn', 'Completed')
) AS v(order_number, order_date, customer_email, employee_login, status)
JOIN customers c ON c.email=v.customer_email
JOIN employees e ON e.login=v.employee_login;

INSERT INTO order_items (order_id, product_size_id, quantity, unit_price)
SELECT o.order_id, ps.product_size_id, v.quantity, p.price
FROM (VALUES
    ('NW-26-001', 'NV-4101', '42', 2),
    ('NW-26-001', 'NV-4102', '41', 1),
    ('NW-26-002', 'BT-5201', '43', 1),
    ('NW-26-003', 'DR-6301', '39', 1),
    ('NW-26-004', 'SD-7401', '38', 2),
    ('NW-26-005', 'CN-8501', '41', 1),
    ('NW-26-006', 'MC-9601', '42', 1),
    ('NW-26-007', 'BT-5203', '42', 1),
    ('NW-26-007', 'NV-4103', '40', 1),
    ('NW-26-008', 'DR-6302', '40', 2),
    ('NW-26-009', 'CN-8504', '42', 1),
    ('NW-26-010', 'NV-4103', '40', 1),
    ('NW-26-010', 'SD-7402', '39', 1),
    ('NW-26-011', 'BT-5202', '44', 1),
    ('NW-26-012', 'DR-6303', '41', 1),
    ('NW-26-012', 'MC-9602', '43', 1),
    ('NW-26-013', 'NV-4104', '42', 1),
    ('NW-26-014', 'CN-8502', '40', 2),
    ('NW-26-015', 'SD-7403', '41', 1),
    ('NW-26-016', 'DR-6304', '40', 1),
    ('NW-26-017', 'MC-9603', '42', 1),
    ('NW-26-018', 'NV-4102', '43', 1),
    ('NW-26-018', 'BT-5201', '42', 1),
    ('NW-26-019', 'CN-8503', '42', 1),
    ('NW-26-020', 'SD-7401', '39', 1)
) AS v(order_number, article, size_value, quantity)
JOIN orders o ON o.order_number=v.order_number
JOIN products p ON p.article=v.article
JOIN sizes s ON s.size_value=v.size_value
JOIN product_sizes ps ON ps.product_id=p.product_id AND ps.size_id=s.size_id;

-- Складской остаток равен исходному количеству за вычетом всех заказов,
-- кроме отменённых. При повторном запуске исходное количество не может оказаться
-- меньше уже оформленных продаж, включая заказы, созданные через приложение.
WITH ordered AS (
    SELECT ps.product_size_id,
           COALESCE(SUM(oi.quantity) FILTER (WHERE o.status <> 'Cancelled'), 0)::INTEGER AS ordered_quantity
    FROM product_sizes ps
    LEFT JOIN order_items oi ON oi.product_size_id=ps.product_size_id
    LEFT JOIN orders o ON o.order_id=oi.order_id
    GROUP BY ps.product_size_id
)
UPDATE product_sizes ps
SET initial_quantity = GREATEST(ps.initial_quantity, ordered.ordered_quantity),
    stock_quantity = GREATEST(ps.initial_quantity, ordered.ordered_quantity) - ordered.ordered_quantity
FROM ordered
WHERE ordered.product_size_id=ps.product_size_id;

-- Контроль полноты и согласованности загруженного набора.
DO $$
DECLARE
    actual_count BIGINT;
BEGIN
    SELECT COUNT(*) INTO actual_count FROM categories
    WHERE category_name IN ('Кроссовки','Ботинки','Туфли','Сандалии','Кеды','Мокасины');
    IF actual_count <> 6 THEN RAISE EXCEPTION 'Ожидалось 6 категорий, найдено %', actual_count; END IF;

    SELECT COUNT(*) INTO actual_count FROM sizes WHERE size_value BETWEEN '36' AND '46';
    IF actual_count <> 11 THEN RAISE EXCEPTION 'Ожидалось 11 размеров, найдено %', actual_count; END IF;

    SELECT COUNT(*) INTO actual_count FROM products WHERE article ~ '^(NV|BT|DR|SD|CN|MC)-[0-9]{4}$';
    IF actual_count <> 24 THEN RAISE EXCEPTION 'Ожидалось 24 модели обуви, найдено %', actual_count; END IF;

    SELECT COUNT(*) INTO actual_count
    FROM product_sizes ps JOIN products p ON p.product_id=ps.product_id
    WHERE p.article ~ '^(NV|BT|DR|SD|CN|MC)-[0-9]{4}$';
    IF actual_count <> 264 THEN RAISE EXCEPTION 'Ожидалось 264 размерные позиции, найдено %', actual_count; END IF;

    SELECT COUNT(*) INTO actual_count FROM employees
    WHERE login IN ('lexx.traunt','serah.wynn','mira.valen','naya.ferro','kiran.vale','orren.voss');
    IF actual_count <> 6 THEN RAISE EXCEPTION 'Ожидалось 6 учетных записей сотрудников, найдено %', actual_count; END IF;

    SELECT COUNT(*) INTO actual_count FROM customers
    WHERE email IN ('AriVoss@gmail.com','ElaraFinch@gmail.com','RianSolberg@gmail.com','KaiaMerrow@gmail.com',
                    'DorianKest@gmail.com','MiraHalden@gmail.com','SorenVale@gmail.com','TaliaVenn@gmail.com',
                    'CassianRook@gmail.com','LyraNoct@gmail.com','FinnArdent@gmail.com','NerysCallow@gmail.com',
                    'OrinMercer@gmail.com','SylviHart@gmail.com','JunoRell@gmail.com','ArdenWells@gmail.com',
                    'ReeveSable@gmail.com','LioraWynn@gmail.com');
    IF actual_count <> 18 THEN RAISE EXCEPTION 'Ожидалось 18 покупателей, найдено %', actual_count; END IF;

    SELECT COUNT(*) INTO actual_count FROM orders WHERE order_number LIKE 'NW-26-%';
    IF actual_count <> 20 THEN RAISE EXCEPTION 'Ожидалось 20 заказов, найдено %', actual_count; END IF;

    SELECT COUNT(*) INTO actual_count
    FROM order_items oi JOIN orders o ON o.order_id=oi.order_id
    WHERE o.order_number LIKE 'NW-26-%';
    IF actual_count <> 25 THEN RAISE EXCEPTION 'Ожидалось 25 строк состава заказов, найдено %', actual_count; END IF;

    IF EXISTS (SELECT 1 FROM product_sizes WHERE stock_quantity < 0 OR initial_quantity < 0) THEN
        RAISE EXCEPTION 'Обнаружено отрицательное складское количество.';
    END IF;

    IF EXISTS (
        SELECT 1 FROM product_sizes ps
        WHERE ps.initial_quantity < COALESCE((
            SELECT SUM(oi.quantity) FROM order_items oi
            JOIN orders o ON o.order_id=oi.order_id
            WHERE oi.product_size_id=ps.product_size_id AND o.status <> 'Cancelled'
        ), 0)
    ) THEN
        RAISE EXCEPTION 'В заказах количество превышает исходный остаток.';
    END IF;

    IF NOT EXISTS (SELECT 1 FROM v_catalog WHERE has_discount=TRUE)
       OR NOT EXISTS (SELECT 1 FROM v_catalog WHERE has_discount=FALSE)
       OR NOT EXISTS (SELECT 1 FROM v_catalog WHERE quantity <= 3) THEN
        RAISE EXCEPTION 'Не сформированы все контрольные состояния каталога: скидка, обычная цена и малый остаток.';
    END IF;

    IF EXISTS (SELECT 1 FROM v_catalog WHERE article='CN-8504' AND has_discount=TRUE) THEN
        RAISE EXCEPTION 'Товар CN-8504 имеет заказ за предыдущий месяц; скидка для него применяться не должна.';
    END IF;
END $$;

COMMIT;
