using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Calculator : Form
    {
        private decimal storedValue = 0;
        private string currentOperator = "";

        private bool hasStoredValue = false;
        private bool shouldClearDisplay = true;
        private bool isResultDisplayed = false;
        private bool hasError = false;

        private Label historyLabel;
        private Panel displayPanel;

        private readonly Color normalColor = Color.Black;
        private readonly Color errorColor = Color.Red;
        private readonly Color historyColor = Color.Gray;

        public Calculator()
        {
            InitializeComponent();

            SetupDisplay();
            SetupButtonEvents();
            ClearCalculator();
        }

        private void SetupDisplay()
        {
            Control oldParent = resultarea.Parent;
            Rectangle oldBounds = resultarea.Bounds;
            int oldIndex = oldParent.Controls.GetChildIndex(resultarea);

            oldParent.Controls.Remove(resultarea);

            displayPanel = new Panel();
            displayPanel.Bounds = oldBounds;
            displayPanel.BackColor = resultarea.BackColor;
            displayPanel.Anchor = resultarea.Anchor;
            displayPanel.Padding = new Padding(10, 4, 10, 4);

            oldParent.Controls.Add(displayPanel);
            oldParent.Controls.SetChildIndex(displayPanel, oldIndex);

            historyLabel = new Label();
            historyLabel.Text = "";
            historyLabel.TextAlign = ContentAlignment.MiddleRight;
            historyLabel.ForeColor = historyColor;
            historyLabel.BackColor = displayPanel.BackColor;
            historyLabel.AutoSize = false;

            historyLabel.Font = new Font(
                resultarea.Font.FontFamily,
                Math.Max(8f, resultarea.Font.Size * 0.55f),
                FontStyle.Regular
            );

            resultarea.ReadOnly = true;
            resultarea.TextAlign = HorizontalAlignment.Right;
            resultarea.BorderStyle = BorderStyle.None;
            resultarea.ForeColor = normalColor;
            resultarea.BackColor = displayPanel.BackColor;
            resultarea.TabStop = false;
            resultarea.Multiline = false;
            resultarea.WordWrap = false;
            resultarea.ScrollBars = ScrollBars.None;
            resultarea.Margin = new Padding(0);

            displayPanel.Controls.Add(historyLabel);
            displayPanel.Controls.Add(resultarea);

            displayPanel.Resize += DisplayPanel_Resize;
            resultarea.TextChanged += Resultarea_TextChanged;

            UpdateDisplayLayout();
        }

        private void DisplayPanel_Resize(object sender, EventArgs e)
        {
            UpdateDisplayLayout();
        }

        private void Resultarea_TextChanged(object sender, EventArgs e)
        {
            AdjustResultFont();
        }

        private void UpdateDisplayLayout()
        {
            if (displayPanel == null || historyLabel == null || resultarea == null)
            {
                return;
            }

            int left = displayPanel.Padding.Left;
            int top = displayPanel.Padding.Top;
            int width = Math.Max(10, displayPanel.ClientSize.Width - displayPanel.Padding.Left - displayPanel.Padding.Right);
            int height = Math.Max(10, displayPanel.ClientSize.Height - displayPanel.Padding.Top - displayPanel.Padding.Bottom);

            int historyHeight = Math.Max(18, height / 3);
            int resultHeight = Math.Max(24, height - historyHeight);

            historyLabel.SetBounds(left, top, width, historyHeight);
            resultarea.SetBounds(left, top + historyHeight, width, resultHeight);

            AdjustResultFont();
        }

        private void AdjustResultFont()
        {
            if (resultarea == null)
            {
                return;
            }

            float baseSize = 22f;
            float minSize = 10f;

            if (displayPanel != null)
            {
                int displayHeight = Math.Max(1, resultarea.Height);
                baseSize = Math.Max(14f, Math.Min(26f, displayHeight * 0.55f));
            }

            string text = resultarea.Text;

            if (string.IsNullOrEmpty(text))
            {
                text = "0";
            }

            using (Graphics graphics = resultarea.CreateGraphics())
            {
                float fontSize = baseSize;

                while (fontSize > minSize)
                {
                    using (Font testFont = new Font(resultarea.Font.FontFamily, fontSize, FontStyle.Bold))
                    {
                        SizeF textSize = graphics.MeasureString(text, testFont);

                        if (textSize.Width <= resultarea.Width - 6 && textSize.Height <= resultarea.Height + 6)
                        {
                            break;
                        }
                    }

                    fontSize -= 1f;
                }

                Font oldFont = resultarea.Font;
                resultarea.Font = new Font(resultarea.Font.FontFamily, fontSize, FontStyle.Bold);
                oldFont.Dispose();
            }
        }

        private void SetupButtonEvents()
        {
            btn0.Click -= NumberButton_Click;
            btn1.Click -= NumberButton_Click;
            btn2.Click -= NumberButton_Click;
            btn3.Click -= NumberButton_Click;
            btn4.Click -= NumberButton_Click;
            btn5.Click -= NumberButton_Click;
            btn6.Click -= NumberButton_Click;
            btn7.Click -= NumberButton_Click;
            btn8.Click -= NumberButton_Click;
            btn9.Click -= NumberButton_Click;

            btnadd.Click -= OperatorButton_Click;
            btnmin.Click -= OperatorButton_Click;
            btnmul.Click -= OperatorButton_Click;
            btndiv.Click -= OperatorButton_Click;

            btnequal.Click -= EqualButton_Click;
            btnclear.Click -= ClearButton_Click;
            btnerase.Click -= EraseButton_Click;
            btndec.Click -= DecimalButton_Click;
            btnpercent.Click -= PercentButton_Click;
            btnpi.Click -= PiButton_Click;

            btn0.Click += NumberButton_Click;
            btn1.Click += NumberButton_Click;
            btn2.Click += NumberButton_Click;
            btn3.Click += NumberButton_Click;
            btn4.Click += NumberButton_Click;
            btn5.Click += NumberButton_Click;
            btn6.Click += NumberButton_Click;
            btn7.Click += NumberButton_Click;
            btn8.Click += NumberButton_Click;
            btn9.Click += NumberButton_Click;

            btnadd.Click += OperatorButton_Click;
            btnmin.Click += OperatorButton_Click;
            btnmul.Click += OperatorButton_Click;
            btndiv.Click += OperatorButton_Click;

            btnequal.Click += EqualButton_Click;
            btnclear.Click += ClearButton_Click;
            btnerase.Click += EraseButton_Click;
            btndec.Click += DecimalButton_Click;
            btnpercent.Click += PercentButton_Click;
            btnpi.Click += PiButton_Click;
        }

        private void NumberButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
            {
                return;
            }

            if (hasError)
            {
                ClearCalculator();
            }

            string number = button.Text;
            resultarea.ForeColor = normalColor;

            if (isResultDisplayed)
            {
                StartNewCalculation(number);
                return;
            }

            if (shouldClearDisplay || resultarea.Text == "0")
            {
                resultarea.Text = number;
                shouldClearDisplay = false;
            }
            else
            {
                resultarea.Text += number;
            }
        }

        private void DecimalButton_Click(object sender, EventArgs e)
        {
            if (hasError)
            {
                ClearCalculator();
            }

            resultarea.ForeColor = normalColor;

            if (isResultDisplayed)
            {
                StartNewCalculation("0.");
                return;
            }

            if (shouldClearDisplay)
            {
                resultarea.Text = "0.";
                shouldClearDisplay = false;
                return;
            }

            if (!resultarea.Text.Contains("."))
            {
                resultarea.Text += ".";
            }
        }

        private void PiButton_Click(object sender, EventArgs e)
        {
            if (hasError)
            {
                ClearCalculator();
            }

            string piValue = FormatNumber((decimal)Math.PI);

            resultarea.ForeColor = normalColor;

            if (isResultDisplayed)
            {
                StartNewCalculation(piValue);
                return;
            }

            resultarea.Text = piValue;
            shouldClearDisplay = false;
            isResultDisplayed = false;
        }

        private void PercentButton_Click(object sender, EventArgs e)
        {
            if (hasError)
            {
                return;
            }

            decimal currentNumber;

            if (!decimal.TryParse(resultarea.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out currentNumber))
            {
                ShowError("Error");
                return;
            }

            decimal percentValue;

            if (hasStoredValue && currentOperator != "")
            {
                if (currentOperator == "+" || currentOperator == "-")
                {
                    percentValue = storedValue * (currentNumber / 100);
                }
                else
                {
                    percentValue = currentNumber / 100;
                }
            }
            else
            {
                percentValue = currentNumber / 100;
            }

            resultarea.Text = FormatNumber(percentValue);
            shouldClearDisplay = false;
        }

        private void EraseButton_Click(object sender, EventArgs e)
        {
            if (hasError)
            {
                ClearCalculator();
                return;
            }

            if (isResultDisplayed || shouldClearDisplay)
            {
                resultarea.Text = "0";
                shouldClearDisplay = true;
                return;
            }

            if (resultarea.Text.Length > 1)
            {
                resultarea.Text = resultarea.Text.Substring(0, resultarea.Text.Length - 1);
            }
            else
            {
                resultarea.Text = "0";
                shouldClearDisplay = true;
            }
        }

        private void OperatorButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;

            if (button == null || hasError)
            {
                return;
            }

            string selectedOperator = GetOperator(button);

            decimal currentNumber;

            if (!decimal.TryParse(resultarea.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out currentNumber))
            {
                ShowError("Error");
                return;
            }

            if (!hasStoredValue)
            {
                storedValue = currentNumber;
                hasStoredValue = true;
            }
            else if (!shouldClearDisplay)
            {
                bool success = Calculate(currentNumber);

                if (!success)
                {
                    return;
                }
            }

            currentOperator = selectedOperator;
            shouldClearDisplay = true;
            isResultDisplayed = false;

            historyLabel.Text = FormatNumber(storedValue) + " " + GetDisplayOperator(currentOperator);
            resultarea.Text = FormatNumber(storedValue);
        }

        private void EqualButton_Click(object sender, EventArgs e)
        {
            if (hasError)
            {
                return;
            }

            if (currentOperator == "" || !hasStoredValue)
            {
                return;
            }

            if (shouldClearDisplay)
            {
                return;
            }

            decimal currentNumber;

            if (!decimal.TryParse(resultarea.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out currentNumber))
            {
                ShowError("Error");
                return;
            }

            string fullOperation =
                FormatNumber(storedValue) + " " +
                GetDisplayOperator(currentOperator) + " " +
                FormatNumber(currentNumber) + " =";

            bool success = Calculate(currentNumber);

            if (!success)
            {
                return;
            }

            historyLabel.Text = fullOperation;

            currentOperator = "";
            shouldClearDisplay = true;
            isResultDisplayed = true;
            hasStoredValue = true;
        }

        private bool Calculate(decimal secondNumber)
        {
            decimal answer = 0;

            if (currentOperator == "+")
            {
                answer = storedValue + secondNumber;
            }
            else if (currentOperator == "-")
            {
                answer = storedValue - secondNumber;
            }
            else if (currentOperator == "*")
            {
                answer = storedValue * secondNumber;
            }
            else if (currentOperator == "/")
            {
                if (secondNumber == 0)
                {
                    ShowError("Undefined");
                    return false;
                }

                answer = storedValue / secondNumber;
            }
            else
            {
                return false;
            }

            storedValue = answer;
            resultarea.ForeColor = normalColor;
            resultarea.Text = FormatNumber(answer);
            shouldClearDisplay = true;

            return true;
        }

        private void StartNewCalculation(string value)
        {
            resultarea.Text = value;
            historyLabel.Text = "";

            storedValue = 0;
            currentOperator = "";
            hasStoredValue = false;
            shouldClearDisplay = false;
            isResultDisplayed = false;
            hasError = false;
        }

        private string GetOperator(Button button)
        {
            if (button == btnadd)
            {
                return "+";
            }

            if (button == btnmin)
            {
                return "-";
            }

            if (button == btnmul)
            {
                return "*";
            }

            if (button == btndiv)
            {
                return "/";
            }

            return "";
        }

        private string GetDisplayOperator(string op)
        {
            if (op == "+")
            {
                return "+";
            }

            if (op == "-")
            {
                return "-";
            }

            if (op == "*")
            {
                return "×";
            }

            if (op == "/")
            {
                return "÷";
            }

            return "";
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearCalculator();
        }

        private void ClearCalculator()
        {
            storedValue = 0;
            currentOperator = "";
            hasStoredValue = false;
            shouldClearDisplay = true;
            isResultDisplayed = false;
            hasError = false;

            resultarea.ForeColor = normalColor;
            resultarea.Text = "0";

            if (historyLabel != null)
            {
                historyLabel.Text = "";
            }
        }

        private void ShowError(string message)
        {
            resultarea.ForeColor = errorColor;
            resultarea.Text = message;

            if (historyLabel != null)
            {
                historyLabel.Text = "";
            }

            storedValue = 0;
            currentOperator = "";
            hasStoredValue = false;
            shouldClearDisplay = true;
            isResultDisplayed = false;
            hasError = true;
        }

        private string FormatNumber(decimal number)
        {
            if (number == Math.Truncate(number))
            {
                return number.ToString("0", CultureInfo.InvariantCulture);
            }

            return number.ToString("0.##########", CultureInfo.InvariantCulture);
        }

        private void Calculator_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}