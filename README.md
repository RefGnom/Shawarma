Создание контейнера

```psql
docker run --name orders-db -e POSTGRES_USER=admin -e POSTGRES_PASSWORD=admin -e POSTGRES_DB=orders -p 5433:5432 -d postgres:17
```

Если надо зайти в контейнер и запускать скрипты

```psql
docker exec -it orders-db psql -U admin -d orders
```

```sql
CREATE TABLE client_infos
(
    id   uuid PRIMARY KEY,
    name varchar(127) NOT NULL
);

CREATE TABLE orders
(
    id    uuid PRIMARY KEY,
    state int4 NOT NULL
);

CREATE TABLE menu_items
(
    named_id varchar(127) PRIMARY KEY,
    name     varchar(127) NOT NULL,
    cost     numeric      NOT NULL
);

CREATE TABLE client_info_to_order_link
(
    id             uuid PRIMARY KEY,
    client_info_id uuid NOT NULL,
    order_id       uuid NOT NULL
);

CREATE TABLE order_items
(
    id       uuid PRIMARY KEY,
    order_id uuid         NOT NULL,
    named_id varchar(127) NOT NULL
);

CREATE TABLE IF NOT EXISTS kitchen_orders
(
    id     uuid PRIMARY KEY,
    number varchar(7) NOT NULL,
    state  int4       NOT NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_kitchen_orders_number
    ON kitchen_orders (number);

CREATE TABLE IF NOT EXISTS queued_orders
(
    order_id uuid PRIMARY KEY,
    position int4 NOT NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_queued_orders_position
    ON queued_orders (position);

```