using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuilderDLL
{
    public interface IMobilePhoneBuilder
    {
        void ApplyProtection(string protection);
        void GetPhoneCase();
        void ChangeStorage(int storage);
        void ChangeBatteryCapacity(int capacity);
        void ChangeDiagonal(float diagonal);
        IMobilePhone GetPhone();
    }
}
