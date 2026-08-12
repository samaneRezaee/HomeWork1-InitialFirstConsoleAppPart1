using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace homework1.task1
{
    public class DefineVariable
    {
        private int _age = 25;
        private const string wellcomMessage= "Wellcom to C#";

        public DefineVariable() { }
        public int Age { get { return _age; } }
        public string WellcomMessage { get { return wellcomMessage; } }


    }
}
