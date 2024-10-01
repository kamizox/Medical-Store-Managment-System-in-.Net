using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Medical_Store
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Continue_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Dashboard ds = new Dashboard("Guest");
            ds.Show();
            this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (textUserName.Text == "admin" && textPassword.Text == "admin")
            {
                new Dashboard().Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("You Entered Wrong Username and Password! ");
                textPassword.Clear();
                textUserName.Clear();
            }
        }
    }
}
