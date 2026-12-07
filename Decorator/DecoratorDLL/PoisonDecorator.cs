using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorDLL
{
    public class PoisonDecorator : MushroomBaseDecorator
    {
        public PoisonDecorator(IMushroom burger) : base(burger)
        {
        }

        public override string GetDescription()
        {
            return "Poisonous " + base.GetDescription();
        }
    }
}
