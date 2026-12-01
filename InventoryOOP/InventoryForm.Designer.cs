namespace InventoryOOP
{
    partial class InventoryForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpProduct = new System.Windows.Forms.GroupBox();
            this.lblIdCap = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblNameCap = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblPriceCap = new System.Windows.Forms.Label();
            this.nudPrice = new System.Windows.Forms.NumericUpDown();
            this.lblQtyCap = new System.Windows.Forms.Label();
            this.nudQty = new System.Windows.Forms.NumericUpDown();
            this.lblTypeCap = new System.Windows.Forms.Label();
            this.rdoGeneral = new System.Windows.Forms.RadioButton();
            this.rdoPerishable = new System.Windows.Forms.RadioButton();
            this.lblExpiryCap = new System.Windows.Forms.Label();
            this.dtpExpiry = new System.Windows.Forms.DateTimePicker();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblSearchCap = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            this.productBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.grpProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productBindingSource)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTitle.Location = new System.Drawing.Point(15, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(185, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Inventory Manager";
            //
            // grpProduct
            //
            this.grpProduct.Controls.Add(this.btnClear);
            this.grpProduct.Controls.Add(this.btnDelete);
            this.grpProduct.Controls.Add(this.btnUpdate);
            this.grpProduct.Controls.Add(this.btnAdd);
            this.grpProduct.Controls.Add(this.dtpExpiry);
            this.grpProduct.Controls.Add(this.lblExpiryCap);
            this.grpProduct.Controls.Add(this.rdoPerishable);
            this.grpProduct.Controls.Add(this.rdoGeneral);
            this.grpProduct.Controls.Add(this.lblTypeCap);
            this.grpProduct.Controls.Add(this.nudQty);
            this.grpProduct.Controls.Add(this.lblQtyCap);
            this.grpProduct.Controls.Add(this.nudPrice);
            this.grpProduct.Controls.Add(this.lblPriceCap);
            this.grpProduct.Controls.Add(this.txtName);
            this.grpProduct.Controls.Add(this.lblNameCap);
            this.grpProduct.Controls.Add(this.txtId);
            this.grpProduct.Controls.Add(this.lblIdCap);
            this.grpProduct.Location = new System.Drawing.Point(15, 50);
            this.grpProduct.Name = "grpProduct";
            this.grpProduct.Size = new System.Drawing.Size(300, 345);
            this.grpProduct.TabIndex = 1;
            this.grpProduct.TabStop = false;
            this.grpProduct.Text = "Product";
            //
            // lblIdCap
            //
            this.lblIdCap.AutoSize = true;
            this.lblIdCap.Location = new System.Drawing.Point(15, 33);
            this.lblIdCap.Name = "lblIdCap";
            this.lblIdCap.Size = new System.Drawing.Size(65, 15);
            this.lblIdCap.TabIndex = 0;
            this.lblIdCap.Text = "Product ID";
            //
            // txtId
            //
            this.txtId.Location = new System.Drawing.Point(110, 30);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(170, 23);
            this.txtId.TabIndex = 1;
            //
            // lblNameCap
            //
            this.lblNameCap.AutoSize = true;
            this.lblNameCap.Location = new System.Drawing.Point(15, 68);
            this.lblNameCap.Name = "lblNameCap";
            this.lblNameCap.Size = new System.Drawing.Size(39, 15);
            this.lblNameCap.TabIndex = 2;
            this.lblNameCap.Text = "Name";
            //
            // txtName
            //
            this.txtName.Location = new System.Drawing.Point(110, 65);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(170, 23);
            this.txtName.TabIndex = 3;
            //
            // lblPriceCap
            //
            this.lblPriceCap.AutoSize = true;
            this.lblPriceCap.Location = new System.Drawing.Point(15, 103);
            this.lblPriceCap.Name = "lblPriceCap";
            this.lblPriceCap.Size = new System.Drawing.Size(55, 15);
            this.lblPriceCap.TabIndex = 4;
            this.lblPriceCap.Text = "Price (Tk)";
            //
            // nudPrice
            //
            this.nudPrice.DecimalPlaces = 2;
            this.nudPrice.Location = new System.Drawing.Point(110, 100);
            this.nudPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudPrice.Name = "nudPrice";
            this.nudPrice.Size = new System.Drawing.Size(170, 23);
            this.nudPrice.TabIndex = 5;
            //
            // lblQtyCap
            //
            this.lblQtyCap.AutoSize = true;
            this.lblQtyCap.Location = new System.Drawing.Point(15, 138);
            this.lblQtyCap.Name = "lblQtyCap";
            this.lblQtyCap.Size = new System.Drawing.Size(51, 15);
            this.lblQtyCap.TabIndex = 6;
            this.lblQtyCap.Text = "Quantity";
            //
            // nudQty
            //
            this.nudQty.Location = new System.Drawing.Point(110, 135);
            this.nudQty.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudQty.Name = "nudQty";
            this.nudQty.Size = new System.Drawing.Size(170, 23);
            this.nudQty.TabIndex = 7;
            //
            // lblTypeCap
            //
            this.lblTypeCap.AutoSize = true;
            this.lblTypeCap.Location = new System.Drawing.Point(15, 175);
            this.lblTypeCap.Name = "lblTypeCap";
            this.lblTypeCap.Size = new System.Drawing.Size(32, 15);
            this.lblTypeCap.TabIndex = 8;
            this.lblTypeCap.Text = "Type";
            //
            // rdoGeneral
            //
            this.rdoGeneral.AutoSize = true;
            this.rdoGeneral.Checked = true;
            this.rdoGeneral.Location = new System.Drawing.Point(110, 173);
            this.rdoGeneral.Name = "rdoGeneral";
            this.rdoGeneral.Size = new System.Drawing.Size(64, 19);
            this.rdoGeneral.TabIndex = 9;
            this.rdoGeneral.TabStop = true;
            this.rdoGeneral.Text = "General";
            this.rdoGeneral.UseVisualStyleBackColor = true;
            this.rdoGeneral.CheckedChanged += new System.EventHandler(this.rdoType_CheckedChanged);
            //
            // rdoPerishable
            //
            this.rdoPerishable.AutoSize = true;
            this.rdoPerishable.Location = new System.Drawing.Point(190, 173);
            this.rdoPerishable.Name = "rdoPerishable";
            this.rdoPerishable.Size = new System.Drawing.Size(80, 19);
            this.rdoPerishable.TabIndex = 10;
            this.rdoPerishable.Text = "Perishable";
            this.rdoPerishable.UseVisualStyleBackColor = true;
            this.rdoPerishable.CheckedChanged += new System.EventHandler(this.rdoType_CheckedChanged);
            //
            // lblExpiryCap
            //
            this.lblExpiryCap.AutoSize = true;
            this.lblExpiryCap.Location = new System.Drawing.Point(15, 210);
            this.lblExpiryCap.Name = "lblExpiryCap";
            this.lblExpiryCap.Size = new System.Drawing.Size(66, 15);
            this.lblExpiryCap.TabIndex = 11;
            this.lblExpiryCap.Text = "Expiry date";
            //
            // dtpExpiry
            //
            this.dtpExpiry.Enabled = false;
            this.dtpExpiry.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExpiry.Location = new System.Drawing.Point(110, 207);
            this.dtpExpiry.Name = "dtpExpiry";
            this.dtpExpiry.Size = new System.Drawing.Size(170, 23);
            this.dtpExpiry.TabIndex = 12;
            //
            // btnAdd
            //
            this.btnAdd.Location = new System.Drawing.Point(15, 260);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(130, 32);
            this.btnAdd.TabIndex = 13;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // btnUpdate
            //
            this.btnUpdate.Location = new System.Drawing.Point(155, 260);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(130, 32);
            this.btnUpdate.TabIndex = 14;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            //
            // btnDelete
            //
            this.btnDelete.Location = new System.Drawing.Point(15, 302);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(130, 32);
            this.btnDelete.TabIndex = 15;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnClear
            //
            this.btnClear.Location = new System.Drawing.Point(155, 302);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(130, 32);
            this.btnClear.TabIndex = 16;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // lblSearchCap
            //
            this.lblSearchCap.AutoSize = true;
            this.lblSearchCap.Location = new System.Drawing.Point(335, 58);
            this.lblSearchCap.Name = "lblSearchCap";
            this.lblSearchCap.Size = new System.Drawing.Size(42, 15);
            this.lblSearchCap.TabIndex = 2;
            this.lblSearchCap.Text = "Search";
            //
            // txtSearch
            //
            this.txtSearch.Location = new System.Drawing.Point(390, 55);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(230, 23);
            this.txtSearch.TabIndex = 3;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            //
            // dgvProducts
            //
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(335, 90);
            this.dgvProducts.MultiSelect = false;
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(560, 305);
            this.dgvProducts.TabIndex = 4;
            this.dgvProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellClick);
            //
            // lblTotal
            //
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTotal.Location = new System.Drawing.Point(335, 410);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(170, 15);
            this.lblTotal.TabIndex = 5;
            this.lblTotal.Text = "Total stock value: Tk 0.00";
            //
            // InventoryForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(910, 445);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearchCap);
            this.Controls.Add(this.grpProduct);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "InventoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inventory (in memory)";
            this.Load += new System.EventHandler(this.InventoryForm_Load);
            this.grpProduct.ResumeLayout(false);
            this.grpProduct.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpProduct;
        private System.Windows.Forms.Label lblIdCap;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblNameCap;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPriceCap;
        private System.Windows.Forms.NumericUpDown nudPrice;
        private System.Windows.Forms.Label lblQtyCap;
        private System.Windows.Forms.NumericUpDown nudQty;
        private System.Windows.Forms.Label lblTypeCap;
        private System.Windows.Forms.RadioButton rdoGeneral;
        private System.Windows.Forms.RadioButton rdoPerishable;
        private System.Windows.Forms.Label lblExpiryCap;
        private System.Windows.Forms.DateTimePicker dtpExpiry;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblSearchCap;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.BindingSource productBindingSource;
    }
}
