-- 2.1 作業：搶票系統核心 5 張表
-- 只寫 CREATE TABLE（不要寫 INSERT）。每張表的欄位規格如下，請自己寫出完整的 SQL。
-- 約束名稱不用自己取，用預設即可。建表順序：先父表、後子表。
-- 寫好後：整份貼進 DBeaver，按 Alt + X 執行；再用 2.1_verify.sql 驗收。

-- ===== 1. users =====
-- id          整數，自動遞增（GENERATED ALWAYS AS IDENTITY），PK
-- email       varchar(200)，不可空，不可重複
-- name        varchar(100)，不可空
-- role        varchar(20)，不可空，預設 'User'
-- created_at  timestamptz，不可空，預設現在時間（DEFAULT now()）
-- TODO: CREATE TABLE users (...);
CREATE TABLE users (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    email varchar(200) NOT NULL UNIQUE,
    name varchar(100) NOT NULL,
    role varchar(20) NOT NULL DEFAULT 'User',
    created_at timestamptz NOT NULL DEFAULT now()
);

-- ===== 2. events =====
-- id          整數，自動遞增，PK
-- title       varchar(200)，不可空
-- venue       varchar(200)，不可空
-- starts_at   timestamptz，不可空
-- is_active   boolean，不可空，預設 true
-- TODO: CREATE TABLE events (...);
CREATE TABLE events (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    title varchar(200) NOT NULL,
    venue varchar(200) NOT NULL,
    starts_at timestamptz NOT NULL,
    is_active boolean NOT NULL DEFAULT true
);

-- ===== 3. ticket_zones =====
-- id             整數，自動遞增，PK
-- event_id       整數，不可空，FK 指向 events(id)
-- name           varchar(50)，不可空
-- price          numeric(10,2)，不可空，必須 >= 0
-- total_qty      整數，不可空，必須 >= 0
-- remaining_qty  整數，不可空，必須 >= 0
-- 另外兩條規則：remaining_qty 不可大於 total_qty；同一場活動（event_id）的票區名稱（name）不可重複
-- TODO: CREATE TABLE ticket_zones (...);
CREATE TABLE ticket_zones (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    event_id integer not null references events (id),
    name VARCHAR(50) not null,
    price numeric(10,2) not null check (price>=0),
    total_qty integer not null check (total_qty>=0),
    remaining_qty integer not null check (remaining_qty>=0),
    check(total_qty>=remaining_qty),
    unique(event_id,name)
);

-- ===== 4. orders =====
-- id          整數，自動遞增，PK
-- user_id     整數，不可空，FK 指向 users(id)
-- zone_id     整數，不可空，FK 指向 ticket_zones(id)
-- quantity    整數，不可空，必須 > 0
-- unit_price  numeric(10,2)，不可空，必須 >= 0（下單當下的單價快照）
-- status      varchar(20)，不可空，預設 'Pending'
-- created_at  timestamptz，不可空，預設現在時間
-- 注意：orders 不放 event_id（從票區就查得到活動）
-- TODO: CREATE TABLE orders (...);
CREATE TABLE orders (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    user_id integer not null references users (id),
    zone_id integer not null references ticket_zones (id),
    quantity integer not null check (quantity>0),
   	unit_price numeric(10,2) not null check(unit_price >= 0),
   	status VARCHAR(20) not null default 'Pending',
   	created_at timestamptz not null default now()
);

-- ===== 5. order_logs =====
-- id          整數，自動遞增，PK
-- order_id    整數，不可空，FK 指向 orders(id)
-- action      varchar(50)，不可空
-- created_at  timestamptz，不可空，預設現在時間
-- TODO: CREATE TABLE order_logs (...);
CREATE TABLE order_logs (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  	order_id integer not null references orders (id),
    action VARCHAR(50) not null,
    created_at timestamptz not null default now()
);

-- ===== 重建用（改了表結構要重來時才用：先刪子表、再刪父表）=====
-- DROP TABLE order_logs;
-- DROP TABLE orders;
-- DROP TABLE ticket_zones;
-- DROP TABLE events;
-- DROP TABLE users;
