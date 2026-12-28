-- LeetCode Problem: 1068. Product Sales Analysis I
-- Difficulty: Easy
-- Topic: LEFT JOIN, JOIN
-- Approach: Retrieve product names along with their sales year and price.

select product_name, year, price
from Sales
left join Product 
on Sales.product_id = Product.product_id