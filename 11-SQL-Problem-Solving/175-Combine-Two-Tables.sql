-- LeetCode Problem: 175. Combine Two Tables
-- Difficulty: Easy
-- Topic: LEFT JOIN


select firstName, lastName, city, state
from Person left join Address
on Person.personId = Address.personId;

-- Right Join
-- select firstName, lastName, city, state
-- from Address right join Person
-- on Person.personId = Address.personId;