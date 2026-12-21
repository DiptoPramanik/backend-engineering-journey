
-- LeetCode Problem: 181. Employees Earning More Than Their Managers
-- Difficulty: Easy
-- Topic: Self Join
-- Approach: Using Implicit Join (Comma Join)

select a.name AS Employee
FROM
    Employee AS a,
    Employee AS b

WHERE
    a.managerId = b.id
    AND a.salary > b.salary