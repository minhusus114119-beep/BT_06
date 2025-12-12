using Bai_06_01.Moder; // <== Đảm bảo namespace Models đúng
using System;
using System.Data.Entity;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Bai_06_01
{
    public partial class frmStudentManagement : Form
    {
        private Model1 context = new Model1();

        public frmStudentManagement()
        {
            InitializeComponent();
        }

        private void frmStudentManagement_Load(object sender, EventArgs e)
        {
            try
            {
                var listFaculties = context.Faculties.ToList();
                var listStudents = context.Students.Include(s => s.Faculty).ToList();

                FillFacultyCombobox(listFaculties);
                BindGrid(listStudents);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void FillFacultyCombobox(List<Faculty> list)
        {
            cmbFaculty.DataSource = list;
            cmbFaculty.DisplayMember = "FacultyName";
            cmbFaculty.ValueMember = "FacultyID";
        }

        private void BindGrid(List<Student> list)
        {
            dgvStudent.Rows.Clear();
            foreach (var s in list)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells[0].Value = s.StudentID;
                dgvStudent.Rows[index].Cells[1].Value = s.FullName;
                dgvStudent.Rows[index].Cells[2].Value = s.Faculty?.FacultyName ?? "N/A";
                dgvStudent.Rows[index].Cells[3].Value = s.AverageScore;
            }
        }

        private void ClearInputs()
        {
            txtStudentID.Clear();
            txtFullName.Clear();
            txtAverageScore.Clear();
            cmbFaculty.SelectedIndex = -1;
        }

        // Sự kiện chọn dòng trong DataGridView
        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvStudent.Rows[e.RowIndex];
                txtStudentID.Text = row.Cells[0].Value?.ToString();
                txtFullName.Text = row.Cells[1].Value?.ToString();
                txtAverageScore.Text = row.Cells[3].Value?.ToString();

                // Tìm FacultyID từ tên khoa
                var facultyName = row.Cells[2].Value?.ToString();
                var faculty = context.Faculties.FirstOrDefault(f => f.FacultyName == facultyName);
                if (faculty != null)
                    cmbFaculty.SelectedValue = faculty.FacultyID;
            }
        }

        // Nút Thêm
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            string id = txtStudentID.Text.Trim();
            if (context.Students.Any(s => s.StudentID == id))
            {
                MessageBox.Show("Mã sinh viên đã tồn tại!");
                return;
            }

            var student = new Student
            {
                StudentID = id,
                FullName = txtFullName.Text.Trim(),
                AverageScore = double.Parse(txtAverageScore.Text),
                FacultyID = (int)cmbFaculty.SelectedValue
            };

            context.Students.Add(student);
            context.SaveChanges();

            MessageBox.Show("Thêm mới dữ liệu thành công!");
            RefreshData();
            ClearInputs();
        }

        // Nút Sửa
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            string id = txtStudentID.Text.Trim();
            var student = context.Students.FirstOrDefault(s => s.StudentID == id);
            if (student == null)
            {
                MessageBox.Show("Không tìm thấy MSSV cần sửa!");
                return;
            }

            student.FullName = txtFullName.Text.Trim();
            student.AverageScore = double.Parse(txtAverageScore.Text);
            student.FacultyID = (int)cmbFaculty.SelectedValue;

            context.SaveChanges();
            MessageBox.Show("Cập nhật dữ liệu thành công!");
            RefreshData();
            ClearInputs();
        }

        // Nút Xóa
        private void btnDelete_Click(object sender, EventArgs e)
        {
            string id = txtStudentID.Text.Trim();
            var student = context.Students.FirstOrDefault(s => s.StudentID == id);
            if (student == null)
            {
                MessageBox.Show("Không tìm thấy MSSV cần xóa!");
                return;
            }

            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                context.Students.Remove(student);
                context.SaveChanges();
                MessageBox.Show("Xóa sinh viên thành công!");
                RefreshData();
                ClearInputs();
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtStudentID.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtAverageScore.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return false;
            }

            if (txtStudentID.Text.Length != 10)
            {
                MessageBox.Show("Mã số sinh viên phải có 10 kí tự!");
                return false;
            }

            if (!double.TryParse(txtAverageScore.Text, out double score) || score < 0 || score > 10)
            {
                MessageBox.Show("Điểm trung bình phải là số từ 0 đến 10!");
                return false;
            }

            if (cmbFaculty.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Khoa!");
                return false;
            }

            return true;
        }

        private void RefreshData()
        {
            var list = context.Students.Include(s => s.Faculty).ToList();
            BindGrid(list);
        }
    }
}
