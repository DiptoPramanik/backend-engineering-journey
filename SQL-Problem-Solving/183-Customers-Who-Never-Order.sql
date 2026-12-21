
-- LeetCode Problem: 183. Customers Who Never Order
-- Difficulty: Easy
-- Topic: LEFT JOIN, IS NULL
-- Approach: Find customers without matching orders

select name as customers
from customers
left join orders
on customers.id = orders.customerId
where orders.customerId Is NULL