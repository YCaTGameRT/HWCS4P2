using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS4P2 {
    class People {
        protected string _name;
        protected int _age;

        public People(string name, int age) {
            _name = name;
            _age = age;
        }

        public virtual string Info() {
            return $"Имя: {_name}, возраст: {_age}";
        }
    }
}
