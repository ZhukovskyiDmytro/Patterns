using BuilderDLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab4and5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCreatePhone_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();

            if(form2.ShowDialog() == DialogResult.OK)
            {
                IMobilePhone phone = form2.phone.clone();
                label2.Text = phone.GetInfo();
                panel1.Visible = true;
            }
        }
    }
}
