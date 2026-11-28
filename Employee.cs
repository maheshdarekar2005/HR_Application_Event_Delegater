/*
    Create abstract class Employee having member id, name, salary, netsalary
    It has method givebasic_salary which will set netsalary after deduction 10%TDS
    it has abstract method givebonus
    Id should be autoincrement and should be readonly property
    Write getter setter for name and salary
    Salary can be set only by child class
    Create two child class permanentEmp and tempEmp
    permanentEmp get bonus of 10%[ declare this as static veriable ]
    const maxsalay=150000.
    Ensure that you are not paying more then 150000 to any employee
    Bonus for tempEmp is 5% sal
    When you load application it should print name of company
    When you give salary it should give SMS and Email to the employee.
    Crate Array of Employee and store all child class object.
*/
using System;
public delegate void MyDelegate(String? Name,double Salary);
public abstract class Employee
{
    public event MyDelegate? SalaryMessage;
    readonly int id;
    static int getCount;
    String? name;
    double salary;
    double netSalary;
    const double tds = 0.1;
    public Employee(String? name,double salary)
    {
        Name = name;
        Salary = salary;
        this.id = ++getCount;
    }
    static Employee()
    {
        Console.WriteLine("Laxmi ChitFunds Private Limited");
        Console.WriteLine("Ikkis Din Main Paisa Double");
    }
    public int Id
    {
        get
        {
            return id;
        }
    }
    public String? Name
    {
        get
        {
            return name;
        }
        set
        {
            name = value;
        }
    }
    public double Salary
    {
        get
        {
            return salary;
        }
        protected set
        {
            salary = value;
        }
    }
    public double NetSalary
    {
        get
        {
            return netSalary;
        }
        protected set
        {
            netSalary = value;
        }
    }
    public void givebasic_salary()
    {
        NetSalary = Salary-Salary*tds;
    }
    private void giveNotifaction(String? Name,double NetSalary)
    {
        if(SalaryMessage != null)
        {
            SalaryMessage(Name,NetSalary);
        }
    }
    public void paySalary()
    {
        givebasic_salary();
        giveBonus();
        giveNotifaction(Name,NetSalary);
    }
    public abstract void giveBonus();
}