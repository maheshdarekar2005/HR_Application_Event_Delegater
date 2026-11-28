using System;

class EntryPoint
{
    private static void Main(String[] args)
    {
        Employee[] emp = new Employee[3];
        Message m = new Message();
        emp[0] = new PermanentEmp("Mahesh Darekar",12000);
        emp[1] = new TempEmp("Tejas Paigude",10000);
        emp[2] = new PermanentEmp("Shreyas Patil",15000);

        for(int i = 0; i < 3; i++)
        {
            emp[i].SalaryMessage += m.SMS;
            emp[i].SalaryMessage += m.Email;
        }

        foreach(Employee e in emp)
        {
            e.paySalary();
            // Console.WriteLine(e);
        }
    }
}