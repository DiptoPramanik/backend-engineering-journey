/*


Employee Table
----------------------------------------------------
emp_id       name       dept_id
1            Alice      10
2            Bob        20
3            Mark       30
4            Dipto      10


Department Table
----------------------------------------------------
dept_id      dept_name
10           HR
20           IT
40           Marketing


Problem:
----------------------------------------------------
Return employees who do not belong to any department.


Expected Output:
----------------------------------------------------
name       
Mark       



====================================================
*/

-- SQL query below:

SELECT
    e.name

FROM Employee e
LEFT JOIN Department d
    ON e.dept_id = d.dept_id
WHERE d.dept_id IS NULL

Problem:
----------------------------------------------------
Return departments that do not have any employees assigned to them.


Expected Output:
----------------------------------------------------
dept_name       
Marketing     

-- SQL query below:
SELECT
    d.dept_name
FROM Employee e
RIGHT JOIN Department d
    ON e.dept_id = d.dept_id
WHERE e.emp_id IS NULL;