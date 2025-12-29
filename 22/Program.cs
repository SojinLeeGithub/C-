using System;

class Cal
{
    private double startNum = 0;
    private double lastNum = 0;
    private string tempInput = "";
    private char operatorChar;
    private double result = 0;
    private bool isOperatorSelected = false;

    public string InputNumber(string number)
    {
        tempInput += number;
        Console.WriteLine("입력: " + tempInput);
        return tempInput;
    }

    public void SetOperator(char op)
    {
        if (tempInput == "") return;

        startNum = double.Parse(tempInput);
        tempInput = "";
        operatorChar = op;
        isOperatorSelected = true;

        Console.WriteLine($"연산자: {operatorChar}");
    }

    public double Calculate()
    {
        if (tempInput == "") return result;

        lastNum = double.Parse(tempInput);

        switch (operatorChar)
        {
            case '+':
                result = startNum + lastNum;
                break;
            case '-':
                result = startNum - lastNum;
                break;
            case '*':
                result = startNum * lastNum;
                break;
            case '/':
                result = (lastNum != 0) ? startNum / lastNum : double.NaN;
                break;
        }

        Console.WriteLine($"결과: {result}");

        startNum = result;
        tempInput = "";
        isOperatorSelected = false;

        return result;
    }

    public void Clear()
    {
        startNum = 0;
        lastNum = 0;
        tempInput = "";
        operatorChar = '\0';
        result = 0;
        isOperatorSelected = false;
        Console.WriteLine("초기화 완료!");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Cal cal = new Cal();
        Console.WriteLine("🔹 계산기 시작! (숫자, + - * /, = 입력)");
        Console.WriteLine("🔹 C: 초기화, Q: 종료");

        while (true)
        {
            Console.Write("입력 >> ");
            string input = Console.ReadLine();

            // 종료
            if (input.ToUpper() == "Q")
            {
                Console.WriteLine("프로그램 종료!");
                break;
            }

            // 초기화
            if (input.ToUpper() == "C")
            {
                cal.Clear();
                continue;
            }

            // 숫자 입력
            if (double.TryParse(input, out _))
            {
                cal.InputNumber(input);
                continue;
            }

            // 연산자 입력
            if (input == "+" || input == "-" || input == "*" || input == "/")
            {
                cal.SetOperator(input[0]);
                continue;
            }

            // = 입력 → 계산
            if (input == "=")
            {
                cal.Calculate();
                continue;
            }

            Console.WriteLine("⚠ 잘못된 입력입니다. 다시 입력하세요!");
        }
    }
}
