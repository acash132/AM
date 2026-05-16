using PublicData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PublicAccess
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();
            Console.WriteLine("Accessing public members of Student class:");
            Console.WriteLine($"ID: {student.id}");
            Console.WriteLine($"Name: {student.name}");
            Console.WriteLine($"Age: {student.age}"); 
            student.DisplayInfo();
        }
    }
}
