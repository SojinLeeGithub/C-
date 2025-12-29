using Microsoft.VisualBasic.ApplicationServices;

namespace SamSungManager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // 장비 현황 숫자 설정
            UpdateEquipmentStatus();

            // 장비 목록 바인딩
            dgvEquip.DataSource = DataManager.Equipments;

            // 사용자 목록 바인딩
            dgvUsers.DataSource = DataManager.Users;
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // 메뉴 클릭 시 실행할 코드
            MessageBox.Show("메뉴 1 클릭됨");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void UpdateEquipmentStatus()
        {
            labelTotalEquip.Text = DataManager.Equipments.Count.ToString();    // 전체 장비 수
            labelTotalUser.Text = DataManager.Users.Count.ToString();          // 전체 사용자 수
            labelBorrowed.Text = DataManager.Equipments.Where(x => x.IsBorrowed).Count().ToString();
            labelBroken.Text = DataManager.Equipments.Where(x => x.Status == "불량").Count().ToString();
        }

        private void dgvEquip_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvEquip.CurrentRow == null) return;

            Equipment eq = dgvEquip.CurrentRow.DataBoundItem as Equipment;
            if (eq == null) return;

            txtEquipID.Text = eq.EquipId.ToString();
            txtEquipName.Text = eq.EquipName;
            txtBorrowUserId.Text = eq.BorrowUserId.ToString();
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;

            User user = dgvUsers.CurrentRow.DataBoundItem as User;
            if (user == null) return;

            txtBorrowUserId.Text = user.Id.ToString();
        }

        // 5. 장비 대여 버튼 (대여 기능)

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            if (txtEquipID.Text.Trim() == "" || txtBorrowUserId.Text.Trim() == "")
            {
                MessageBox.Show("장비ID와 사용자ID를 입력하세요.");
                return;
            }

            try
            {
                Equipment eq = DataManager.Equipments.Single(x => x.EquipId == int.Parse(txtEquipID.Text));
                if (eq.IsBorrowed)
                {
                    MessageBox.Show("이미 대여 중인 장비입니다.");
                    return;
                }

                User user = DataManager.Users.Single(x => x.Id == int.Parse(txtBorrowUserId.Text));

                eq.BorrowUserId = user.Id;
                eq.BorrowUserName = user.Name;
                eq.IsBorrowed = true;
                eq.BorrowedAt = DateTime.Now;

                dgvEquip.DataSource = null;
                dgvEquip.DataSource = DataManager.Equipments;
                DataManager.Save();

                UpdateEquipmentStatus();
                MessageBox.Show($"{eq.EquipName} 장비를 {user.Name}님에게 대여했습니다.");
            }
            catch
            {
                MessageBox.Show("장비 또는 사용자가 존재하지 않습니다.");
            }
        }

        //6. 장비 반납 버튼

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (txtEquipID.Text.Trim() == "")
            {
                MessageBox.Show("장비 ID를 입력하세요.");
                return;
            }

            try
            {
                Equipment eq = DataManager.Equipments.Single(x => x.EquipId == int.Parse(txtEquipID.Text));

                if (!eq.IsBorrowed)
                {
                    MessageBox.Show("대여 상태가 아닙니다.");
                    return;
                }

                eq.IsBorrowed = false;
                eq.BorrowUserId = 0;
                eq.BorrowUserName = "";
                eq.BorrowedAt = DateTime.MinValue;

                dgvEquip.DataSource = null;
                dgvEquip.DataSource = DataManager.Equipments;
                DataManager.Save();

                UpdateEquipmentStatus();
                MessageBox.Show($"{eq.EquipName} 장비가 반납되었습니다.");
            }
            catch
            {
                MessageBox.Show("존재하지 않는 장비입니다.");
            }
        }

        // 7. 메뉴 클릭 ? 사용자 관리 화면 이동

        private void menuUser_Click(object sender, EventArgs e)
        {
            new Form3().ShowDialog();
            dgvUsers.DataSource = null;
            dgvUsers.DataSource = DataManager.Users;
            UpdateEquipmentStatus();
        }

        // 챗봇 영역은 버튼 클릭 이벤트만 추가하면 됨
        private async void btnChatSend_Click(object sender, EventArgs e)
        {
            string q = txtChatQuestion.Text;
            if (string.IsNullOrWhiteSpace(q)) return;

            rtbChat.AppendText("\n[질문] " + q + "\n");

            // 실제 ChatGPT API 호출대신 예시
            rtbChat.AppendText("[챗봇] " + "장비 관련 질문을 인식했습니다.\n");

            txtChatQuestion.Text = "";
        }






    }
}
