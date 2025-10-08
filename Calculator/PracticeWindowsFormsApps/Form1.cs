using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PracticeWindowsFormsApps
{
    public partial class Form1 : Form
    {
        string expression;
        string Operators = "*/+-";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private string ComputeExpressionBetweenBrackets(string expression)
        {
            Stack<int> stack = new Stack<int>();
            int start, end;

            for (int i = 0; i < expression.Length; i++)
            {
                if (expression[i] == '(')
                {
                    stack.Push(i);
                }
                else if (expression[i] == ')')
                {
                    // Each ')' pops the most recent '('
                    // which gives you the innermost complete pair

                    start = stack.Pop(); // matching '('
                    end = i;
                     
                    string inside = expression.Substring(start + 1, end - start - 1);
                    double result = GetResult(inside);
                    expression = expression.Substring(0, start) + result.ToString() + expression.Substring(end + 1);

                    break; // process one pair at a time

                    // Without break:
                    // The loop will continue iterating through the rest of the string even after modifying it.
                    // That causes problems because:
                    // the expression string changes (its length, contents).
                    // And the for loop continues on the old index, leading to broken logic or skipped parts.
                }
            }

            return expression;
        }
        
        private (string Right, string Left, int StartIndex, int EndIndex) GetFullNumericValue(string expression, int index)
        {
            string right = "", left = "";
            
            int LeftStart = index - 1;  // move left from operator
            int RightEnd = index + 1;   // move left from operator

            // extract left number
            while (LeftStart >= 0 && (char.IsDigit(expression[LeftStart]) || expression[LeftStart] == '.'))
            {
                left = expression[LeftStart] + left;
                LeftStart--;
            }

            // extract right number
            while (RightEnd < expression.Length && (char.IsDigit(expression[RightEnd]) || expression[RightEnd] == '.'))
            {
                right += expression[RightEnd];
                RightEnd++;
            }
                
            return (right, left, LeftStart + 1, RightEnd - 1);
        }

        private double GetResult(string expression)
        {
            if (!Operators.Any(expression.Contains))
                return Convert.ToDouble(expression);

            int index = 0, start, end;
            string LeftValue, RightValue;
            double result = 0;

            // Operators = "*/+-"
            // operator precedence from left to right
            foreach (char c in Operators)
            {
                while (expression.Contains(c))
                {
                    index = expression.IndexOf(c);

                    (RightValue, LeftValue, start, end) = GetFullNumericValue(expression, index);

                    result += Compute(Convert.ToDouble(LeftValue), Convert.ToDouble(RightValue), Convert.ToString(c));
                    expression = expression.Replace(expression.Substring(start, end - start + 1), result.ToString());
                }

            }

            return result;
        }

        private double Compute(double x, double y, string Operator)
        {
            switch(Operator)
            {
            case "+":
                    return x + y;

            case "-":
                    return x - y;

            case "*":
                    return x * y;

            case "/":
                    try
                    {
                        return x / y;
                    }
                    catch(DivideByZeroException)
                    {
                        MessageBox.Show("Error: cannot divide by zero.");
                        return 0;
                    }

            }

            return 0;
        }

        private double Evaluate()
        {
            expression = textBox1.Text.Replace(" ", "").Replace("×", "*").Replace("÷", "/");

            while (expression.Contains("("))
            {
                expression = ComputeExpressionBetweenBrackets(expression);
            }

            return GetResult(expression);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void num1_Click(object sender, EventArgs e)
        {
            textBox1.Text += "1";
        }

        private void num2_Click(object sender, EventArgs e)
        {
            textBox1.Text += "2";
        }

        private void num3_Click(object sender, EventArgs e)
        {
            textBox1.Text += "3";
        }

        private void num4_Click(object sender, EventArgs e)
        {
            textBox1.Text += "4";
        }

        private void num5_Click(object sender, EventArgs e)
        {
            textBox1.Text += "5";
        }

        private void num6_Click(object sender, EventArgs e)
        {
            textBox1.Text += "6";
        }

        private void num7_Click(object sender, EventArgs e)
        {
            textBox1.Text += "7";
        }

        private void num8_Click(object sender, EventArgs e)
        {
            textBox1.Text += "8";
        }

        private void num9_Click(object sender, EventArgs e)
        {
            textBox1.Text += "9";
        }

        private void num0_Click(object sender, EventArgs e)
        {
            textBox1.Text += "0";
        }

        private void num00_Click(object sender, EventArgs e)
        {
            textBox1.Text += "00";
        }

        private void dot_Click(object sender, EventArgs e)
        {
            textBox1.Text += ".";
        }

        private void Add_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
                textBox1.Text += " + ";
        }

        private void Sub_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
                textBox1.Text += " - ";
        }

        private void Mul_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
                textBox1.Text += " × ";
        }

        private void Div_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
                textBox1.Text += " ÷ ";
        }

        private void LeftBracket_Click(object sender, EventArgs e)
        {
            textBox1.Text += " (";
        }

        private void RightBracket_Click(object sender, EventArgs e)
        {
            textBox1.Text += ") ";
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            int index = textBox1.Text.Length;

            if (index != 0)
                textBox1.Text = textBox1.Text.Remove(index - 1);
        }
        
        private void All_Clear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private async void Equal_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
                return;

            double result = await Task.Run(() => Evaluate());
            textBox2.Text = Convert.ToString(result);
            MessageBox.Show($"Result = {result}");
        }
    }
}
