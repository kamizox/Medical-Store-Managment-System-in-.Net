using Medical_Store_System;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Medical_Store.AllUserControl
{
    public partial class UC_Additems : UserControl
    {
        function fn = new function();

        public UC_Additems()
        {
            InitializeComponent();
        }

        private void txtAddMedicine_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO item (name, category, price) VALUES (@name, @category, @price)";

            var parameters = new Dictionary<string, object>
            {
                { "@name", txtMedicineName.Text },
                { "@category", txtCategory.Text },
                { "@price", Convert.ToDecimal(txtPrice.Text) }
            };

            fn.SetData(query, parameters);

            // Clear the input fields
            clearAll();
        }

        public void clearAll()
        {
            txtCategory.SelectedIndex = -1;
            txtMedicineName.Clear();
            txtPrice.Clear();
        }

        private void UC_Additems_Leave(object sender, EventArgs e)
        {
            clearAll();
        }
    }
}
