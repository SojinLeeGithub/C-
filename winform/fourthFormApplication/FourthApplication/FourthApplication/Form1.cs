namespace FourthApplication
{
    public partial class Form1 : Form
    {
        class Product
        {
            public string Name { get; set; }
            public int Price { get; set; }
        }

        public Form1()
        {
            InitializeComponent();

            //var dataSource = new string[] { "고구마", "감자", "토마토" };
            //comboBox1.DataSource = dataSource;
            //listBox1.DataSource = dataSource;

            //comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            //listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            var dataSource = new List<Product> {
                new Product() { Name = "고구마", Price = 500 },
                new Product() { Name = "감자", Price = 600 },
                new Product() { Name = "사과", Price = 700 }
            };

            dataGridView1.DataSource = dataSource;

            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "Price";
            comboBox1.DataSource = dataSource;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;

            listBox1.DisplayMember = "Name";
            listBox1.ValueMember = "Price";
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
        }

        
           

        

        private void label1_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("notepad.exe");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<string> list = new List<string>();

            foreach (var item in Controls)
            {
                if (item is CheckBox)
                {
                    CheckBox checkBox = (CheckBox)item;
                    if (checkBox.Checked)
                    {
                        list.Add(checkBox.Text);
                    }
                }
            }

            {
                MessageBox.Show(string.Join(",", list));
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (var item in Controls)
            {
                if (item is RadioButton)
                {

                    RadioButton radioButton = (RadioButton)item;
                    if (radioButton.Checked)

                    {
                        MessageBox.Show(radioButton.Text);
                    }
                }
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            label1.Text =
                comboBox1.SelectedIndex
                + ": " + comboBox1.SelectedValue
                + ": " + ((Product)comboBox1.SelectedItem).Name;
        }

         private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            label1.Text = listBox1.SelectedIndex + ": " + listBox1.SelectedItem;
        }
    }
}
