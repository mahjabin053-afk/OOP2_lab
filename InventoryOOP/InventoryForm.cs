using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace InventoryOOP
{
    public partial class InventoryForm : Form
    {
        private Inventory inventory = new Inventory();

        public InventoryForm()
        {
            InitializeComponent();
        }

        private void InventoryForm_Load(object sender, EventArgs e)
        {
            // Load the products from the InventoryDB database
            try
            {
                inventory.Load();
            }
            catch (Exception)
            {
                // No database available: keep the app usable with sample data
                inventory.LoadSampleData();
                MessageBox.Show("The database could not be reached (SQL Server LocalDB may not be installed).\n" +
                                "The app will run with sample data, and your changes will not be saved.",
                                "Running without database", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


            productBindingSource.DataSource = inventory.Items;   // grid -> BindingSource -> list
            dgvProducts.DataSource = productBindingSource;
            dgvProducts.Columns["StockValue"].HeaderText = "Stock value";
            dgvProducts.Columns["FinalPrice"].HeaderText = "Final price";
            dgvProducts.Columns["Note"].FillWeight = 220;
            dgvProducts.Columns["Name"].FillWeight = 140;
            dgvProducts.Columns["Price"].DefaultCellStyle.Format = "N2";
            dgvProducts.Columns["FinalPrice"].DefaultCellStyle.Format = "N2";
            dgvProducts.Columns["StockValue"].DefaultCellStyle.Format = "N2";
            UpdateTotal();
        }


        // ---------- helpers ----------

        // Show the total stock value (Inventory does the calculation)
        private void UpdateTotal()
        {
            lblTotal.Text = "Total stock value: Tk " + inventory.TotalValue.ToString("N2");
        }

        private void ClearForm()
        {
            txtId.Clear();
            txtId.ReadOnly = false;            // allow a new ID again
            txtName.Clear();
            nudPrice.Value = 0;
            nudQty.Value = 0;
            rdoGeneral.Checked = true;
            dtpExpiry.Value = DateTime.Today;
            dgvProducts.ClearSelection();
            txtId.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // The expiry date is only used for perishable products
        private void rdoType_CheckedChanged(object sender, EventArgs e)
        {
            dtpExpiry.Enabled = rdoPerishable.Checked;
        }


        // ---------- Create, Update, Delete ----------

        // Build the right kind of object from the inputs (polymorphism: both are Products)
        private Product ReadProduct()
        {
            if (rdoPerishable.Checked)
                return new PerishableProduct(txtId.Text, txtName.Text, nudPrice.Value, (int)nudQty.Value,
        dtpExpiry.Value);
            return new GeneralProduct(txtId.Text, txtName.Text, nudPrice.Value, (int)nudQty.Value);
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                inventory.Add(ReadProduct());
                UpdateTotal();
                ClearForm();
            }
            catch (ArgumentException ex)          // bad value (thrown by a property setter)
            {
                MessageBox.Show(ex.Message, "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)  // duplicate ID (thrown by Inventory.Add)
            {
                MessageBox.Show(ex.Message, "Cannot add", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)               // database problem
            {
                MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                inventory.Update(ReadProduct());
                UpdateTotal();
                ClearForm();
            }
            catch (Exception ex)   // ArgumentException or InvalidOperationException
            {
                MessageBox.Show(ex.Message, "Cannot update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtId.Text.Trim() == "") return;
            if (MessageBox.Show("Delete product " + txtId.Text + "?", "Confirm", MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                inventory.Remove(txtId.Text);
                UpdateTotal();
                ClearForm();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Cannot delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // ---------- Read: selecting a row and searching ----------

        // Clicking a row: DataBoundItem is the Product OBJECT behind that row
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Product p = (Product)dgvProducts.Rows[e.RowIndex].DataBoundItem;


            txtId.Text = p.Id;
            txtId.ReadOnly = true;                       // the ID is the key - do not change it
            txtName.Text = p.Name;
            nudPrice.Value = p.Price;
            nudQty.Value = p.Quantity;


            PerishableProduct perishable = p as PerishableProduct;   // 'as' gives null if p is not perishable
            if (perishable != null)
            {
                rdoPerishable.Checked = true;
                dtpExpiry.Value = perishable.ExpiryDate;
            }
            else
            {
                rdoGeneral.Checked = true;
            }
        }


        // Search with LINQ: show only matching products (the original list is not changed)
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string key = txtSearch.Text.Trim().ToLower();
            if (key == "")
                productBindingSource.DataSource = inventory.Items;
            else
                productBindingSource.DataSource = new BindingList<Product>(
                    inventory.Items.Where(p => p.Name.ToLower().Contains(key) ||
        p.Id.ToLower().Contains(key)).ToList());
        }
    }
}
