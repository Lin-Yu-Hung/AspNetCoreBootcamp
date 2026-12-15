-- 2.1 作業驗收腳本（教練提供，不用修改）
-- 用法：先建好 5 張表，再把這份腳本貼進 DBeaver 編輯區，用 Ctrl + Enter「一次一句」依序執行，
--       把每一句的結果（被擋的要附「約束名稱」那一行）記到驗收表。
-- 注意：失敗的 INSERT 也會用掉 id，所以後面的語句只引用「種子資料」的 id，請不要自己改 id。
-- 改了表結構重來時：先用 2.1_schema.sql 底部的 DROP 清掉，重建後「整份從頭重跑」。

-- ===== A. 種子資料（A1~A5 應全部成功）=====
-- A1
INSERT INTO users (email, name) VALUES ('amy@example.com', 'Amy'), ('bob@example.com', 'Bob');

-- A2
INSERT INTO events (title, venue, starts_at) VALUES ('夏日音樂節', '國家體育館', '2027-07-01 19:00');

-- A3
INSERT INTO ticket_zones (event_id, name, price, total_qty, remaining_qty) VALUES (1, '搖滾區', 3800, 100, 100), (1, '看台區', 2800, 200, 200);

-- A4
INSERT INTO orders (user_id, zone_id, quantity, unit_price) VALUES (1, 1, 2, 3800);

-- A5
INSERT INTO order_logs (order_id, action) VALUES (1, 'Created');

-- A6（驗收表第 1 列：看 status 與 created_at 有沒有值）
SELECT * FROM orders;


-- ===== B. 應該被擋的語句（B1~B11 都要失敗）=====
-- B1（驗收表第 2 列）
INSERT INTO users (email, name) VALUES ('amy@example.com', 'Amy2');

-- B2（第 3 列）
INSERT INTO ticket_zones (event_id, name, price, total_qty, remaining_qty) VALUES (1, '搖滾區', 3000, 10, 10);

-- B3（第 4 列）
INSERT INTO ticket_zones (event_id, name, price, total_qty, remaining_qty) VALUES (1, '站區', -1, 10, 10);

-- B4（第 5 列）
INSERT INTO ticket_zones (event_id, name, price, total_qty, remaining_qty) VALUES (1, '站區', 1000, 10, 11);

-- B5（第 6 列）
INSERT INTO ticket_zones (event_id, name, price, total_qty, remaining_qty) VALUES (999, '站區', 1000, 10, 10);

-- B6（第 7 列）
INSERT INTO orders (user_id, zone_id, quantity, unit_price) VALUES (1, 1, 0, 3800);

-- B7（第 8 列：注意這句沒有給 quantity）
INSERT INTO orders (user_id, zone_id, unit_price) VALUES (1, 1, 3800);

-- B8（第 9 列）
INSERT INTO orders (user_id, zone_id, quantity, unit_price) VALUES (999, 1, 1, 3800);

-- B9（第 10 列）
INSERT INTO order_logs (order_id, action) VALUES (999, 'Created');

-- B10（第 11 列）
DELETE FROM events WHERE id = 1;

-- B11（第 12 列）
DELETE FROM ticket_zones WHERE id = 1;


-- ===== C. 應該成功的語句（邊界案例）=====
-- C1（第 13 列：id = 2 的票區沒有任何訂單）
DELETE FROM ticket_zones WHERE id = 2;

-- C2（第 14 列：數量剛好 1）
INSERT INTO orders (user_id, zone_id, quantity, unit_price) VALUES (2, 1, 1, 3800);

-- C3（第 15 列：價格剛好 0、剩餘剛好等於總量）
INSERT INTO ticket_zones (event_id, name, price, total_qty, remaining_qty) VALUES (1, '站區', 0, 10, 10);


-- ===== D. 把分開存的資料縫回來（第 16 列）=====
SELECT o.id, u.name AS user_name, e.title, z.name AS zone_name, o.quantity, o.unit_price, o.status
FROM orders o
JOIN users u ON u.id = o.user_id
JOIN ticket_zones z ON z.id = o.zone_id
JOIN events e ON e.id = z.event_id
ORDER BY o.id;
