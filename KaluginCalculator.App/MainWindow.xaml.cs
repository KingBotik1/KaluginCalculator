using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using KaluginCalculator.Logic;

namespace KaluginCalculator.App
{
    public partial class MainWindow : Window
    {
        private readonly Calculator _calculator = new Calculator();
        private double _firstNumber;
        private string _currentOperator = string.Empty;
        private bool _isNewEntry = true;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Digit_Click(object sender, RoutedEventArgs e)
        {
            string digit = ((Button)sender).Content.ToString()!;

            if (_isNewEntry || DisplayBox.Text == "0")
            {
                DisplayBox.Text = digit;
                _isNewEntry = false;
            }
            else
            {
                DisplayBox.Text += digit;
            }
        }

        private void Decimal_Click(object sender, RoutedEventArgs e)
        {
            string separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            if (_isNewEntry)
            {
                DisplayBox.Text = "0" + separator;
                _isNewEntry = false;
            }
            else if (!DisplayBox.Text.Contains(separator))
            {
                DisplayBox.Text += separator;
            }
        }

        private void Sign_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(DisplayBox.Text, out double number) && number != 0)
            {
                DisplayBox.Text = (-number).ToString();
            }
        }

        private void Operator_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(DisplayBox.Text, out double number))
            {
                _firstNumber = number;
                _currentOperator = ((Button)sender).Content.ToString()!;
                HistoryText.Text = $"{_firstNumber} {_currentOperator}";
                _isNewEntry = true;
            }
        }

        private void Equals_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentOperator)) return;
            if (!double.TryParse(DisplayBox.Text, out double secondNumber)) return;

            try
            {
                double result = _currentOperator switch
                {
                    "+" => _calculator.Add(_firstNumber, secondNumber),
                    "-" => _calculator.Subtract(_firstNumber, secondNumber),
                    "*" => _calculator.Multiply(_firstNumber, secondNumber),
                    "/" => _calculator.Divide(_firstNumber, secondNumber),
                    "^" => _calculator.Power(_firstNumber, secondNumber),
                    _ => secondNumber
                };

                HistoryText.Text = $"{_firstNumber} {_currentOperator} {secondNumber} =";
                DisplayBox.Text = result.ToString();
                _currentOperator = string.Empty;
                _isNewEntry = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка вычисления", MessageBoxButton.OK, MessageBoxImage.Error);
                Clear_Click(sender, e);
            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            DisplayBox.Text = "0";
            HistoryText.Text = string.Empty;
            _firstNumber = 0;
            _currentOperator = string.Empty;
            _isNewEntry = true;
        }

        private void Backspace_Click(object sender, RoutedEventArgs e)
        {
            if (_isNewEntry || DisplayBox.Text.Length <= 1)
            {
                DisplayBox.Text = "0";
                _isNewEntry = true;
            }
            else
            {
                DisplayBox.Text = DisplayBox.Text[..^1];
            }
        }
    }
}
