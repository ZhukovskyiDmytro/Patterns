using System.Drawing;

namespace FlyweightPatternDLL
{
    public class MushroomParam
    {
        Bitmap sprout = null;
        protected Bitmap matured = null;
        Bitmap withered = null;

        int[] livingTime = new int[3] { 5, 10, 15 };
        
        public int[] LivingTime { get { return livingTime; } }

        public Bitmap Sprout { get { return sprout; } }
        public Bitmap Matured { get { return matured; } }
        public Bitmap Withered { get { return withered; } }

        public MushroomParam()
        {
            sprout = new Bitmap("Sprout.png");
            withered = new Bitmap("Withered.png");
        }

    }
}