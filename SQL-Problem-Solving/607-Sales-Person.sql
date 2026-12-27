-- LeetCode Problem: 607. Sales Person
-- Difficulty: Easy
-- Topic: LEFT JOIN, Subquery, NOT IN
-- Approach: Find salespersons who did not have any orders associated with the company 'RED'.

select s.name
from SalesPerson s
where s.name not in 
(
    select s.name
    from SalesPerson s
       left join Orders o on s.sales_id = o.sales_id
       left join Company c on c.com_id = o.com_id
    where c.name = 'RED'
)