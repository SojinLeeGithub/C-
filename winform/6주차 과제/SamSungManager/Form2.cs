using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace SamSungManager
{
    public partial class Form2 : Form
    {
        BindingList<Equipments> equipmentList;

        private Equipments selectedItem = null;

        public Form2()
        {
            InitializeComponent();

            comboBox1.Items.AddRange(new string[]
            {
                "중장비",
                "용접/절단",
                "전기장비",
                "공구류",
                "안전장비",
                "설치/시공",
                "소모품",
                "운반/물류",
                "측정/계측",
                "배관/유압"
            });

            equipmentList = new BindingList<Equipments>(DataManager.Equipments);
            dataGridView1.DataSource = equipmentList;
            dataGridView1.AutoGenerateColumns = true;

            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            // ★ 추가 — DataGridView 예외 방지 보호코드
            if (dataGridView1.Rows.Count == 0 ||
                dataGridView1.CurrentCell == null ||
                dataGridView1.CurrentCell.RowIndex < 0)
            {
                selectedItem = null;
                ResetInputs();
                return;
            }

            try
            {
                var row = dataGridView1.CurrentRow;

                if (row == null || row.Index < 0)
                {
                    selectedItem = null;
                    ResetInputs();
                    return;
                }

                selectedItem = row.DataBoundItem as Equipments;
                if (selectedItem == null)
                {
                    ResetInputs();
                    return;
                }

                textBox1.Text = selectedItem.equipmentID;
                textBox2.Text = selectedItem.equipmentName;
                comboBox1.Text = selectedItem.equipmentCategory;

                radioGood.Checked = selectedItem.equipmentStatus == "양호";
                radioCheck.Checked = selectedItem.equipmentStatus == "점검필요";
                radioBad.Checked = selectedItem.equipmentStatus == "불량";
            }
            catch
            {
                selectedItem = null;
                ResetInputs();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("장비 ID를 입력하세요.");
                    return;
                }

                if (DataManager.Equipments.Exists(x => x.equipmentID == textBox1.Text))
                {
                    MessageBox.Show("이미 존재하는 장비입니다.");
                    return;
                }

                string status = radioGood.Checked ? "양호" :
                                radioCheck.Checked ? "점검필요" :
                                radioBad.Checked ? "불량" : "";

                Equipments item = new Equipments()
                {
                    equipmentID = textBox1.Text,
                    equipmentName = textBox2.Text,
                    equipmentCategory = comboBox1.Text,
                    equipmentStatus = status,
                    renterId = 0,
                    renterName = "",
                    isBorrowed = false,
                    BorrowedAt = DateTime.MinValue
                };

                equipmentList.Add(item);
                DataManager.Save();

                ResetInputs();
                dataGridView1.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("장비 추가 중 오류가 발생했습니다: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedItem == null)
            {
                MessageBox.Show("수정할 장비를 선택하세요.");
                return;
            }

            try
            {
                if (textBox1.Text != selectedItem.equipmentID &&
                    DataManager.Equipments.Exists(x => x.equipmentID == textBox1.Text))
                {
                    MessageBox.Show("이미 존재하는 장비 ID입니다.");
                    return;
                }

                string status = radioGood.Checked ? "양호" :
                                radioCheck.Checked ? "점검필요" :
                                radioBad.Checked ? "불량" : "";

                selectedItem.equipmentID = textBox1.Text;
                selectedItem.equipmentName = textBox2.Text;
                selectedItem.equipmentCategory = comboBox1.Text;
                selectedItem.equipmentStatus = status;

                dataGridView1.Refresh();
                DataManager.Save();

                ResetInputs();
                dataGridView1.ClearSelection();
                selectedItem = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("장비 정보 수정 중 오류가 발생했습니다: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("삭제할 장비를 선택하세요.");
                return;
            }

            var item = dataGridView1.CurrentRow.DataBoundItem as Equipments;
            if (item == null)
            {
                MessageBox.Show("삭제할 장비를 찾을 수 없습니다.");
                return;
            }

            var result = MessageBox.Show($"장비 '{item.equipmentName}'를 삭제하시겠습니까?", "삭제 확인", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                equipmentList.Remove(item);
                DataManager.Save();

                ResetInputs();
                dataGridView1.ClearSelection();
                selectedItem = null;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var value = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
            MessageBox.Show($"클릭한 값: {value}");
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            dataGridView1.ClearSelection();
            ResetInputs();
            dataGridView1.ClearSelection();
            ResetInputs();

            if (dataGridView1.Columns.Contains("equipmentID"))
                dataGridView1.Columns["equipmentID"].HeaderText = "장비ID";
            
            if (dataGridView1.Columns.Contains("equipmentName"))
                dataGridView1.Columns["equipmentName"].HeaderText = "장비이름";
            
            if (dataGridView1.Columns.Contains("equipmentCategory"))
                dataGridView1.Columns["equipmentCategory"].HeaderText = "장비분류";

            if (dataGridView1.Columns.Contains("equipmentStatus"))
                dataGridView1.Columns["equipmentStatus"].HeaderText = "장비상태";

            if (dataGridView1.Columns.Contains("renterId"))
                dataGridView1.Columns["renterId"].HeaderText = "대여자ID";

            if (dataGridView1.Columns.Contains("renterName"))
                dataGridView1.Columns["renterName"].HeaderText = "이름";

            if (dataGridView1.Columns.Contains("isBorrowed"))
                dataGridView1.Columns["isBorrowed"].HeaderText = "대여여부";

            if (dataGridView1.Columns.Contains("BorrowedAt"))
                dataGridView1.Columns["BorrowedAt"].HeaderText = "대여일자";

        }

        private void ResetInputs()
        {
            textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;

            radioGood.Checked = false;
            radioCheck.Checked = false;
            radioBad.Checked = false;

            selectedItem = null;
        }
    }
}
