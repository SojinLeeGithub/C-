namespace calculation
{
    public partial class Form1 : Form
    {
        bool isNewNumber = true;
        double firstValue = 0;        // 첫 번째 값
        string currentOperator = "";  // 선택된 연산자 (+, -, *, /)


        public Form1()
        {
            InitializeComponent();
        }

        private void Number_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            // 새 숫자 입력 시작하면 기존 내용 지우기
            if (isNewNumber || txtDisplay.Text == "0")
            {
                txtDisplay.Text = btn.Text;
                isNewNumber = false;
            }
            else
            {
                txtDisplay.Text += btn.Text;
            }
        }

        // 연산자 버튼 공통 이벤트
        private void Operator_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            // 현재 화면 값 저장
            if (double.TryParse(button0.Text, out double value))
            {
                firstValue = value;
                currentOperator = btn.Text; // "+", "-", "*", "/"
                isNewNumber = true;
            }
        }

        // = 버튼
        private void btnEqual_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentOperator))
                return;

            double secondValue = double.Parse(button0.Text);
            double result = 0;

            switch (currentOperator)
            {
                case "+":
                    result = firstValue + secondValue;
                    break;
                case "-":
                    result = firstValue - secondValue;
                    break;
                case "*":
                    result = firstValue * secondValue;
                    break;
                case "/":
                    if (secondValue == 0)
                    {
                        MessageBox.Show("0으로 나눌 수 없습니다!");
                        return;
                    }
                    result = firstValue / secondValue;
                    break;
            }

            button0.Text = result.ToString();
            firstValue = result;       // 계속 이어서 계산할 수 있게
            currentOperator = "";
            isNewNumber = true;
        }

        // CE, C(초기화) 버튼
        private void btnClear_Click(object sender, EventArgs e)
        {
            button0.Text = "0";
            firstValue = 0;
            currentOperator = "";
            isNewNumber = true;
        }

        // <- 백버튼
        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (button0.Text.Length > 0)
            {
                button0.Text = button0.Text.Remove(button0.Text.Length - 1);
            }

            if (button0.Text == "")
                button0.Text = "0";   // 비어 있으면 0으로
        }





        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {

        }
    }
}
