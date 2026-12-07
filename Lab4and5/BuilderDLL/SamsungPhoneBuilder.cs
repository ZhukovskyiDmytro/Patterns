using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuilderDLL
{
    public class SamsungPhoneBuilder : IMobilePhoneBuilder
    {
        IMobilePhone phone;
        public SamsungPhoneBuilder()
        {
            phone = new SamsungPhone();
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

        public IMobilePhone GetPhone()
        {
            return phone;
        }

        public void GetPhoneCase()
        {
            phone.PhoneCase = true;
        }
    }
}
