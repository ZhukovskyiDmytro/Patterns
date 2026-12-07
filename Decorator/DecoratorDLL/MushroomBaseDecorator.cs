using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorDLL
{
    public class MushroomBaseDecorator : IMushroom
    {
        private IMushroom _burger;

        public MushroomBaseDecorator(IMushroom burger)
        {
            _burger = burger;
        }

        public virtual string GetDescription()
        {
            return _burger.GetDescription();
        }
    }
}
