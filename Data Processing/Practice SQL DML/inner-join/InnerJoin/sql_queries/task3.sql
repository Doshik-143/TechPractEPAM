SELECT DISTINCT pt.title, p.price
FROM person per
INNER JOIN customer c
    ON per.id = c.person_id
INNER JOIN customer_order co
    ON c.person_id = co.customer_id
INNER JOIN order_details od
    ON co.id = od.customer_order_id
INNER JOIN product p
    ON od.product_id = p.id
INNER JOIN product_title pt
    ON p.product_title_id = pt.id
WHERE per.birth_date BETWEEN '2000-01-01' AND '2010-12-31'
ORDER BY pt.title ASC, p.price ASC;