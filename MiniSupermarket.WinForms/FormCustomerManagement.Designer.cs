namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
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
            lblTitle = new Label();
            a = new Label();
            c = new Label();
            b = new Label();
            d = new Label();
            label4 = new Label();
            e = new Label();
            txtCustomerId = new TextBox();
            txtPhoneNumber = new TextBox();
            txtCustomerName = new TextBox();
            txtAddress = new TextBox();
            txtRewardPoints = new TextBox();
            cboMembershipRank = new ComboBox();
            label1 = new Label();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            label2 = new Label();
            txtKeyword = new TextBox();
            dgvCustomers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(196, 51);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(405, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ KHÁCH HÀNG";
            // 
            // a
            // 
            a.AutoSize = true;
            a.Location = new Point(55, 133);
            a.Name = "a";
            a.Size = new Size(128, 23);
            a.TabIndex = 1;
            a.Text = "Mã khách hàng";
            // 
            // c
            // 
            c.AutoSize = true;
            c.Location = new Point(55, 259);
            c.Name = "c";
            c.Size = new Size(111, 23);
            c.TabIndex = 2;
            c.Text = "Số điện thoại";
            // 
            // b
            // 
            b.AutoSize = true;
            b.Location = new Point(55, 194);
            b.Name = "b";
            b.Size = new Size(130, 23);
            b.TabIndex = 3;
            b.Text = "Tên khách hàng";
            // 
            // d
            // 
            d.AutoSize = true;
            d.Location = new Point(435, 133);
            d.Name = "d";
            d.Size = new Size(62, 23);
            d.TabIndex = 4;
            d.Text = "Địa chỉ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(435, 259);
            label4.Name = "label4";
            label4.Size = new Size(0, 23);
            label4.TabIndex = 5;
            // 
            // e
            // 
            e.AutoSize = true;
            e.Location = new Point(435, 194);
            e.Name = "e";
            e.Size = new Size(110, 23);
            e.TabIndex = 6;
            e.Text = "Điểm tích lũy";
            // 
            // txtCustomerId
            // 
            txtCustomerId.Location = new Point(58, 159);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Size = new Size(125, 30);
            txtCustomerId.TabIndex = 7;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(58, 285);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(125, 30);
            txtPhoneNumber.TabIndex = 8;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(60, 220);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(125, 30);
            txtCustomerName.TabIndex = 9;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(435, 159);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(125, 30);
            txtAddress.TabIndex = 10;
            // 
            // txtRewardPoints
            // 
            txtRewardPoints.Location = new Point(435, 226);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(125, 30);
            txtRewardPoints.TabIndex = 11;
            txtRewardPoints.Text = "  0";
            // 
            // cboMembershipRank
            // 
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.Location = new Point(435, 285);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(151, 31);
            cboMembershipRank.TabIndex = 12;
            cboMembershipRank.SelectedIndexChanged += cboMembershipRank_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(434, 259);
            label1.Name = "label1";
            label1.Size = new Size(137, 23);
            label1.TabIndex = 13;
            label1.Text = "Hạng thành viên";
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.Silver;
            btnLoad.Location = new Point(55, 372);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(94, 29);
            btnLoad.TabIndex = 14;
            btnLoad.Text = "Tải dữ liệu";
            btnLoad.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.LightGreen;
            btnAdd.Location = new Point(196, 372);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 15;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.LightSkyBlue;
            btnUpdate.Location = new Point(329, 372);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 16;
            btnUpdate.Text = "Sửa";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.LightCoral;
            btnDelete.Location = new Point(466, 372);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(185, 29);
            btnDelete.TabIndex = 17;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.LightSkyBlue;
            btnSearch.Location = new Point(583, 430);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 18;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(55, 429);
            label2.Name = "label2";
            label2.Size = new Size(83, 23);
            label2.TabIndex = 19;
            label2.Text = "Tìm kiếm:";
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(155, 429);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Nhập tên hoặc số điện thoại";
            txtKeyword.Size = new Size(405, 30);
            txtKeyword.TabIndex = 20;
            // 
            // dgvCustomers
            // 
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.AllowUserToResizeRows = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(58, 477);
            dgvCustomers.MultiSelect = false;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.RowHeadersWidth = 51;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(766, 188);
            dgvCustomers.TabIndex = 21;
            // 
            // FormCustomerManagement
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1105, 693);
            Controls.Add(dgvCustomers);
            Controls.Add(txtKeyword);
            Controls.Add(label2);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(label1);
            Controls.Add(cboMembershipRank);
            Controls.Add(txtRewardPoints);
            Controls.Add(txtAddress);
            Controls.Add(txtCustomerName);
            Controls.Add(txtPhoneNumber);
            Controls.Add(txtCustomerId);
            Controls.Add(e);
            Controls.Add(label4);
            Controls.Add(d);
            Controls.Add(b);
            Controls.Add(c);
            Controls.Add(a);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý khách hàng";
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label a;
        private Label c;
        private Label b;
        private Label d;
        private Label label4;
        private Label e;
        private TextBox txtCustomerId;
        private TextBox txtPhoneNumber;
        private TextBox txtCustomerName;
        private TextBox txtAddress;
        private TextBox txtRewardPoints;
        private ComboBox cboMembershipRank;
        private Label label1;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Label label2;
        private TextBox txtKeyword;
        private DataGridView dgvCustomers;
    }
}