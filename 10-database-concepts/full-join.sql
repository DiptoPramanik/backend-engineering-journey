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
Need a final view of Employee and Department - including all departments and all employees


Expected Output:
----------------------------------------------------
emp_id       name       dept_name
1            Alice      HR 
4            Dipto      HR
2            Bob        IT
3            Mark       Null
Null         Null     Marketing



====================================================
*/

-- SQL query below:

SELECT
    e.emp_id,
    e.name,
    d.dept_name
FROM Employee e
FULL JOIN Department d
-- or FULL OUTER JOIN Department d
    ON e.dept_id = d.dept_id;
