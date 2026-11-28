using System;

class Message
{
    public void SMS(String? name,double salary)
    {
        Console.WriteLine("SMS Generated...");
        Console.WriteLine($"Salary {salary} has given to the Employee {name}");
        Console.WriteLine("--------------------------------------------------------------------------------------------------------");
    }
    public void Email(String? name,double salary)
    {
        Console.WriteLine("Email Generated...");
        Console.WriteLine($"Salary {salary} has given to the Employee {name}");
        Console.WriteLine("--------------------------------------------------------------------------------------------------------");
    }
}