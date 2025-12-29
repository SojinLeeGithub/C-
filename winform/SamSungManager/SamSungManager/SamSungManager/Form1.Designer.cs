namespace SamSungManager
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripMenuItem();
            groupBox1 = new GroupBox();
            label11 = new Label();
            labelBroken = new Label();
            label10 = new Label();
            labelBorrowed = new Label();
            label9 = new Label();
            label8 = new Label();
            labelTotalUser = new Label();
            labelTotalEquip = new Label();
            groupBox2 = new GroupBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            button2 = new Button();
            button1 = new Button();
            textBox1 = new TextBox();
            txtBorrowUserId = new Label();
            txtEquipName = new Label();
            txtEquipID = new Label();
            groupBox3 = new GroupBox();
            dgvEquip = new DataGridView();
            groupBox5 = new GroupBox();
            button3 = new Button();
            txtChatQuestion = new TextBox();
            rtbChat = new RichTextBox();
            groupBox4 = new GroupBox();
            dgvUsers = new DataGridView();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquip).BeginInit();
            groupBox5.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, toolStripMenuItem2, toolStripMenuItem3 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(71, 20);
            toolStripMenuItem1.Text = "장비 관리";
            toolStripMenuItem1.Click += toolStripMenuItem1_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(79, 20);
            toolStripMenuItem2.Text = "사용자관리";
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(43, 20);
            toolStripMenuItem3.Text = "종료";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(labelBroken);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(labelBorrowed);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(labelTotalUser);
            groupBox1.Controls.Add(labelTotalEquip);
            groupBox1.Location = new Point(12, 28);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 115);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "장비 현황";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(139, 82);
            label11.Name = "label11";
            label11.Size = new Size(46, 15);
            label11.TabIndex = 6;
            label11.Text = "label11";
            // 
            // labelBroken
            // 
            labelBroken.AutoSize = true;
            labelBroken.Location = new Point(11, 82);
            labelBroken.Name = "labelBroken";
            labelBroken.Size = new Size(122, 15);
            labelBroken.TabIndex = 3;
            labelBroken.Text = "연체 중인 장비의 수 :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(139, 60);
            label10.Name = "label10";
            label10.Size = new Size(46, 15);
            label10.TabIndex = 5;
            label10.Text = "label10";
            // 
            // labelBorrowed
            // 
            labelBorrowed.AutoSize = true;
            labelBorrowed.Location = new Point(11, 60);
            labelBorrowed.Name = "labelBorrowed";
            labelBorrowed.Size = new Size(122, 15);
            labelBorrowed.TabIndex = 2;
            labelBorrowed.Text = "대여 중인 장비의 수 :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(83, 42);
            label9.Name = "label9";
            label9.Size = new Size(39, 15);
            label9.TabIndex = 4;
            label9.Text = "label9";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(94, 22);
            label8.Name = "label8";
            label8.Size = new Size(39, 15);
            label8.TabIndex = 3;
            label8.Text = "label8";
            // 
            // labelTotalUser
            // 
            labelTotalUser.AutoSize = true;
            labelTotalUser.Location = new Point(11, 42);
            labelTotalUser.Name = "labelTotalUser";
            labelTotalUser.Size = new Size(66, 15);
            labelTotalUser.TabIndex = 1;
            labelTotalUser.Text = "사용자 수 :";
            // 
            // labelTotalEquip
            // 
            labelTotalEquip.AutoSize = true;
            labelTotalEquip.Location = new Point(11, 22);
            labelTotalEquip.Name = "labelTotalEquip";
            labelTotalEquip.Size = new Size(82, 15);
            labelTotalEquip.TabIndex = 0;
            labelTotalEquip.Text = "전체 장비 수 :";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBox3);
            groupBox2.Controls.Add(textBox2);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(textBox1);
            groupBox2.Controls.Add(txtBorrowUserId);
            groupBox2.Controls.Add(txtEquipName);
            groupBox2.Controls.Add(txtEquipID);
            groupBox2.Location = new Point(230, 28);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(263, 116);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "대여/반납";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(79, 82);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(86, 17);
            textBox3.TabIndex = 9;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(79, 57);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(86, 17);
            textBox2.TabIndex = 8;
            // 
            // button2
            // 
            button2.Location = new Point(189, 51);
            button2.Name = "button2";
            button2.Size = new Size(57, 23);
            button2.TabIndex = 4;
            button2.Text = "반납";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(189, 22);
            button1.Name = "button1";
            button1.Size = new Size(57, 23);
            button1.TabIndex = 3;
            button1.Text = "대여";
            button1.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(79, 34);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(86, 17);
            textBox1.TabIndex = 7;
            // 
            // txtBorrowUserId
            // 
            txtBorrowUserId.AutoSize = true;
            txtBorrowUserId.Location = new Point(7, 82);
            txtBorrowUserId.Name = "txtBorrowUserId";
            txtBorrowUserId.Size = new Size(66, 15);
            txtBorrowUserId.TabIndex = 6;
            txtBorrowUserId.Text = "사용자 ID :";
            // 
            // txtEquipName
            // 
            txtEquipName.AutoSize = true;
            txtEquipName.Location = new Point(7, 57);
            txtEquipName.Name = "txtEquipName";
            txtEquipName.Size = new Size(66, 15);
            txtEquipName.TabIndex = 5;
            txtEquipName.Text = "장비 이름 :";
            // 
            // txtEquipID
            // 
            txtEquipID.AutoSize = true;
            txtEquipID.Location = new Point(7, 34);
            txtEquipID.Name = "txtEquipID";
            txtEquipID.Size = new Size(54, 15);
            txtEquipID.TabIndex = 4;
            txtEquipID.Text = "장비 ID :";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvEquip);
            groupBox3.Location = new Point(12, 162);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(481, 164);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "장비 현황";
            // 
            // dgvEquip
            // 
            dgvEquip.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquip.Location = new Point(11, 19);
            dgvEquip.Name = "dgvEquip";
            dgvEquip.Size = new Size(464, 135);
            dgvEquip.TabIndex = 0;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(button3);
            groupBox5.Controls.Add(txtChatQuestion);
            groupBox5.Controls.Add(rtbChat);
            groupBox5.Location = new Point(513, 44);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(255, 476);
            groupBox5.TabIndex = 5;
            groupBox5.TabStop = false;
            groupBox5.Text = "장비 지식 기반 챗봇";
            // 
            // button3
            // 
            button3.Location = new Point(11, 436);
            button3.Name = "button3";
            button3.Size = new Size(233, 23);
            button3.TabIndex = 2;
            button3.Text = "전송";
            button3.UseVisualStyleBackColor = true;
            // 
            // txtChatQuestion
            // 
            txtChatQuestion.Location = new Point(11, 334);
            txtChatQuestion.Multiline = true;
            txtChatQuestion.Name = "txtChatQuestion";
            txtChatQuestion.Size = new Size(233, 96);
            txtChatQuestion.TabIndex = 1;
            txtChatQuestion.Text = "챗봇에게 질문을 합니다.";
            // 
            // rtbChat
            // 
            rtbChat.Location = new Point(11, 22);
            rtbChat.Name = "rtbChat";
            rtbChat.Size = new Size(233, 306);
            rtbChat.TabIndex = 0;
            rtbChat.Text = "챗봇이 질문에 대해 답변 합니다.";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dgvUsers);
            groupBox4.Location = new Point(12, 339);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(481, 164);
            groupBox4.TabIndex = 4;
            groupBox4.TabStop = false;
            groupBox4.Text = "사용자 현황";
            // 
            // dgvUsers
            // 
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Location = new Point(11, 19);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.Size = new Size(464, 135);
            dgvUsers.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 546);
            Controls.Add(groupBox4);
            Controls.Add(groupBox5);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "삼성중공업 야드 장비 관리 프로그램";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEquip).EndInit();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem toolStripMenuItem3;
        private GroupBox groupBox1;
        private Label labelBroken;
        private Label labelBorrowed;
        private Label labelTotalUser;
        private Label labelTotalEquip;
        private GroupBox groupBox2;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private TextBox textBox1;
        private Label txtBorrowUserId;
        private Label txtEquipName;
        private Label txtEquipID;
        private TextBox textBox3;
        private TextBox textBox2;
        private Button button2;
        private Button button1;
        private GroupBox groupBox3;
        private GroupBox groupBox5;
        private Button button3;
        private TextBox txtChatQuestion;
        private RichTextBox rtbChat;
        private DataGridView dgvEquip;
        private GroupBox groupBox4;
        private DataGridView dgvUsers;
    }
}
