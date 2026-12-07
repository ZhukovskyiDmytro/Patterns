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
    public partial class Form2 : Form
    {
        public IMobilePhone phone;
        IMobilePhoneBuilder phoneBuilder;

        public Form2()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if(radioButton1.Checked)
            {
                phoneBuilder = new SamsungPhoneBuilder();
            }
            else if (radioButton2.Checked)
            {
                phoneBuilder = new IPhoneBuilder();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(checkBox1.Checked)
            {
                phoneBuilder.GetPhoneCase();
            }

            phoneBuilder.ApplyProtection(cbProtection.Text);
            phoneBuilder.ChangeBatteryCapacity(int.Parse(cbBatteryCapacity.Text));
            phoneBuilder.ChangeStorage(int.Parse(cbStorage.Text));
            phoneBuilder.ChangeDiagonal(float.Parse(cbDiagonal.Text));

            phone = phoneBuilder.GetPhone();
            DialogResult = DialogResult.OK;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            cbBatteryCapacity.SelectedIndex = 0;
            cbDiagonal.SelectedIndex = 0;
            cbProtection.SelectedIndex = 0;
            cbStorage.SelectedIndex = 0;
            radioButton1.Checked = true;
        }
    }
}
