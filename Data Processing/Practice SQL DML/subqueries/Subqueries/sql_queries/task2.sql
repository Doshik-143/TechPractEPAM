SELECT
    per.surname,
    per.name,
    SUM(od.price_with_discount * od.product_amount) AS total_expenses
FROM person per
INNER JOIN customer c
    ON per.id = c.person_id
INNER JOIN customer_order co
    ON c.person_id = co.customer_id
INNER JOIN order_details od
    ON co.id = od.customer_order_id
WHERE per.birth_date BETWEEN '2000-01-01' AND '2010-12-31'
GROUP BY per.id, per.surname, per.name
HAVING SUM(od.price_with_discount * od.product_amount) >
(
    SELECT AVG(total_sum)
    FROM
    (
        SELECT
            SUM(od2.price_with_discount * od2.product_amount) AS total_sum
        FROM customer c2
        INNER JOIN customer_order co2
            ON c2.person_id = co2.customer_id
        INNER JOIN order_details od2
            ON co2.id = od2.customer_order_id
        GROUP BY c2.person_id
    )
)
ORDER BY total_expenses ASC, per.surname ASC;