-- LeetCode Problem: 577. Employee Bonus
-- Difficulty: Easy
-- Topic: LEFT JOIN, WHERE, IS NULL
-- Approach: Find employees with missing or low bonuses

select Employee.name, Bonus.bonus
from Employee 
left join Bonus
on Employee.empId = Bonus.empId
Where bonus IS NULL or bonus <1000

--Right Join
-- select Employee.name, Bonus.bonus
-- from Bonus 
-- right join Employee
-- on Employee.empId = Bonus.empId
-- Where bonus IS NULL or bonus <1000