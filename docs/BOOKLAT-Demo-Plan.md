# BOOKLAT Demo and Tester Plan

## Setup

1. Start BOOKLAT and wait for startup database migration/seeding to finish. The ISBN checksum repair migration updates affected existing catalog ISBN keys and their copy/request references; you do not need to delete the database for that repair.
2. The demo seeder adds its supplemental records once, identified by a `DEMO_DATA_SEEDED` activity entry. It does not reset or restore demo records after a tester changes them.
3. Sign in to Manage with an **active librarian account already configured in your environment**. The sample seed staff row uses a placeholder password hash and is not a usable demo login.
4. Demo IDs and titles are test data. Do not enter real borrower information or accept real payments during this walkthrough.

## Seeded test inputs

| Purpose | Input | Expected initial state |
|---|---|---|
| Eligible borrower / borrow request / FIFO queue | School ID `02000990001` (Alex Demo) | Active, verified, credit score 85; no loans initially |
| Pending identity verification | School ID `02000990002` (Sam Pending) | Active, not verified; appears under Manage Requests > New accounts |
| Return processing | School ID `02000990003` (Taylor Return) | Verified, credit score 75; has a seeded late return request |
| Low credit eligibility | School ID `02000990004` (Jordan LowScore) | Verified, credit score 55; suspended for borrowing |
| Pending librarian borrow request | `Demo: Data Structures Lab`, ISBN `9798123456781`, copy `DEMO-2026-001` | One pending borrow request plus one available copy |
| Available title to request | `Demo: Database Design Workshop`, ISBN `9798123456798` | Two available copies |
| Return request + queue | `Demo: Return Condition Practice`, ISBN `9798123456804`, copy `DEMO-2026-005` | Return pending; Alex Demo is first in its FIFO queue |
| Part-paid fine | `Demo: Damaged Copy Ledger`, ISBN `9798123456811`, copy `DEMO-2026-006` | Returned damaged; ₱75.00 assessed, ₱25.00 paid, ₱50.00 outstanding |
| Thesis catalog | `Demo: Campus Network Research` | Active sample thesis; no PDF attached |

The original starter seed also includes physics, discrete-math, and other sample books, two return requests, a queue entry, and an unpaid fine. Actual displayed availability is recalculated from copy/request/loan rows, so it can change as the demo is run.

## Panelist presentation (about 7–10 minutes)

### Opening (30 seconds)

**Say:** “BOOKLAT connects the catalog, borrower requests, staff decisions, returns, fines, and reporting to the same database. I’ll demonstrate the borrower and librarian paths, then show how the resulting records appear in the report.”

### Catalog and ISBN (1 minute)

1. Open **Browse** and search for `Demo: Data Structures Lab`.
2. Point out that the ISBN is displayed in BOOKLAT's consistent visual grouping: `979-812345678-1`. Search still accepts `9798123456781` without separators.
3. Open **Manage > Books** and locate the same title; show that the ISBN and live availability are consistent there.
4. If demonstrating data entry, open **Add book** and enter `9798123456781` in ISBN, then move focus or confirm. The field formats it before save; do not save a duplicate seeded ISBN. For a real new entry, use a unique, valid ISBN and verify its available-copy count.

**Say:** “ISBN separators are normalized at entry and stored consistently for new books. Existing ISBN keys and their copy/request relationships are preserved. The displayed grouping is a BOOKLAT convention; official ISBN registrant-group hyphens can vary by ISBN range. Fine amounts are shown in Philippine pesos.”

### Borrower and librarian flow (3–4 minutes)

1. Use the dashboard eligibility lookup for `02000990001` (Alex Demo): expect score `85`, Good Standing, eligible.
2. In **Browse**, open `Demo: Database Design Workshop`. Submit a borrow request using borrower ID `02000990001`.
3. Switch to **Manage > Requests > Borrow req.** and approve it. Point out the status change and resulting loan/copy record.
4. Open **Manage > Requests > Returns**. The category-specific grid shows item, date borrowed, due date, days overdue, return-request date, and status; process Taylor Return's request for `Demo: Return Condition Practice`. Choose **Good**, leave the suggested fine unchanged, choose **No payment now**, and accept.
5. Show the borrower queue and return status updates; explain that overdue credit deductions are one point per Monday–Saturday overdue day (Sundays excluded).

### Fine, report, and close (2–3 minutes)

1. Select the seeded damaged-return record for `Demo: Damaged Copy Ledger`; show ₱75.00 assessed, ₱25.00 paid, and ₱50.00 outstanding.
2. Open **Manage > Requests > Fines**, record a `20.00` cash installment with reference `DEMO-FINE-001`; verify outstanding `30.00`. Record the final `30.00` with reference `DEMO-FINE-002`; verify Paid / `0.00` outstanding.
3. Open **Manage > Reports**, choose **All Sections**, set a period including the current records, and export `BOOKLAT_Demo_Report.csv`. Show the same ISBN display and the availability, requests, loan counts, and queue information.

**Close with:** “Each screen reads or updates the same database-backed records, with role-specific actions. The report gives the librarian a consolidated view of catalog and circulation activity.”

## Likely panelist questions

