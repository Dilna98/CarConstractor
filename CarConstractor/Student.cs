using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CarConstractor
{
    public class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Student(string name, int age)
        {
            Name = name;
            Age = age;

        }
        public string Displayresult()
        {
            return $"Name: {Name}, Age: {Age}";
        }
    }
}