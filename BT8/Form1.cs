using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace BT8
{
    public partial class Form1 : Form
    {
        private SchoolContext db = new SchoolContext();
        private BindingSource bs = new BindingSource();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // Tải dữ liệu và thực hiện Binding (Yêu cầu 5)
                db.Students.Load();
                bs.DataSource = db.Students.Local.ToBindingList();
                dgvStudents.DataSource = bs;

                // Ràng buộc dữ liệu trực tiếp vào các Control (Two-way Binding)
                txtFullName.DataBindings.Add("Text", bs, "FullName", true, DataSourceUpdateMode.OnPropertyChanged);
                txtAge.DataBindings.Add("Text", bs, "Age", true, DataSourceUpdateMode.OnPropertyChanged);
                cmbMajor.DataBindings.Add("Text", bs, "Major", true, DataSourceUpdateMode.OnPropertyChanged);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var sv = new Student { FullName = txtFullName.Text, Age = int.Parse(txtAge.Text), Major = cmbMajor.Text };
            db.Students.Add(sv);
            db.SaveChanges();
            bs.MoveLast();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (bs.Current is Student current)
            {
                db.Students.Remove(current);
                db.SaveChanges();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            db.SaveChanges();
            dgvStudents.Refresh();
        }

        private void btnNext_Click(object sender, EventArgs e) => bs.MoveNext();

        private void btnPrevious_Click(object sender, EventArgs e) => bs.MovePrevious();
    }
}