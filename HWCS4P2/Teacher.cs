using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS4P2 {
    class Teacher : People {
        private int _experience, _skillLevel;

        public Teacher(string name, int age, int experience, int skillLevel) : base(name, age) {
            _experience = experience;
            _skillLevel = skillLevel;
        }

        public override string Info() {
            return $"Имя: {_name}, возраст: {_age}, стаж: {_experience}, уровень квалиффикации: {_skillLevel}-й";
        }
        public double Wages() {
            double MW;
            Console.Write("Введите МРОТ\n>>: ");
            MW = Convert.ToDouble(Console.ReadLine());
            return MW + _experience * 500 + _skillLevel * 900;
        }
    }
}
