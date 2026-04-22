using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS4P2 {
    class Student : People {
        private int _course, _groupNumber;

        public Student(string name, int age, int course, int groupNumber) : base(name, age) {
            _course = course;
            _groupNumber = groupNumber;
        }

        public override string Info() {
            return $"Имя: {_name}, возраст: {_age}, курс: {_course}, номер группы: {_groupNumber}";
        }
    }
}
