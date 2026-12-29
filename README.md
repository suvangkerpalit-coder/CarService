# Car Repair and Servicing

A desktop app I made in C# for a car workshop. Customers book services for their car, admins keep track of the jobs, and a super admin looks after the admin accounts.

![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Windows-0078D6)

## Why I made this

A lot of small workshops still write their jobs in a notebook. Pages get lost and nobody is sure which car is ready. I wanted a program where every booking, its price and its status sit in one place, so the customer and the workshop look at the same thing.

## What it does

There are three kinds of users.

| Role | What they can do |
|---|---|
| Customer | Make an account on the Register page and log in. Pick one or more services in a single booking. Tick Emergency if the job is urgent (500 Tk is added once). See the total before booking. Check the status of every booking. |
| Admin | See all bookings, with emergency ones on top in red. Change a status to Pending, In Progress or Completed. Add new services with a price. |
| Super Admin | See all users. Add admins. Delete admins. |

The Register page only makes customer accounts. Nobody can make themselves an admin. Admin accounts are added by the super admin from the super admin dashboard.

The login page also has a Show/Hide password button and a Remember Me box. The dashboards can be maximized to full screen.

## How a booking goes

1. The customer registers and logs in.
2. They tick the services they need, type the car number and press Book.
3. The admin sees the new booking at the top if it is an emergency.
4. The admin changes the status as the work moves on.
5. The customer sees the new status in their list.

## Built with

- C# and Windows Forms (.NET)
- Microsoft SQL Server and SQL Server Management Studio
- ADO.NET (System.Data.SqlClient)
- Visual Studio, Git and GitHub


## Screenshots

### Login & Register

| Login | Register |
|---|---|
| ![Login](screenshots/login.png) | ![Register](screenshots/register.png) |

### Dashboard

| Customer | Admin | Super Admin |
|---|---|---|
| ![Customer](screenshots/customer.png) | ![Admin](screenshots/admin.png) | ![Super Admin](screenshots/superadmin.png) |


## How to run it

You need Windows, Visual Studio with the ".NET desktop development" part, and SQL Server with SSMS.

1. Download the project.

   ```
   git clone https://github.com/your-username/CarService.git
   ```

2. Open SSMS, open `database.sql` and run it. It creates the database `CarServiceDB`, the tables and a few sample services.
3. Open `CarService.sln` in Visual Studio.
4. Open `DB.cs` and look at the connection string:

   ```csharp
   static string cs = @"Data Source=localhost;Initial Catalog=CarServiceDB;Integrated Security=True;TrustServerCertificate=True";
   ```

   I used `localhost` as the server name. If your server has another name, put that after `Data Source=`.
5. Press F5. If Visual Studio says a package is missing, right click the solution and choose Restore NuGet Packages.

## First login

The super admin username is `superadmin` and the password is `1234`. This is only for testing. Log in as the super admin to add admins. Customers make their own account with the Register button on the login page.

## Database

```mermaid
erDiagram
    Users ||--o{ Bookings : makes
    Bookings ||--o{ BookingItems : contains
    Services ||--o{ BookingItems : "is chosen in"
```

| Table | What it keeps |
|---|---|
| Users | Name, username, password and role (SuperAdmin, Admin or Customer) |
| Services | Service names and prices |
| Bookings | One row for each booking: the customer, car number, date, status and emergency charge |
| BookingItems | The services inside each booking, with the price at that time |

One booking can have many services, so they live in their own table. The total of a booking is the sum of its service prices plus the emergency charge.

## Files

```
CarService
├── DB.cs               connects to the database and runs queries
├── Theme.cs            colors and styles shared by all windows
├── LoginForm.cs        login window
├── RegisterForm.cs     new customer account window
├── CustomerForm.cs     customer dashboard
├── AdminForm.cs        admin dashboard
├── SuperAdminForm.cs   super admin dashboard
├── database.sql        creates the database
└── README.md
```

## What is still left

- [x] Login for three roles
- [x] Many services in one booking
- [x] Emergency charge
- [x] Full screen for the dashboards
- [x] Only the super admin can make admins
- [ ] Hash the passwords. Right now they are saved as plain text
- [ ] Print an invoice for a booking
- [ ] Search box for bookings
- [ ] Monthly income report

## Author

Suvangker Palit Shuvo, CSE student at AIUB.

GitHub: [your-username](https://github.com/your-username)
