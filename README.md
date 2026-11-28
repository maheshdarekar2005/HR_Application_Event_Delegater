# HR Application – Event-Driven Payroll Management

![C#](https://img.shields.io/badge/Language-C%23-512BD4?logo=dotnet&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-11.0-512BD4?logo=dotnet&logoColor=white)
![Application](https://img.shields.io/badge/Application-Console-blue)
![Architecture](https://img.shields.io/badge/Architecture-Event--Driven-0E7490)

## Overview

A C# console application that demonstrates an object-oriented, event-driven approach to employee payroll processing. It calculates salaries for permanent and temporary employees, applies a 10% TDS deduction, adds employee-specific bonuses, enforces a maximum payable salary, and generates simulated SMS and email notifications through delegates and events.

Developed as a C-DAC practical assignment to demonstrate core C# and .NET programming concepts through a simplified HR and payroll scenario.

## Features

- Abstract `Employee` base class with permanent and temporary employee types.
- Automatically generated employee IDs exposed through a read-only property.
- Encapsulated employee properties with protected salary setters.
- Automatic deduction of 10% TDS from basic salary.
- Employee-specific bonus calculation: 10% for permanent employees and 5% for temporary employees.
- Maximum final payable salary validation of ₹1,50,000 using constants and exceptions.
- Event-driven SMS and email notifications simulated through console output.
- Company information displayed through a static constructor.
- Runtime polymorphism using an array of `Employee` references.

## Technologies Used

| Technology | Purpose |
| --- | --- |
| C# | Programming language and business logic |
| .NET 11.0 | Target framework specified in the project file |
| Console Application | Command-line execution and output |
| Delegates and Events | Publisher–subscriber notification mechanism |
| Object-Oriented Programming | Employee hierarchy and payroll processing |

## Project Structure

```text
HR_Application_Event/
├── Employee.cs                 # Abstract base class, properties and events
├── PermanentEmp.cs             # Permanent employee bonus implementation
├── TempEmp.cs                  # Temporary employee bonus implementation
├── Message.cs                  # SMS and email notification handlers
├── Program.cs                  # Entry point and payroll processing
└── HR_Application_Event.csproj # .NET project configuration
```

## Object-Oriented Design

| Concept | Implementation |
| --- | --- |
| Abstraction | Abstract `Employee` class and `giveBonus()` method |
| Encapsulation | Private fields, read-only `Id`, protected setters |
| Inheritance | `PermanentEmp` and `TempEmp` inherit from `Employee` |
| Polymorphism | Overridden `giveBonus()` invoked through `Employee` references |
| Constructor chaining | Child constructors initialize the base class using `base(...)` |
| Static members | Shared ID counter, bonus rates and static constructor |
| Delegates | `MyDelegate` defines the notification handler signature |
| Events | `SalaryMessage` connects payroll processing with notification handlers |
| Exception handling | Salary validation throws an exception if the limit is exceeded |

## Application Architecture

```mermaid
classDiagram
    class Employee {
        <<abstract>>
        +Id int
        +Name string
        +Salary double
        +NetSalary double
        +givebasic_salary()
        +giveBonus()*
        +paySalary()
        -giveNotifaction()
    }
    class PermanentEmp {
        +giveBonus()
    }
    class TempEmp {
        +giveBonus()
    }
    class Message {
        +SMS(name, salary)
        +Email(name, salary)
    }
    class EntryPoint {
        -Main(args)
    }
    Employee <|-- PermanentEmp
    Employee <|-- TempEmp
    Employee ..> Message : SalaryMessage event subscribers
    EntryPoint ..> Employee : Employee array
    EntryPoint ..> Message : subscribes handlers
```

## Payroll Calculation

The application uses a simplified salary calculation for demonstration purposes:

```text
TDS = Basic Salary × 10%
Bonus = Basic Salary × Employee Bonus Rate
Net Salary = Basic Salary - TDS + Bonus
```

| Salary component | Permanent employee | Temporary employee |
| --- | ---: | ---: |
| Basic salary (example) | ₹10,000 | ₹10,000 |
| TDS deduction | ₹1,000 | ₹1,000 |
| Bonus rate | 10% | 5% |
| Bonus amount | ₹1,000 | ₹500 |
| Final net salary | ₹10,000 | ₹9,500 |

If the calculated net salary exceeds ₹1,50,000, the application throws an exception before assigning the bonus-adjusted salary and sending notifications.

## Event-Driven Workflow

```mermaid
flowchart TD
    A[Create employee objects] --> B[Subscribe SMS and Email handlers]
    B --> C[Call paySalary]
    C --> D[Deduct 10 percent TDS]
    D --> E[Calculate employee-specific bonus]
    E --> F{Net salary within limit?}
    F -->|No| G[Throw exception]
    F -->|Yes| H[Update net salary]
    H --> I[Raise SalaryMessage event]
    I --> J[SMS console notification]
    I --> K[Email console notification]
```

The `Employee` class acts as the event publisher, while the `SMS()` and `Email()` methods in `Message` act as subscribers. Both handlers are registered in `Program.cs` using the `+=` operator.

```csharp
emp[i].SalaryMessage += m.SMS;
emp[i].SalaryMessage += m.Email;
```

The event is raised after salary calculation and validation, demonstrating the publisher–subscriber pattern.

## Getting Started

### Prerequisites

- A .NET SDK that supports the `net11.0` target framework (as configured in the current `.csproj`).
- Visual Studio, Visual Studio Code, or another C# development environment (optional).

### Build and Run

Clone or download the repository from GitHub, then open a terminal in the directory containing `HR_Application_Event.csproj`.

```bash
dotnet --version
dotnet restore
dotnet build
dotnet run
```

If your installed SDK does not support `net11.0`, install a compatible SDK or change the target framework to an installed, compatible .NET version.

## Sample Output

The project creates two permanent employees and one temporary employee. The following is the expected salary breakdown after the notification amount correction described below:

| Employee | Type | Basic salary | Net salary |
| --- | --- | ---: | ---: |
| Employee 1 | Permanent | ₹12,000 | ₹12,000 |
| Employee 2 | Temporary | ₹10,000 | ₹9,500 |
| Employee 3 | Permanent | ₹15,000 | ₹15,000 |

Each successful salary payment produces an SMS and an email message in the console. These are simulated notifications, not real messages delivered to external services.

## Current Implementation Note

In the reviewed version, `Employee.paySalary()` passes the original `Salary` to `giveNotifaction()`. To report the actual payable salary in both notifications, use `NetSalary` instead:

```csharp
public void paySalary()
{
    givebasic_salary();
    giveBonus();
    giveNotifaction(Name, NetSalary);
}
```

The current implementation is an educational console application: employee records are hardcoded in an array, data is not persisted, and an unhandled salary validation exception can terminate processing. The 10% TDS rule is a simplified assignment requirement, not a statutory payroll tax calculation.

## Future Enhancements

- Add interactive employee registration and management.
- Store employee and payroll records in a database.
- Introduce configurable tax and bonus rules.
- Use `decimal` for financial calculations and validate salary inputs.
- Handle exceptions individually for each employee.
- Integrate real SMS and email services.
- Add automated unit tests for salary calculation, validation and events.
- Extend the console application into an ASP.NET Core web application.

## Learning Outcomes

This project demonstrates how C# abstraction, inheritance, encapsulation, runtime polymorphism, delegates, events and business-rule validation can be combined to implement a structured payroll workflow.

## Author

**Mahesh Darekar**

C-DAC PGCP-AC practical project | C# and .NET
