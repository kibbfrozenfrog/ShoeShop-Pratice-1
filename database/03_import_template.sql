-- Внешняя загрузка каталога из CSV.
-- Столбцы CSV: article;product_name;category_name;brand;description;price;size_value;quantity;image_path
-- Сначала выполните файл для создания import_stage, затем загрузите CSV, затем повторите выполнение файла.

BEGIN;

CREATE TABLE IF NOT EXISTS import_stage (
    article       VARCHAR(50),
    product_name  VARCHAR(200),
    category_name VARCHAR(100),
    brand         VARCHAR(100),
    description   TEXT,
    price         NUMERIC(12,2),
    size_value    VARCHAR(12),
    quantity      INTEGER,
    image_path    TEXT
);

-- Загрузка CSV через psql (выполняется отдельно после создания import_stage):
-- \copy import_stage(article,product_name,category_name,brand,description,price,size_value,quantity,image_path) FROM 'C:/data/catalog.csv' WITH (FORMAT csv, HEADER true, DELIMITER ';', ENCODING 'UTF8');

-- Не переносить неполные строки и противоречивые карточки товара.
DO $$
DECLARE
    invalid_rows BIGINT;
    inconsistent_products BIGINT;
BEGIN
    SELECT COUNT(*) INTO invalid_rows
    FROM import_stage
    WHERE NULLIF(BTRIM(article), '') IS NULL
       OR NULLIF(BTRIM(product_name), '') IS NULL
       OR NULLIF(BTRIM(category_name), '') IS NULL
       OR NULLIF(BTRIM(brand), '') IS NULL
       OR NULLIF(BTRIM(description), '') IS NULL
       OR price IS NULL OR price < 0
       OR NULLIF(BTRIM(size_value), '') IS NULL
       OR size_value !~ '^[0-9]+$'
       OR quantity IS NULL OR quantity < 0
       OR NULLIF(BTRIM(image_path), '') IS NULL;

    IF invalid_rows > 0 THEN
        RAISE EXCEPTION 'В import_stage обнаружено % строк с пустыми или некорректными полями. Исправьте источник и повторите загрузку.', invalid_rows;
    END IF;

    SELECT COUNT(*) INTO inconsistent_products
    FROM (
        SELECT BTRIM(article)
        FROM import_stage
        GROUP BY BTRIM(article)
        HAVING COUNT(DISTINCT BTRIM(product_name)) > 1
            OR COUNT(DISTINCT BTRIM(category_name)) > 1
            OR COUNT(DISTINCT BTRIM(brand)) > 1
            OR COUNT(DISTINCT BTRIM(description)) > 1
            OR COUNT(DISTINCT price) > 1
            OR COUNT(DISTINCT BTRIM(image_path)) > 1
    ) q;

    IF inconsistent_products > 0 THEN
        RAISE EXCEPTION 'Найдено % артикулов с противоречивыми карточками товара. Для одного артикула должны совпадать наименование, категория, бренд, описание, цена и путь к изображению.', inconsistent_products;
    END IF;
END $$;

INSERT INTO categories (category_name)
SELECT DISTINCT BTRIM(category_name)
FROM import_stage
ON CONFLICT (category_name) DO NOTHING;

INSERT INTO sizes (size_value)
SELECT DISTINCT BTRIM(size_value)
FROM import_stage
ON CONFLICT (size_value) DO NOTHING;

INSERT INTO products (article, product_name, category_id, brand, description, price, image_path, is_active)
SELECT DISTINCT ON (BTRIM(s.article))
       BTRIM(s.article), BTRIM(s.product_name), c.category_id,
       BTRIM(s.brand), BTRIM(s.description), s.price, BTRIM(s.image_path), TRUE
FROM import_stage s
JOIN categories c ON c.category_name = BTRIM(s.category_name)
ORDER BY BTRIM(s.article), BTRIM(s.product_name)
ON CONFLICT (article) DO UPDATE SET
    product_name = EXCLUDED.product_name,
    category_id = EXCLUDED.category_id,
    brand = EXCLUDED.brand,
    description = EXCLUDED.description,
    price = EXCLUDED.price,
    image_path = EXCLUDED.image_path,
    is_active = TRUE;

-- Повторяющиеся строки одного артикула и размера суммируются.
INSERT INTO product_sizes (product_id, size_id, initial_quantity, stock_quantity)
SELECT p.product_id, z.size_id, SUM(s.quantity)::INTEGER, SUM(s.quantity)::INTEGER
FROM import_stage s
JOIN products p ON p.article = BTRIM(s.article)
JOIN sizes z ON z.size_value = BTRIM(s.size_value)
GROUP BY p.product_id, z.size_id
ON CONFLICT (product_id, size_id) DO UPDATE
SET initial_quantity = EXCLUDED.initial_quantity,
    stock_quantity = EXCLUDED.stock_quantity;

-- Не допускается загрузка исходного количества меньше уже оформленных продаж.
DO $$
DECLARE
    insufficient_rows BIGINT;
BEGIN
    SELECT COUNT(*) INTO insufficient_rows
    FROM product_sizes ps
    WHERE ps.initial_quantity < COALESCE((
        SELECT SUM(oi.quantity)
        FROM order_items oi
        JOIN orders o ON o.order_id = oi.order_id
        WHERE oi.product_size_id = ps.product_size_id
          AND o.status <> 'Cancelled'
    ), 0);

    IF insufficient_rows > 0 THEN
        RAISE EXCEPTION 'Импорт отклонён: для % размерных позиций количество в действующих заказах превышает новый исходный остаток.', insufficient_rows;
    END IF;
END $$;

UPDATE product_sizes ps
SET stock_quantity = ps.initial_quantity - COALESCE((
    SELECT SUM(oi.quantity)
    FROM order_items oi
    JOIN orders o ON o.order_id = oi.order_id
    WHERE oi.product_size_id = ps.product_size_id
      AND o.status <> 'Cancelled'
), 0);

COMMIT;
