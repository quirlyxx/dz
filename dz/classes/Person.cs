using System;
using System.Collections.Generic;
using System.Text;

namespace dz.classes
{
    internal class Person
    {
        protected string Name;
        protected int Age;
        protected string PhoneNum;

        public Person(string name, int age, string phoneNum)
        {
            Name = name;
            Age = age;
            PhoneNum = phoneNum;
        }

        public virtual void ShowInfo()
        {
            MessageBox.Show($"Name: {Name}\nAge: {Age}\nPhone Number: {PhoneNum}", "Person Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
