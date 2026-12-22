using System;

namespace homework2
{
    public class Student
    {
       
        private string name;
        private int age;

       
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Age
        {
            get { return age; }
            set { age = value; }
        }

       
        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        
        public void Introduce()
        {
            Console.WriteLine($"Hello, my name is {Name} and I am {Age} years old");
        }

        // متد اجرای تسک برای فراخوانی از Program.cs
        public static void Run()
        {
            Student student = new Student("hadi", 34);
            student.Introduce();
        }
    }
}
