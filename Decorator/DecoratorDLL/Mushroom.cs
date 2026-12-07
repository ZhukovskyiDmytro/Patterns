using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorDLL
{
    public class Mushroom : IMushroom
    {
        public string GetDescription()
        {
            return "Mushroom";
        }
    }
}
