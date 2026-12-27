-- 2.3 作業起始資料（在 DBeaver 連 homework_db 執行，Alt + X 跑整份）
-- 注意：會先清空 venues / shows / orders / order_logs，id 從 1 重新開始
TRUNCATE order_logs, orders, shows, venues RESTART IDENTITY CASCADE;

INSERT INTO venues (name, city) VALUES ('小巨蛋', '台北');

INSERT INTO shows (title, start_time, ticket_price, venue_id, remaining_qty) VALUES
    ('A 場', '2027-06-01 11:00+00', 3800, 1, 10),   -- id = 1，剩 10 張
    ('B 場', '2027-06-02 11:00+00', 2800, 1, 2);    -- id = 2，剩 2 張