| Question | Suggested answer |
|---|---|
| Is the catalog hard-coded? | No. Demo seed rows are inserted into SQL Server; Browse, Manage, circulation, and reports read those rows through application services. |
| Why might a 13-digit ISBN be rejected? | Length alone is not enough: ISBN-10/13 must have a valid check digit. BOOKLAT validates the check digit before saving. |
| Are the displayed hyphens the official ISBN registration groups? | No. This is a fixed display grouping for consistency; official registration-group separators vary. The underlying digits remain unchanged. |
| Does restarting reset the demo? | No. The supplemental seed is one-time and non-destructive. Use a disposable demo database or restore a backup for a clean run. |
| Can librarians customize a fine? | Yes. Return review allows the librarian to set the assessed amount and record no, full, or partial payment; later installments update the outstanding balance. |
| How does overdue credit work? | The borrower loses one point per overdue Monday–Saturday day; Sundays are excluded. The score is bounded from 0 to 100. |

## Walkthrough

### 1. Confirm the catalog is database-backed

- Open **Browse** and search for `Demo: Data Structures Lab`.
- Confirm the title and copy status appear. Select the title and review its details.
- Search for `Demo: Campus Network Research` and confirm the thesis appears.
- Expected: these records came from the seeder into SQL Server; Browse reads them through the catalog service.

### 2. Check borrower eligibility

Use the dashboard's eligibility lookup and enter each ID:

1. `02000990001` → Alex Demo, score 85, **Good Standing**, eligible.
2. `02000990004` → Jordan LowScore, score 55, **Suspended**, not eligible.
3. `02000990002` → Sam Pending, not verified, not eligible until staff verification.

### 3. Verify an account

- Sign in as librarian; open **Manage > Requests > New accounts**.
- Select Sam Pending (`02000990002`) and click **Verify account**.
- Recheck eligibility using `02000990002`.
- Expected: the account is now verified. It still must meet the credit and overdue-loan rules to borrow.

### 4. Submit and approve a borrower request

- In Browse, select `Demo: Database Design Workshop` and choose the borrow-request action.
- Enter borrower ID `02000990001` and submit.
- In **Manage > Requests > Borrow req.**, locate the new request and approve it.
- Expected: one available copy becomes borrowed, a loan is created, and the request is no longer pending.

### 5. Approve the pre-seeded request

- In **Manage > Requests > Borrow req.**, locate `Demo: Data Structures Lab` for Alex Demo.
- Approve it.
- Expected: copy `DEMO-2026-001` is checked out and the request status becomes approved. The book still has a separate available copy.

### 6. Process a return and exercise FIFO queue pickup

- Open **Manage > Requests > Returns** and select Taylor Return's `Demo: Return Condition Practice` request.
- Select condition **Good**; leave the suggested fine unchanged and choose **No payment now**; accept the return.
- Open **Manage > Requests > Book queue**. Select Alex Demo's queue entry for the same title and choose **Mark ready**.
- The entry should now be ready for pickup. Select it and choose **Check out copy**.
- Expected: the returned copy becomes available, is reserved for the first queued borrower, then becomes borrowed at checkout. The late return reduces Taylor's credit by one point for each overdue Monday–Saturday day (Sundays excluded).

### 7. Assess a custom damage fine with a partial payment

- Open **Manage > Requests > Returns** and select one of the original seeded pending returns, preferably Physics for Juan Dela Cruz (`02000123456`).
- Set condition to **Damaged**.
- Set **Fine assessed** to `75.00` (the suggested late fee can be edited).
- Choose **Record partial payment**; enter `25.00`; choose `Cash`; use reference `DEMO-RETURN-001`.
- Accept the return.
- Expected: the copy is marked damaged; the fine is ₱75.00 assessed, ₱25.00 paid, ₱50.00 outstanding, and status is **Partial**. The late credit-score deduction is based on overdue days, not the damage condition.

### 8. Reject a return without charging a condition fine

- Select a different original pending return, preferably Discrete Mathematics for Ana Cruz (`02000123457`).
- Click **Reject return** and enter reason `Please bring the book to the desk for inspection.`
- Expected: the request is rejected, the loan remains active/overdue, and rejecting it does not assess a damage fine or apply the return credit-score change.

### 9. Record installments against an existing fine

- Open **Manage > Requests > Fines** and locate `Demo: Damaged Copy Ledger`.
- Expected starting balance: ₱75.00 assessed, ₱25.00 paid, ₱50.00 outstanding.
- Record a payment of `20.00`, method `Cash`, reference `DEMO-FINE-001`.
- Refresh the fine list. Expected balance: ₱30.00 outstanding and status **Partial**.
- Record the final `30.00` payment with reference `DEMO-FINE-002`.
- Expected balance: ₱0.00 outstanding and status **Paid**.

### 10. Review reports

- Open **Manage > Reports** and generate a custom report covering today (or the date range that includes the seeded catalog records).
- Use section **All Sections** and export to a file such as `BOOKLAT_Demo_Report.csv`.
- Expected: catalog rows include availability/status, request status, date received, call number, edition, volumes, borrow count, and queue count. The seeded demo titles should be present.

## Reset / repeat guidance

The supplemental demo seed is intentionally one-time and non-destructive. Processing requests, payments, and loans changes those database rows; restarting BOOKLAT does not restore their initial statuses. To repeat the walkthrough from a clean state, use a separate disposable LocalDB database or restore a database backup. Do not delete production/library records to reset a demo.