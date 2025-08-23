using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvMedicines;
        private Button btnAddMedicine;
        private Button btnSearch;
        private Button btnUpdateStock;
        private Button btnRecordSale;
        private Button btnViewAll;
        private TextBox txtName;
        private TextBox txtCategory;
        private TextBox txtPrice;
        private TextBox txtQuantity;
        private TextBox txtSearch;
        private Label lblName;
        private Label lblCategory;
        private Label lblPrice;
        private Label lblQuantity;
        private Label lblSearch;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            dgvMedicines = new DataGridView();
            btnAddMedicine = new Button();
            btnSearch = new Button();
            btnUpdateStock = new Button();
            btnRecordSale = new Button();
            btnViewAll = new Button();
            txtName = new TextBox();
            txtCategory = new TextBox();
            txtPrice = new TextBox();
            txtQuantity = new TextBox();
            txtSearch = new TextBox();
            lblName = new Label();
            lblCategory = new Label();
            lblPrice = new Label();
            lblQuantity = new Label();
            lblSearch = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMedicines).BeginInit();
            SuspendLayout();
            // 
            // dgvMedicines
            // 
            dgvMedicines.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvMedicines.BackgroundColor = SystemColors.ActiveCaption;
            dgvMedicines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.InactiveBorder;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvMedicines.DefaultCellStyle = dataGridViewCellStyle1;
            dgvMedicines.Location = new Point(20, 180);
            dgvMedicines.Name = "dgvMedicines";
            dgvMedicines.Size = new Size(622, 250);
            dgvMedicines.TabIndex = 0;
            // 
            // btnAddMedicine
            // 
            btnAddMedicine.BackColor = SystemColors.ButtonFace;
            btnAddMedicine.Location = new Point(20, 140);
            btnAddMedicine.Name = "btnAddMedicine";
            btnAddMedicine.Size = new Size(100, 30);
            btnAddMedicine.TabIndex = 1;
            btnAddMedicine.Text = "Add Medicine";
            btnAddMedicine.UseVisualStyleBackColor = false;
            btnAddMedicine.Click += btnAddMedicine_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.ActiveCaption;
            btnSearch.ForeColor = Color.PapayaWhip;
            btnSearch.Location = new Point(520, 30);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 25);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnUpdateStock
            // 
            btnUpdateStock.BackColor = SystemColors.ButtonFace;
            btnUpdateStock.Location = new Point(185, 140);
            btnUpdateStock.Name = "btnUpdateStock";
            btnUpdateStock.Size = new Size(100, 30);
            btnUpdateStock.TabIndex = 3;
            btnUpdateStock.Text = "Update Stock";
            btnUpdateStock.UseVisualStyleBackColor = false;
            btnUpdateStock.Click += btnUpdateStock_Click;
            // 
            // btnRecordSale
            // 
            btnRecordSale.BackColor = SystemColors.ButtonFace;
            btnRecordSale.Location = new Point(359, 140);
            btnRecordSale.Name = "btnRecordSale";
            btnRecordSale.Size = new Size(100, 30);
            btnRecordSale.TabIndex = 4;
            btnRecordSale.Text = "Record Sale";
            btnRecordSale.UseVisualStyleBackColor = false;
            btnRecordSale.Click += btnRecordSale_Click;
            // 
            // btnViewAll
            // 
            btnViewAll.BackColor = SystemColors.ButtonFace;
            btnViewAll.Location = new Point(520, 140);
            btnViewAll.Name = "btnViewAll";
            btnViewAll.Size = new Size(100, 30);
            btnViewAll.TabIndex = 5;
            btnViewAll.Text = "View All";
            btnViewAll.UseVisualStyleBackColor = false;
            btnViewAll.Click += btnViewAll_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(80, 20);
            txtName.Name = "txtName";
            txtName.Size = new Size(120, 23);
            txtName.TabIndex = 6;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(80, 50);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(120, 23);
            txtCategory.TabIndex = 7;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(80, 80);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(120, 23);
            txtPrice.TabIndex = 8;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(80, 110);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(120, 23);
            txtQuantity.TabIndex = 9;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(380, 30);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(120, 23);
            txtSearch.TabIndex = 10;
            // 
            // lblName
            // 
            lblName.Location = new Point(20, 20);
            lblName.Name = "lblName";
            lblName.Size = new Size(54, 23);
            lblName.TabIndex = 11;
            lblName.Text = "Name:";
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCategory
            // 
            lblCategory.Location = new Point(20, 50);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(62, 23);
            lblCategory.TabIndex = 12;
            lblCategory.Text = "Category:";
            lblCategory.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPrice
            // 
            lblPrice.Location = new Point(20, 80);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(38, 23);
            lblPrice.TabIndex = 13;
            lblPrice.Text = "Price:";
            lblPrice.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblQuantity
            // 
            lblQuantity.Location = new Point(20, 110);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(62, 23);
            lblQuantity.TabIndex = 14;
            lblQuantity.Text = "Quantity:";
            lblQuantity.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSearch
            // 
            lblSearch.Location = new Point(274, 35);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(100, 23);
            lblSearch.TabIndex = 15;
            lblSearch.Text = "Search Medicine:";
            // 
            // MainForm
            // 
            ClientSize = new Size(666, 458);
            Controls.Add(dgvMedicines);
            Controls.Add(btnAddMedicine);
            Controls.Add(btnSearch);
            Controls.Add(btnUpdateStock);
            Controls.Add(btnRecordSale);
            Controls.Add(btnViewAll);
            Controls.Add(txtName);
            Controls.Add(txtCategory);
            Controls.Add(txtPrice);
            Controls.Add(txtQuantity);
            Controls.Add(txtSearch);
            Controls.Add(lblName);
            Controls.Add(lblCategory);
            Controls.Add(lblPrice);
            Controls.Add(lblQuantity);
            Controls.Add(lblSearch);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "MainForm";
            Text = "St. Augustine Pharm. Ltd.";
            ((System.ComponentModel.ISupportInitialize)dgvMedicines).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}