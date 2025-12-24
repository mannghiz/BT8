namespace BT8
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.cmbMajor = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnPrevious = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.SuspendLayout();

            // Thiết lập vị trí và tên các Control theo yêu cầu
            this.dgvStudents.Location = new System.Drawing.Point(12, 160);
            this.dgvStudents.Size = new System.Drawing.Size(560, 240);
            this.dgvStudents.Name = "dgvStudents";

            this.txtFullName.Location = new System.Drawing.Point(100, 20);
            this.txtFullName.Name = "txtFullName";

            this.txtAge.Location = new System.Drawing.Point(100, 50);
            this.txtAge.Name = "txtAge";

            this.cmbMajor.Items.AddRange(new object[] { "CNTT", "Kinh tế", "Ngôn ngữ Anh", "QTKD" });
            this.cmbMajor.Location = new System.Drawing.Point(100, 80);
            this.cmbMajor.Name = "cmbMajor";

            this.btnAdd.Text = "Thêm"; this.btnAdd.Location = new System.Drawing.Point(20, 120);
            this.btnDelete.Text = "Xóa"; this.btnDelete.Location = new System.Drawing.Point(110, 120);
            this.btnUpdate.Text = "Sửa"; this.btnUpdate.Location = new System.Drawing.Point(200, 120);
            this.btnPrevious.Text = "<< Previous"; this.btnPrevious.Location = new System.Drawing.Point(350, 120);
            this.btnNext.Text = "Next >>"; this.btnNext.Location = new System.Drawing.Point(450, 120);

            // Gán sự kiện cho các nút
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);

            this.ClientSize = new System.Drawing.Size(584, 411);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.dgvStudents, this.txtFullName, this.txtAge, this.cmbMajor, this.btnAdd, this.btnDelete, this.btnUpdate, this.btnNext, this.btnPrevious });
            this.Name = "Form1";
            this.Text = "Quản lý Sinh viên";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.ComboBox cmbMajor;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnPrevious;
    }
}