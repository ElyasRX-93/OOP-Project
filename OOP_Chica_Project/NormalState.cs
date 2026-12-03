using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Chica_Project
{
        public sealed class NormalState : IState
        {
            private NormalState() { }

            public static NormalState Instance { get; } = new NormalState();
        }
}
