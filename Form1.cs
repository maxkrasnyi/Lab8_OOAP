namespace Lab8_OOAP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text.Trim();
            string[] tokens = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (tokens.Length == 0)
            {
                lblResult.Text = "Помилка: Введіть вираз!";
                return;
            }

            if (!int.TryParse(tokens[0], out int firstNumber))
            {
                lblResult.Text = $"Помилка: '{tokens[0]}' не є цілим числом!";
                return;
            }

            IExpression resultTree = new NumberExpression(firstNumber);

            for (int i = 1; i < tokens.Length; i += 2)
            {
                if (i + 1 >= tokens.Length)
                {
                    lblResult.Text = "Помилка: Вираз не завершений!";
                    return;
                }

                string operatorToken = tokens[i];
                string numberToken = tokens[i + 1];

                if (!int.TryParse(numberToken, out int nextNumber))
                {
                    lblResult.Text = $"Помилка: '{numberToken}' не є цілим числом!";
                    return;
                }

                IExpression rightExpression = new NumberExpression(nextNumber);

                if (operatorToken == "+")
                {
                    resultTree = new AddExpression(resultTree, rightExpression);
                }
                else if (operatorToken == "-")
                {
                    resultTree = new SubtractExpression(resultTree, rightExpression);
                }
                else
                {
                    lblResult.Text = $"Помилка: Невідомий оператор '{operatorToken}'. Використовуйте лише + та -";
                    return;
                }
            }

            int finalResult = resultTree.Interpret();
            lblResult.Text = $"Результат: {finalResult}";
        }
    }
}
