
-- LeetCode Problem: 182. Duplicate Emails
-- Difficulty: Easy
-- Topic: GROUP BY, HAVING
-- Approach: Grouping duplicate email addresses


select email as Email
from person
group by email
having count(email)>1