-- 驗收表 14 列全部做完後才執行：塞 10 萬筆假訂單，讓 EXPLAIN 看得出索引效果
INSERT INTO shows (title, start_time, ticket_price, venue_id, remaining_qty)
VALUES ('壓測場', '2027-07-01 11:00+00', 1000, 1, 0);

INSERT INTO orders (show_id, buyer_email, quantity, created_at)
SELECT (SELECT max(id) FROM shows), 'fake' || g || '@example.com', 1, now()
FROM generate_series(1, 100000) AS g;

ANALYZE orders;
