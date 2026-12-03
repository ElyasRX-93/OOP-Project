using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Chica_Project
{
    public class SuperState :IState
    {
        private SuperState() { }

        public static SuperState Instace { get; } = new SuperState;
    }
}
