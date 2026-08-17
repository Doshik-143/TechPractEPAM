SELECT
    co.id AS order_id,
    COUNT(*) AS items_count
FROM customer_order co
INNER JOIN order_details od
    ON co.id = od.customer_order_id
WHERE co.operation_time BETWEEN '2021-01-01' AND '2021-12-31'
GROUP BY co.id
HAVING COUNT(*) >
(
    SELECT AVG(items_count)
    FROM
    (
        SELECT
            COUNT(*) AS items_count
        FROM order_details
        GROUP BY customer_order_id
    )
)
ORDER BY items_count ASC, order_id ASC;