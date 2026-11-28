using System;

class PermanentEmp : Employee
{
    public PermanentEmp(String name,double salary):base(name,salary)
    {
        
    }
    static double bonus = 0.1;
    protected const double maxSalary = 150000;
    public override void giveBonus()
    {
        double sal = NetSalary + Salary*bonus;
        if(sal> maxSalary)
        {
            throw new Exception("Salary Cannot be more than 150000");
        }
        NetSalary = sal;
    }
}