using System.Drawing;

namespace FlyweightPatternDLL.MushroomParams
{
    public class FlyAgaricParam : MushroomParam
    {
        public FlyAgaricParam()
        {
            matured = new Bitmap("FlyAgaric.jpg");
        }
    }
}
