using ProxyDLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proxy
{
    public partial class Form2 : Form
    {
        AuthorizationProxy proxy;

        public Form2()
        {
            InitializeComponent();
            proxy = new AuthorizationProxy(new ProxyDLL.Authorization());
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtPassword.Text) || string.IsNullOrEmpty(txtUsername.Text))
            {
                MessageBox.Show("Type username and password first!");
                return;
            }

            if(!proxy.RequestAccess(txtUsername.Text))
            {
                MessageBox.Show("Invalid username.");
                return;
            }

            if (!proxy.CheckAccess(txtPassword.Text))
            {
                MessageBox.Show("Invalid password.");
                return;
            }

            DialogResult = DialogResult.OK;
        }
    }
}
