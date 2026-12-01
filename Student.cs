using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Buoi2
{
    internal class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public int Id { get; set; }
        public Student(int id, string name, int age)
        {
            Id = id;
            Name = name;
            Age = age;
        }
        public Student()
        {
        }

        public override string ToString()
        {
            return $"ID: {Id} - Name: {Name} - Age: {Age}";
        }
    };
  

}
