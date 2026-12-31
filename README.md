# Interface-Assessment

## Test users

The API creates these users the first time it starts:

| Email | Role | Can do |
|---|---|---|
| `hr@example.com` | HR | Manage all employees, allowances and deductions, and see every payslip |
| `sara.ali@example.com` | Employee | See only their own payslip |
| `omar.hassan@example.com` | Employee | See only their own payslip |

No passwords are stored in this repository. Before the first run, copy
`Backend/src/Payroll.Api/appsettings.Local.example.json` to `appsettings.Local.json` in the same folder
and replace every `change-me` value. The user passwords are:

- `SeedData:HrPassword` for the HR user
- `SeedData:EmployeePassword` for both employees

Each password needs at least 6 characters, with an uppercase letter, a lowercase letter, a digit and a symbol.
The `change-me` values do not meet these rules, so the API does not start until they are replaced.

The passwords are only used when the users are created. Changing them in the file later does not update existing users.
