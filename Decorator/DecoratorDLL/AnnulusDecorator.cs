using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorDLL
{
    public class AnnulusDecorator : MushroomBaseDecorator
    {
        public AnnulusDecorator(IMushroom burger) : base(burger)
        {
        }
        public override string GetDescription()
        {
            return base.GetDescription() + " with annulus";
        }
    }
}
