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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }
        public Dashboard(String user)
        {
            InitializeComponent();
            if(user == "Guest")
            {
                btnAddMedicine.Hide();
                btnRemoveMedicine.Hide();
                btnUpdateMedicine.Hide();
            }
            else if (user == "admin")
            {
                btnAddMedicine.Show();
                btnUpdateMedicine.Show();
                btnUpdateMedicine.Show();
            }
        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogOut_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 fm = new Form1 ();
            this.Hide();
        }

        private void btnAddMedicine_Click(object sender, EventArgs e)
        {
            uC_Additems1.Visible= true;
            uC_Additems1.BringToFront();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            uC_Additems1.Visible = false;
            uC_PlaceMedicineOrder1.Visible = false;
            uC_UpdateItems1.Visible = false;
            uC_RemoveItem1.Visible = false;
        }

        private void btnPlaceMedicineOrder_Click(object sender, EventArgs e)
        {
            uC_Welcome1.SendToBack();
            guna2Transition1.ShowSync(uC_PlaceMedicineOrder1);
            uC_PlaceMedicineOrder1.Visible = true;
            uC_PlaceMedicineOrder1.BringToFront();

        }

        private void uC_PlaceMedicineOrder1_Load(object sender, EventArgs e)
        {

        }

        private void btnUpdateMedicine_Click(object sender, EventArgs e)
        {
            uC_UpdateItems1.Visible = true;
            uC_UpdateItems1.BringToFront();
        }

        private void btnRemoveMedicine_Click(object sender, EventArgs e)
        {
            uC_RemoveItem1.Visible = true;
            uC_RemoveItem1.BringToFront();
        }
    }
}
