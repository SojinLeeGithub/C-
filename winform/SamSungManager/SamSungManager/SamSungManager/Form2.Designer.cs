namespace SamSungManager
{
    partial class Form2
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
            cbCategory = new ComboBox();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            rdoBad = new RadioButton();
            rdoCheck = new RadioButton();
            rdoGood = new RadioButton();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            groupBox3 = new GroupBox();
            dgvEquip = new DataGridView();
            txtEquipId = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            this.txtEquipName = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquip).BeginInit();
            SuspendLayout();
            // 
            // cbCategory
            // 
            cbCategory.FormattingEnabled = true;
            cbCategory.Items.AddRange(new object[] { "중장비", "용접/절단", "전기장비", "공구류", "안전장비", "설치/시공", "소모품", "운반/물류", "측정/계측", "배관/유압" });
            cbCategory.Location = new Point(76, 83);
            cbCategory.Name = "cbCategory";
            cbCategory.Size = new Size(100, 23);
            cbCategory.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(this.txtEquipName);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtEquipId);
            groupBox1.Controls.Add(cbCategory);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(206, 119);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "장비분류";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rdoBad);
            groupBox2.Controls.Add(rdoCheck);
            groupBox2.Controls.Add(rdoGood);
            groupBox2.Location = new Point(12, 137);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(206, 113);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "장비상태";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // rdoBad
            // 
            rdoBad.AutoSize = true;
            rdoBad.Location = new Point(30, 78);
            rdoBad.Name = "rdoBad";
            rdoBad.Size = new Size(49, 19);
            rdoBad.TabIndex = 2;
            rdoBad.TabStop = true;
            rdoBad.Text = "불량";
            rdoBad.UseVisualStyleBackColor = true;
            // 
            // rdoCheck
            // 
            rdoCheck.AutoSize = true;
            rdoCheck.Location = new Point(30, 53);
            rdoCheck.Name = "rdoCheck";
            rdoCheck.Size = new Size(73, 19);
            rdoCheck.TabIndex = 1;
            rdoCheck.TabStop = true;
            rdoCheck.Text = "점검필요";
            rdoCheck.UseVisualStyleBackColor = true;
            // 
            // rdoGood
            // 
            rdoGood.AutoSize = true;
            rdoGood.Location = new Point(30, 25);
            rdoGood.Name = "rdoGood";
            rdoGood.Size = new Size(49, 19);
            rdoGood.TabIndex = 0;
            rdoGood.TabStop = true;
            rdoGood.Text = "양호";
            rdoGood.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(20, 256);
            button1.Name = "button1";
            button1.Size = new Size(62, 23);
            button1.TabIndex = 4;
            button1.Text = "추가";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(88, 256);
            button2.Name = "button2";
            button2.Size = new Size(61, 23);
            button2.TabIndex = 5;
            button2.Text = "수정";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(155, 256);
            button3.Name = "button3";
            button3.Size = new Size(57, 23);
            button3.TabIndex = 6;
            button3.Text = "삭제";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvEquip);
            groupBox3.Location = new Point(12, 296);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(200, 100);
            groupBox3.TabIndex = 7;
            groupBox3.TabStop = false;
            groupBox3.Text = "장비 현황";
            // 
            // dgvEquip
            // 
            dgvEquip.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquip.Location = new Point(3, 19);
            dgvEquip.Name = "dgvEquip";
            dgvEquip.Size = new Size(240, 150);
            dgvEquip.TabIndex = 0;
            // 
            // txtEquipId
            // 
            txtEquipId.Location = new Point(76, 30);
            txtEquipId.Multiline = true;
            txtEquipId.Name = "txtEquipId";
            txtEquipId.Size = new Size(100, 22);
            txtEquipId.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 30);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 3;
            label1.Text = "장비ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 58);
            label2.Name = "label2";
            label2.Size = new Size(59, 15);
            label2.TabIndex = 4;
            label2.Text = "장비 이름";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(8, 86);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 5;
            label3.Text = "장비분류";
            // 
            // txtEquipName
            // 
            this.txtEquipName.Location = new Point(76, 55);
            this.txtEquipName.Multiline = true;
            this.txtEquipName.Name = "txtEquipName";
            this.txtEquipName.Size = new Size(100, 22);
            this.txtEquipName.TabIndex = 6;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(425, 475);
            Controls.Add(groupBox3);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form2";
            Text = "장비관리";
            Load += Form2_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEquip).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private ComboBox cbCategory;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private RadioButton rdoBad;
        private RadioButton rdoCheck;
        private RadioButton rdoGood;
        private Button button1;
        private Button button2;
        private Button button3;
        private GroupBox groupBox3;
        private DataGridView dgvEquip;
        private TextBox textBox3;
        private Label label4;
        private TextBox txtEquipName;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtEquipId;
    }
}