/*
====================================================
ACID PROPERTY: ATOMICITY
====================================================

Initial Accounts Table
----------------------------------------------------
id          name          balance
1           Alice         1000
2           Bob           1000

====================================================
SCENARIO 1: SUCCESSFUL TRANSACTION
====================================================

Transfer 200 from Alice to Bob.

Expected Output:
----------------------------------------------------
id          name          balance
1           Alice         800
2           Bob           1200

====================================================
*/

START TRANSACTION;

UPDATE Accounts
SET balance = balance - 200
WHERE name = 'Alice';

UPDATE Accounts
SET balance = balance + 200
WHERE name = 'Bob';

COMMIT;

SELECT * FROM Accounts;


/*
====================================================
SCENARIO 2: FAILED TRANSACTION
====================================================

Transfer 2000 from Alice to Bob.

Problem:
Alice has only 800 balance.
She cannot transfer 2000.

Expected Output after ROLLBACK:
----------------------------------------------------
id          name          balance
1           Alice         800
2           Bob           1200

Both operations must be rolled back.

====================================================
*/

START TRANSACTION;

UPDATE Accounts
SET balance = balance - 2000
WHERE name = 'Alice';

UPDATE Accounts
SET balance = balance + 2000
WHERE name = 'Bob';

ROLLBACK;

SELECT * FROM Accounts;


/*
====================================================
CONCLUSION: ATOMICITY
====================================================

Atomicity means ALL or NOTHING.

If a transaction fails, all changes made
within that transaction must be rolled back.

If a transaction succeeds, all changes
are committed.

====================================================
*/



/*
====================================================
              ACID PROPERTY: CONSISTENCY
====================================================

Definition:
----------------------------------------------------
Consistency ensures that every successful database
transaction takes the database from one valid state
to another valid state without violating any rules
or constraints.

Accounts Table
----------------------------------------------------
id          name          balance
1           Alice         1000
2           Bob           1000


DATABASE RULES:
----------------------------------------------------
1. Account ID must be UNIQUE.
2. Account name must NOT be NULL.
3. Account balance must NOT be NULL.
4. Account balance must NEVER be negative.

These rules ensure that the database always
maintains valid and consistent data.


====================================================
SCENARIO 1: VALID TRANSACTION
====================================================

Problem:
----------------------------------------------------
Transfer 200 from Alice to Bob.

Initial State:
----------------------------------------------------
id          name          balance
1           Alice         1000
2           Bob           1000


Transaction:
----------------------------------------------------
1. Deduct 200 from Alice.
2. Add 200 to Bob.

Expected Output:
----------------------------------------------------
id          name          balance
1           Alice         800
2           Bob           1200


CONSISTENCY CHECK:
----------------------------------------------------
1. Alice's balance = 800 (Valid).
2. Bob's balance = 1200 (Valid).
3. No balance is negative.
4. Total balance remains unchanged (2000).

Result:
----------------------------------------------------
All database rules are maintained.
The transaction moves the database from one
valid state to another valid state.

====================================================
*/

START TRANSACTION;

SELECT balance
FROM Accounts
WHERE name = 'Alice';

UPDATE Accounts
SET balance = balance - 200
WHERE name = 'Alice';

UPDATE Accounts
SET balance = balance + 200
WHERE name = 'Bob';

COMMIT;


/*
====================================================
SCENARIO 2: INVALID TRANSACTION
====================================================

Problem:
----------------------------------------------------
Attempt to withdraw 2000 from Alice.

Current State:
----------------------------------------------------
id          name          balance
1           Alice         800
2           Bob           1200


Calculation:
----------------------------------------------------
Alice's current balance = 800
Withdrawal amount        = 2000
New balance              = -1200


CONSISTENCY RULE:
----------------------------------------------------
Account balance must NEVER be negative.

CHECK (balance >= 0)


Expected Behavior:
----------------------------------------------------
The database rejects the UPDATE because
the new balance (-1200) violates the CHECK constraint.

The database prevents an invalid balance from
being stored.


Expected Output:
----------------------------------------------------
id          name          balance
1           Alice         800
2           Bob           1200


Result:
----------------------------------------------------
The database maintains its valid state.

NOTE:
----------------------------------------------------
The CHECK constraint prevents invalid data.
ROLLBACK cancels the current transaction changes.

====================================================
*/


START TRANSACTION;

