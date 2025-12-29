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
            groupBox1 = new GroupBox();
            radioBad = new RadioButton();
            radioCheck = new RadioButton();
            radioGood = new RadioButton();
            comboBox1 = new ComboBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            groupBox3 = new GroupBox();
            dataGridView1 = new DataGridView();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioBad);
            groupBox1.Controls.Add(radioCheck);
            groupBox1.Controls.Add(radioGood);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Location = new Point(24, 26);
            groupBox1.Margin = new Padding(6);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(6);
            groupBox1.Size = new Size(602, 491);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "장비 추가/수정/삭제";
            // 
            // radioBad
            // 
            radioBad.AutoSize = true;
            radioBad.Location = new Point(445, 290);
            radioBad.Name = "radioBad";
            radioBad.Size = new Size(93, 36);
            radioBad.TabIndex = 14;
            radioBad.TabStop = true;
            radioBad.Text = "불량";
            radioBad.UseVisualStyleBackColor = true;
            // 
            // radioCheck
            // 
            radioCheck.AutoSize = true;
            radioCheck.Cursor = Cursors.SizeAll;
            radioCheck.Location = new Point(280, 290);
            radioCheck.Name = "radioCheck";
            radioCheck.Size = new Size(141, 36);
            radioCheck.TabIndex = 13;
            radioCheck.TabStop = true;
            radioCheck.Text = "점검필요";
            radioCheck.UseVisualStyleBackColor = true;
            // 
            // radioGood
            // 
            radioGood.AutoSize = true;
            radioGood.Location = new Point(170, 290);
            radioGood.Name = "radioGood";
            radioGood.Size = new Size(93, 36);
            radioGood.TabIndex = 12;
            radioGood.TabStop = true;
            radioGood.Text = "양호";
            radioGood.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "중장비", "용접/절단", "전기장비", "공구류", "안전장비", "설치/시공", "소모품", "운반/물류", "측정/계측", "배관/유압" });
            comboBox1.Location = new Point(178, 224);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(196, 40);
            comboBox1.TabIndex = 11;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(178, 151);
            textBox2.Margin = new Padding(6);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(196, 39);
            textBox2.TabIndex = 8;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(178, 83);
            textBox1.Margin = new Padding(6);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(196, 39);
            textBox1.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(38, 290);
            label4.Margin = new Padding(6, 0, 6, 0);
            label4.Name = "label4";
            label4.Size = new Size(123, 32);
            label4.TabIndex = 6;
            label4.Text = "장비상태 :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(38, 224);
            label3.Margin = new Padding(6, 0, 6, 0);
            label3.Name = "label3";
            label3.Size = new Size(123, 32);
            label3.TabIndex = 5;
            label3.Text = "장비분류 :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(38, 158);
            label2.Margin = new Padding(6, 0, 6, 0);
            label2.Name = "label2";
            label2.Size = new Size(123, 32);
            label2.TabIndex = 4;
            label2.Text = "장비이름 :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(38, 90);
            label1.Margin = new Padding(6, 0, 6, 0);
            label1.Name = "label1";
            label1.Size = new Size(98, 32);
            label1.TabIndex = 3;
            label1.Text = "장비ID :";
            // 
            // button3
            // 
            button3.Location = new Point(418, 401);
            button3.Margin = new Padding(6);
            button3.Name = "button3";
            button3.Size = new Size(150, 49);
            button3.TabIndex = 2;
            button3.Text = "삭제";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Location = new Point(228, 401);
            button2.Margin = new Padding(6);
            button2.Name = "button2";
            button2.Size = new Size(150, 49);
            button2.TabIndex = 1;
            button2.Text = "수정";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(38, 401);
            button1.Margin = new Padding(6);
            button1.Name = "button1";
            button1.Size = new Size(150, 49);
            button1.TabIndex = 0;
            button1.Text = "추가";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridView1);
            groupBox3.Location = new Point(24, 529);
            groupBox3.Margin = new Padding(6);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(6);
            groupBox3.Size = new Size(920, 329);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "장비 현황";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 47);
            dataGridView1.Margin = new Padding(6);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(896, 269);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(14F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(968, 873);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Margin = new Padding(6);
            Name = "Form2";
            Text = "장비현황";
            Load += Form2_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox3;
        private DataGridView dataGridView1;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button button3;
        private Button button2;
        private Button button1;
        private RadioButton radioBad;
        private RadioButton radioCheck;
        private RadioButton radioGood;
        private ComboBox comboBox1;
    }
}