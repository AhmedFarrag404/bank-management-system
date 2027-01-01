# Bank Management System

A desktop banking application built with C#, Windows Forms, ADO.NET
and SQL Server, using a 3-tier architecture.

## Features
- Client and user management
- Role-based permissions
- Deposit, withdrawal and transfer with transaction history
- Login register
- Currency exchange with live rates and a calculator

## Screenshots
![Login](screenshots/1-login.png)

![Clients](screenshots/2-clients.png)

![Transactions](screenshots/3-transactions.png)

![Transfer](screenshots/4-transfer.png)

![Users](screenshots/5-users.png)

![Currency](screenshots/6-currency.png)

## Project Structure
| Folder | Layer |
|---|---|
| `Bank Management System` | Presentation (Windows Forms) |
| `BankBusinessLayer` | Business logic |
| `BankDataAccessLayer` | Data access (ADO.NET) |

## How to Run
Requires .NET 10 and SQL Server.

1. Run `schema.sql`, then `currencies.sql` in SQL Server Management Studio.
2. Check the connection string in `BankDataAccessLayer/clsDataAccessSettings.cs`.
3. Open the solution inside `Bank Management System` and run it.
4. First login: `admin` / `admin` (change the password after signing in).

## Note
This is a learning project, not a production banking system.
