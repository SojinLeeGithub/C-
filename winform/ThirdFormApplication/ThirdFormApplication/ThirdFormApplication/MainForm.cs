using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ThirdFormApplication
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
 
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            RefreshEquipmentList();
        }

        // ------------------------
        // 1) 버튼 클릭 → 새 장비등록 폼
        // ------------------------
        private void btnNewEquip_Click(object sender, EventArgs e)
        {
            NewEquipmentForm form = new NewEquipmentForm();
            form.ShowDialog();
            RefreshEquipmentList();
        }

        // 선택된 행 수정 버튼 클릭
        private void btnEditEquip_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            Equipment eq = dataGridView1.CurrentRow.DataBoundItem as Equipment;

            EditEquipmentForm form = new EditEquipmentForm(eq);
            form.ShowDialog();

            RefreshEquipmentList();
        }

        // 선택된 행 삭제 버튼 클릭
        private void btnDeleteEquip_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            Equipment eq = dataGridView1.CurrentRow.DataBoundItem as Equipment;

            var result = MessageBox.Show("정말 삭제하시겠습니까?", "삭제 확인", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                EquipmentData.Equipments.Remove(eq);
                RefreshEquipmentList();
            }
        }


        // -----------------------------------
        // 4) 장비 리스트 새로고침
        // -----------------------------------
        public void RefreshEquipmentList()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = EquipmentData.Equipments;
        }


    }
}
