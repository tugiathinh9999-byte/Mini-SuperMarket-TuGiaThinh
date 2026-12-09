namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtId = new TextBox();
            label3 = new Label();
            txtCategoryName = new TextBox();
            label4 = new Label();
            txtDescription = new TextBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            label5 = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            dgvCategories = new DataGridView();
            btnCustomers = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkBlue;
            label1.Location = new Point(310, 21);
            label1.Name = "label1";
            label1.Size = new Size(398, 46);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ NHÓM HÀNG";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 80);
            label2.Name = "label2";
            label2.Size = new Size(132, 23);
            label2.TabIndex = 1;
            label2.Text = "Mã nhóm hàng:";
            // 
            // txtId
            // 
            txtId.Location = new Point(180, 77);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(150, 30);
            txtId.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 120);
            label3.Name = "label3";
            label3.Size = new Size(134, 23);
            label3.TabIndex = 3;
            label3.Text = "Tên nhóm hàng:";
            label3.Click += label3_Click;
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(180, 117);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(500, 30);
            txtCategoryName.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 160);
            label4.Name = "label4";
            label4.Size = new Size(59, 23);
            label4.TabIndex = 5;
            label4.Text = "Mô tả:";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(180, 157);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(500, 70);
            txtDescription.TabIndex = 6;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.Gray;
            btnLoad.ForeColor = Color.White;
            btnLoad.Location = new Point(180, 245);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(120, 40);
            btnLoad.TabIndex = 7;
            btnLoad.Text = "Tải dữ liệu";
            btnLoad.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.ForestGreen;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(310, 245);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 40);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.RoyalBlue;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(440, 245);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(120, 40);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Sửa";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Firebrick;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(570, 245);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 40);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "\tXóa";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(30, 372);
            label5.Name = "label5";
            label5.Size = new Size(83, 23);
            label5.TabIndex = 11;
            label5.Text = "Tìm kiếm:";
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(180, 365);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(370, 30);
            txtKeyword.TabIndex = 12;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.RoyalBlue;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(570, 355);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(120, 40);
            btnSearch.TabIndex = 13;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // dgvCategories
            // 
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(30, 428);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.RowHeadersWidth = 51;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(920, 220);
            dgvCategories.TabIndex = 14;
            // 
            // btnCustomers
            // 
            btnCustomers.BackColor = Color.LightSkyBlue;
            btnCustomers.ForeColor = Color.White;
            btnCustomers.Location = new Point(180, 305);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(180, 40);
            btnCustomers.TabIndex = 15;
            btnCustomers.Text = "Quản lý khách hàng";
            btnCustomers.UseVisualStyleBackColor = false;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // FormCategoryManagement
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(992, 702);
            Controls.Add(btnCustomers);
            Controls.Add(dgvCategories);
            Controls.Add(btnSearch);
            Controls.Add(txtKeyword);
            Controls.Add(label5);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(txtDescription);
            Controls.Add(label4);
            Controls.Add(txtCategoryName);
            Controls.Add(label3);
            Controls.Add(txtId);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 10F);
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QUẢN LÝ NHÓM HÀNG";
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtId;
        private Label label3;
        private TextBox txtCategoryName;
        private Label label4;
        private TextBox txtDescription;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Label label5;
        private TextBox txtKeyword;
        private Button btnSearch;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private DataGridView dgvCategories;
        private Button btnCustomers;
    }
}