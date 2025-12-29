namespace bookManager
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
            groupBox2 = new GroupBox();
            label1 = new Label();
            label2 = new Label();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            button3 = new Button();
            button2 = new Button();
            label16 = new Label();
            button1 = new Button();
            label15 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            groupBox3 = new GroupBox();
            dataGridView1 = new DataGridView();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(textBox3);
            groupBox2.Controls.Add(textBox4);
            groupBox2.Controls.Add(button3);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(label16);
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(label15);
            groupBox2.Controls.Add(textBox1);
            groupBox2.Controls.Add(textBox2);
            groupBox2.Location = new Point(12, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(469, 215);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "도서 추가/수정/삭제";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 105);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 16;
            label1.Text = "출판사";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 142);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 17;
            label2.Text = "페이지";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(95, 105);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(120, 23);
            textBox3.TabIndex = 18;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(95, 139);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(120, 23);
            textBox4.TabIndex = 19;
            // 
            // button3
            // 
            button3.Location = new Point(187, 174);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 15;
            button3.Text = "삭제";
            button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(106, 174);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 14;
            button2.Text = "수정";
            button2.UseVisualStyleBackColor = true;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(19, 32);
            label16.Name = "label16";
            label16.Size = new Size(29, 15);
            label16.TabIndex = 9;
            label16.Text = "Isbn";
            label16.Click += label16_Click;
            // 
            // button1
            // 
            button1.Location = new Point(25, 174);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 13;
            button1.Text = "추가";
            button1.UseVisualStyleBackColor = true;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(19, 69);
            label15.Name = "label15";
            label15.Size = new Size(59, 15);
            label15.TabIndex = 10;
            label15.Text = "도서 이름";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(95, 32);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(120, 23);
            textBox1.TabIndex = 11;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(95, 66);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(120, 23);
            textBox2.TabIndex = 12;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridView1);
            groupBox3.Location = new Point(12, 244);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(469, 185);
            groupBox3.TabIndex = 10;
            groupBox3.TabStop = false;
            groupBox3.Text = "도서 현황";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 22);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(469, 163);
            dataGridView1.TabIndex = 0;
            dataGridView1.Click += DataGridView1_CurrentCellChanged;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(616, 638);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox2;
        private Label label1;
        private Label label2;
        private TextBox textBox3;
        private TextBox textBox4;
        private Button button3;
        private Button button2;
        private Label label16;
        private Button button1;
        private Label label15;
        private TextBox textBox1;
        private TextBox textBox2;
        private GroupBox groupBox3;
        private DataGridView dataGridView1;
    }
}