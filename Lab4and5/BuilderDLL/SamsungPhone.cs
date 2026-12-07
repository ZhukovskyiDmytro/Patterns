using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuilderDLL
{
    public class SamsungPhone : IMobilePhone
    {
        public string ScreenProtection { get; set; }
        public bool PhoneCase { get; set; }
        public int StorageGB { get; set; }
        public int BatteryCapacity { get; set; }
        public float Diagonal { get; set; }
        public string Brand { get => "Samsung"; }

        public IMobilePhone clone()
        {
            IMobilePhone clone = new SamsungPhone();
            clone.ScreenProtection = this.ScreenProtection;
            clone.PhoneCase = this.PhoneCase;
            clone.StorageGB = this.StorageGB;
            clone.BatteryCapacity = this.BatteryCapacity;
            clone.Diagonal = this.Diagonal;
            return clone;
        }

        public string GetInfo()
        {
            return $"Brand: {Brand}\nScreen Protection: {ScreenProtection}\nPhone Case: {PhoneCase}\nStorage: {StorageGB}GB\nBattery Capacity: {BatteryCapacity}mAh\nDiagonal: {Diagonal}";
        }
    }
}
