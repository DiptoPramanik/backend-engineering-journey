
-- LeetCode Problem: 1069. Product Sales Analysis II
-- Difficulty: Easy
-- Topic: GROUP BY, SUM()
-- Approach: Calculate the total quantity sold for each product.

select product_id,
    SUM(quantity) as total_quantity
from Sales
group by product_id