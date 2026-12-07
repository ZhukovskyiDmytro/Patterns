using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuilderDLL
{
    public class IPhoneBuilder : IMobilePhoneBuilder
    {
        IMobilePhone phone;
        public IPhoneBuilder()
        {
            phone = new IPhone();
        }
        public void ApplyProtection(string protection)
        {
            phone.ScreenProtection = protection;
        }

        public void ChangeBatteryCapacity(int capacity)
        {
            phone.BatteryCapacity = capacity;
        }

        public void ChangeDiagonal(float diagonal)
        {
            phone.Diagonal = diagonal;
        }

        public void ChangeStorage(int storage)
        {
            phone.StorageGB = storage;
        }
        public void GetPhoneCase()
        {
            phone.PhoneCase = true;
        }

        public IMobilePhone GetPhone()
        {
            return phone;
        }
    }
}
