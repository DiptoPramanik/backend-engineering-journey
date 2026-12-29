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
Fetch all employees along with their department names.

If an employee does not belong to any existing
department, the department name should be NULL.


Expected Output:
----------------------------------------------------
emp_id       name       dept_name
1            Alice      HR
2            Bob        IT
3            Mark       NULL
4            Dipto      HR


====================================================
*/

-- Write your SQL query below:

SELECT
    e.emp_id,
    e.name,
    d.dept_name
FROM Employee e
LEFT JOIN Department d
    ON e.dept_id = d.dept_id;