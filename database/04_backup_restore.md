# Резервная копия базы данных

Имя базы данных: `shoe_order_db`.

## Создание SQL-дампа

Откройте PowerShell или терминал, перейдите в каталог с утилитами PostgreSQL и выполните:

```powershell
pg_dump -h localhost -p 5432 -U postgres -d shoe_order_db -F p -f shoe_order_db_backup.sql
```

PostgreSQL запросит пароль пользователя `postgres`. Файл `shoe_order_db_backup.sql` будет создан в текущем каталоге.

Чтобы получить читаемый SQL-файл, используйте формат plain:

```powershell
pg_dump -h localhost -p 5432 -U postgres -d shoe_order_db -F p -f shoe_order_db.sql
```

## Восстановление

Создайте пустую базу с именем `shoe_order_db`, затем выполните:

```powershell
psql -h localhost -p 5432 -U postgres -d shoe_order_db -f shoe_order_db.sql
```

Для восстановления архива формата custom (`-F c`) используйте `pg_restore`:

```powershell
pg_restore -h localhost -p 5432 -U postgres -d shoe_order_db --clean --if-exists shoe_order_db_backup.dump
```
