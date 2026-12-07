using System.Drawing;

namespace FlyweightPatternDLL.MushroomParams
{
    public class ShiitakeParam : MushroomParam
    {
        public ShiitakeParam()
        {
            matured = new Bitmap("Shiitake.jpg");
        }
    }
}
