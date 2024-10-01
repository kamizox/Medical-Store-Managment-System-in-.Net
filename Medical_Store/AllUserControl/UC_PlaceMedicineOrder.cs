using DGVPrinterHelper;
using Medical_Store_System;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Medical_Store.AllUserControl
{
    public partial class UC_PlaceMedicineOrder : UserControl
    {
        function fn = new function();
        String query;

        public UC_PlaceMedicineOrder()
        {
            InitializeComponent();
            
        }

        private void label7_Click(object sender, EventArgs e)
        {
            // Your existing label click event code
        }

        private void ComboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            String category = ComboCategory.Text;
            query = "select name from item where category ='" + category + "'";
            ShowItemList(query);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            String category = ComboCategory.Text;
            query = "select name from item where category ='" + category + "' and name like '" + txtSearch.Text + "%'";
            ShowItemList(query);
        }

        private void ShowItemList(String query)
        {
            subcatagory.Items.Clear();
            DataSet ds = fn.GetData(query);

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                subcatagory.Items.Add(ds.Tables[0].Rows[i][0].ToString());
            }
        }
        public DataSet GetData(string query, SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-SNBALUD\\SQLEXPRESS;Initial Catalog=Medecine;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        return ds;
                    }
                }
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void subcatagory_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Clear the text fields
            txtQuantity.ResetText();
            txtTotal.Clear();

            // Get the selected item's text from the ListBox
            string text = subcatagory.GetItemText(subcatagory.SelectedItem);
            if (!string.IsNullOrEmpty(text))
            {
                // Update the item name text box
                txtItemName.Text = text;

                // Prepare the query using parameterized SQL
                string query = "SELECT price FROM item WHERE name = @itemName";

                // Assuming fn.GetData is a method that returns a DataSet, modify it to accept parameters
                SqlParameter[] parameters = new SqlParameter[]
                {
        new SqlParameter("@itemName", SqlDbType.VarChar) { Value = text }
                };

                DataSet ds = GetData(query, parameters);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    // Update the price text box with the retrieved price
                    txtPrice.Text = ds.Tables[0].Rows[0]["price"].ToString();
                }
                else
                {
                    // Handle case where no price is found
                    MessageBox.Show("Price not found for the selected item.");
                    txtPrice.Clear();
                }
            }
            else
            {
                // Handle case where no item is selected
                MessageBox.Show("Please select an item from the list.");
            }


        }

        private void txtQuantity_ValueChanged(object sender, EventArgs e)
        {
            Int64 quan = Int64.Parse(txtQuantity.Value.ToString());
            Int64 price = Int64.Parse(txtPrice.Text);
            txtTotal.Text  =( quan * price).ToString();
        }

        int amount;
        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                amount = int.Parse(guna2DataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString());
            }
            catch
            {

            }
        }
        

        private void btnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                guna2DataGridView1.Rows.RemoveAt(this.guna2DataGridView1.SelectedRows[0].Index);
            }
            catch
            {

            }
            total -= amount;
            labelTotalAmount.Text = "Rs. " + total;
        }
        protected int n, total = 0;

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DGVPrinter printer = new DGVPrinter();
            printer.Title = "Customer Bill";
            printer.SubTitle = string.Format("Date: {0}", DateTime.Now.Date);
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.Footer = "Tatal Paybale Amount : " + labelTotalAmount.Text;
            printer.FooterSpacing = 15;
            printer.PrintDataGridView(guna2DataGridView1);

            total = 0;
            guna2DataGridView1.Rows.Clear();
            labelTotalAmount.Text = "Rs. " + total;

        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if(txtTotal.Text != "0" && txtTotal.Text != "")
            {
                n = guna2DataGridView1.Rows.Add();
                guna2DataGridView1.Rows[n].Cells[0].Value = txtItemName.Text;
                guna2DataGridView1.Rows[n].Cells[1].Value = txtPrice.Text;
                guna2DataGridView1.Rows[n].Cells[2].Value = txtQuantity.Value;
                guna2DataGridView1.Rows[n].Cells[3].Value = txtTotal.Text;

                total += int.Parse(txtTotal.Text);
                /* Alternate of the above line code
                 * total = total+int.Parse(txtTotal.Text); */
                labelTotalAmount.Text = "Rs. " + total;
            }
            else
            {
                MessageBox.Show("Minimum Quantity need to be 1", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            

        }
    }
    }


