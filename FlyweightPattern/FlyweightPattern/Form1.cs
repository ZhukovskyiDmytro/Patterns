using FlyweightPatternDLL;
using FlyweightPatternDLL.MushroomParams;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FlyweightPattern
{
    public partial class Form1 : Form
    {
        List<Mushroom> mushrooms = new List<Mushroom>();
        ShiitakeParam shiitakeParam = new ShiitakeParam();
        FlyAgaricParam flyAgaricParam = new FlyAgaricParam();
        ChanterellesParam chanterellesParam = new ChanterellesParam();
        Graphics g;

        public Form1()
        {
            InitializeComponent();
            g = pbxForest.CreateGraphics();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            if(mushrooms.Count == 0)
            {
                return;
            }

            g.Clear(Color.MediumSeaGreen);

            foreach (var mushroom in mushrooms)
            {
                mushroom.Live(g);
            }
        }

        private void pbxField_MouseUp(object sender, MouseEventArgs e)
        {
            if(rbtnShiitake.Checked)
            {
                mushrooms.Add(new Mushroom(shiitakeParam, e.Location));
            }
            else if (rbtnFlyAgaric.Checked)
            {
                mushrooms.Add(new Mushroom(flyAgaricParam, e.Location));
            }
            else if (rbtnChanterelles.Checked)
            {
                mushrooms.Add(new Mushroom(chanterellesParam, e.Location));
            }
        }
    }
}
