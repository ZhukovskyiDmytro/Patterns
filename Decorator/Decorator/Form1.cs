using DecoratorDLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Decorator
{
    public partial class Form1 : Form
    {
        IMushroom mushroom;
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            mushroom = new Mushroom();

            if(chbAnnulus.Checked)
            {
                mushroom = new AnnulusDecorator(mushroom);
            }
            if(chbPoison.Checked)
            {
                mushroom = new PoisonDecorator(mushroom);
            }

            lbDescription.Text = "Description: " + mushroom.GetDescription();

            chbAnnulus.Checked = false;
            chbPoison.Checked = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lbDescription.Text = "Description";
        }
    }
}
