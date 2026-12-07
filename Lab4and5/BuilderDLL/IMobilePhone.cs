using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuilderDLL
{
    public interface IMobilePhone
    {
        string ScreenProtection { get; set; }
        bool PhoneCase { get; set; }
        int StorageGB { get; set; }
        int BatteryCapacity { get; set; }
        float Diagonal { get; set; }
        string Brand { get; }

        string GetInfo();
        IMobilePhone clone();
    }
}
