using System;
using System.Collections.Generic;
using System.Text;

namespace dz.classes
{
    internal class Student : Person
    {
        private string Specialization;
        private string University;

        public Student(string name, int age, string phoneNum, string specialization, string university)
            : base(name, age, phoneNum)
        {
            Specialization = specialization;
            University = university;
        }

        public override void ShowInfo()
        {
            base.ShowInfo();

            MessageBox.Show($"Specialization: {Specialization}\nUniversity: {University}", "Student Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
