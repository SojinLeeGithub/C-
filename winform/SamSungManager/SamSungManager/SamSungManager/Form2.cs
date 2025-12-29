using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SamSungManager
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            LoadCategory();
            LoadGrid();
        }

        private void LoadCategory()
        {
            cbCategory.Items.AddRange(new string[]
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

            cbCategory.SelectedIndex = 0;
            rdoGood.Checked = true;
        }

        // 장비 목록 로드
        private void LoadGrid()
        {
            dgvEquip.DataSource = null;
            dgvEquip.DataSource = DataManager.Equipments;
        }

        // 장비 상태 가져오기
        private string GetStatus()
        {
            if (rdoGood.Checked)
                return "양호";
            if (rdoCheck.Checked)
                return "점검필요";
            return "불량";
        }

        // 장비 추가
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Equipment eq = new Equipment()
                {
                    EquipId = int.Parse(label1.Text),
                    EquipName = label2.Text,
                    Category = cbCategory.Text,
                    Status = GetStatus(),
                    IsBorrowed = false
                };

                DataManager.Equipments.Add(eq);
                LoadGrid();
                DataManager.Save();

                MessageBox.Show("장비가 추가되었습니다!");
            }
            catch
            {
                MessageBox.Show("입력값을 확인해주세요.");
            }
        }

        // 장비 수정
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(label1.Text);
                Equipment eq = DataManager.Equipments.Single(x => x.EquipId == id);

                eq.EquipName = label2.Text;
                eq.Category = cbCategory.Text;
                eq.Status = GetStatus();

                LoadGrid();
                DataManager.Save();

                MessageBox.Show("장비가 수정되었습니다!");
            }
            catch
            {
                MessageBox.Show("존재하지 않는 장비입니다.");
            }
        }

        // 장비 삭제
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(label1.Text);
                Equipment eq = DataManager.Equipments.Single(x => x.EquipId == id);

                DataManager.Equipments.Remove(eq);

                LoadGrid();
                DataManager.Save();

                MessageBox.Show("장비가 삭제되었습니다!");
            }
            catch
            {
                MessageBox.Show("존재하지 않는 장비입니다.");
            }
        }

        // 장비 선택 시 데이터 채우기
        private void dgvEquip_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvEquip.CurrentRow == null) return;

            Equipment eq = dgvEquip.CurrentRow.DataBoundItem as Equipment;
            if (eq == null) return;

            label1.Text = eq.EquipId.ToString();
            label2.Text = eq.EquipName;
            cbCategory.Text = eq.Category;

            if (eq.Status == "양호")
                rdoGood.Checked = true;
            else if (eq.Status == "점검필요")
                rdoCheck.Checked = true;
            else
                rdoBad.Checked = true;
        }






        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