UPDATE Accounts
SET balance = balance - 2000
WHERE name = 'Alice';

-- This UPDATE should fail because balance cannot be negative.

ROLLBACK;


/*
====================================================
CONSISTENCY IMPLEMENTATION: SQL CONSTRAINTS
====================================================

PRIMARY KEY:
----------------------------------------------------
Ensures every account has a unique ID.


NOT NULL:
----------------------------------------------------
Ensures account name and balance cannot be NULL.


CHECK:
----------------------------------------------------
Ensures account balance cannot be negative.


====================================================
TABLE CREATION
====================================================
*/

CREATE TABLE Accounts (
    id INT PRIMARY KEY,
    name VARCHAR(50) NOT NULL,
    balance DECIMAL(10,2) NOT NULL
        CHECK (balance >= 0)
);


/*
====================================================
FINAL CONCLUSION
====================================================

CONSISTENCY = MAINTAINING VALID DATABASE STATE

A successful transaction must follow all defined
database constraints and business rules.

The database must move from one valid state
to another valid state.


====================================================
*/


/*
====================================================
ACID PROPERTY: ISOLATION
====================================================

Accounts Table
----------------------------------------------------
id          name          balance
1           Alice         1000


Problem:
----------------------------------------------------
Two users try to withdraw money from the same
bank account at the same time.

Transaction A:
Withdraw 700.

Transaction B:
Withdraw 500.


Without Proper Isolation:
----------------------------------------------------
Both transactions may read the same old balance
(1000) before either transaction updates it.

This can cause concurrency problems and may lead
to an incorrect account balance.


====================================================
ISOLATION IMPLEMENTATION
====================================================
*/

-- Transaction A

SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;

BEGIN TRANSACTION;

SELECT balance
FROM Accounts
WHERE id = 1;

-- Withdraw 700

UPDATE Accounts
SET balance = balance - 700
WHERE id = 1;

COMMIT;


/*
====================================================
TRANSACTION B
====================================================

Transaction B also wants to withdraw 500.

If Transaction A is still running and holds
conflicting locks, Transaction B must wait.

After Transaction A commits:

Transaction B reads the updated balance (300).

Since Alice has only 300, withdrawing 500
must be rejected.

====================================================
*/

SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;

BEGIN TRANSACTION;

SELECT balance
FROM Accounts
WHERE id = 1;

-- Current balance = 300
-- Requested withdrawal = 500
-- Withdrawal must be rejected.

ROLLBACK;


/*
====================================================
EXPECTED FINAL OUTPUT
====================================================

Accounts Table
----------------------------------------------------
id          name          balance
1           Alice         300


CONCLUSION:
----------------------------------------------------
Isolation ensures that multiple concurrent
transactions do not interfere with each other
improperly.

Each transaction behaves as if it were executed
independently, maintaining a safe and consistent
database state.

====================================================
*/



/*
====================================================
ACID PROPERTY: DURABILITY
====================================================

Accounts Table
----------------------------------------------------
id          name          balance
1           Alice         1000
2           Bob           1000


Problem:
----------------------------------------------------
Alice wants to transfer 200 from her account
to Bob's account.

Transaction:
----------------------------------------------------
1. Deduct 200 from Alice.
2. Add 200 to Bob.
3. Commit the transaction.


====================================================
DURABILITY IMPLEMENTATION
====================================================
*/

BEGIN TRANSACTION;

-- Deduct 200 from Alice

UPDATE Accounts
SET balance = balance - 200
WHERE id = 1;

-- Add 200 to Bob

UPDATE Accounts
SET balance = balance + 200
WHERE id = 2;

-- Permanently save the changes

COMMIT;


/*
====================================================
AFTER COMMIT
====================================================

Accounts Table
----------------------------------------------------
id          name          balance
1           Alice         800
2           Bob           1200


SYSTEM FAILURE SCENARIO:
----------------------------------------------------

Suppose the server crashes after COMMIT.

When the database restarts:

Alice's balance remains 800.
Bob's balance remains 1200.

The committed changes are not lost.


====================================================
VERIFY THE SAVED DATA
====================================================
*/

SELECT * FROM Accounts;


/*
====================================================
CONCLUSION:
====================================================

Durability ensures that once a transaction
is committed, its changes are permanently
saved in the database.

Even if a system crash or power failure
occurs after COMMIT, the committed changes
will not be lost.

====================================================
*/
 

