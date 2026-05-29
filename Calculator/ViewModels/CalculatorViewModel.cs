using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CalculatorWPF.Commands;

namespace CalculatorWPF.ViewModels
{
    public class CalculatorViewModel : INotifyPropertyChanged
    {
        private string _display = "0";
        private string _previousInput = "";
        private string _currentOperation = "";
        private bool _isNewEntry = true;
        private bool _isErrorState = false;

        public string Display
        {
            get => _display;
            set
            {
                _display = value;
                OnPropertyChanged();
            }
        }

        public ICommand DigitCommand { get; }
        public ICommand OperationCommand { get; }
        public ICommand CalculateCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand DecimalCommand { get; }
        public ICommand ToggleSignCommand { get; }
        public ICommand PercentCommand { get; }

        public CalculatorViewModel()
        {
            DigitCommand = new RelayCommand(AddDigit);
            OperationCommand = new RelayCommand(SetOperation);
            CalculateCommand = new RelayCommand(Calculate);
            ClearCommand = new RelayCommand(Clear);
            DecimalCommand = new RelayCommand(AddDecimal);
            ToggleSignCommand = new RelayCommand(ToggleSign);
            PercentCommand = new RelayCommand(CalculatePercent);
        }

        private void AddDigit(object? parameter)
        {
            if (_isErrorState) Clear(null);

            string digit = parameter?.ToString() ?? "";
            if (_isNewEntry)
            {
                Display = digit;
                _isNewEntry = false;
            }
            else
            {
                Display += digit;
            }
        }

        private void AddDecimal(object? parameter)
        {
            if (_isErrorState) Clear(null);

            if (_isNewEntry)
            {
                Display = "0,";
                _isNewEntry = false;
            }
            else if (!Display.Contains(","))
            {
                Display += ",";
            }
        }

        private void SetOperation(object? parameter)
        {
            if (_isErrorState) return;

            if (!string.IsNullOrEmpty(_currentOperation) && !_isNewEntry)
            {
                Calculate(null);
            }

            _currentOperation = parameter?.ToString() ?? "";
            _previousInput = Display;
            _isNewEntry = true;
        }

        private void Calculate(object? parameter)
        {
            if (string.IsNullOrEmpty(_currentOperation) || _isNewEntry || _isErrorState) return;

            double num1 = double.Parse(_previousInput);
            double num2 = double.Parse(Display);
            double result = 0;

            switch (_currentOperation)
            {
                case "+": result = num1 + num2; break;
                case "−": result = num1 - num2; break;
                case "×": result = num1 * num2; break;
                case "÷":
                    if (num2 == 0)
                    {
                        Display = "Деление на ноль невозможно";
                        _isErrorState = true;
                        _isNewEntry = true;
                        return;
                    }
                    result = num1 / num2;
                    break;
            }

            string expression = $"{_previousInput} {_currentOperation} {num2}";
            Display = result.ToString();
            _isNewEntry = true;
            _currentOperation = "";
            _previousInput = "";

            LogHistory(expression, Display);
        }

        private void LogHistory(string expression, string result)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
                string logLine = $"[{timestamp}] {expression} = {result}{Environment.NewLine}";
                File.AppendAllText("calculator_history.txt", logLine);
            }
            catch { }
        }

        private void Clear(object? parameter)
        {
            Display = "0";
            _previousInput = "";
            _currentOperation = "";
            _isNewEntry = true;
            _isErrorState = false;
        }

        private void ToggleSign(object? parameter)
        {
            if (_isErrorState || Display == "0") return;

            if (Display.StartsWith("-"))
                Display = Display.Substring(1);
            else
                Display = "-" + Display;
        }

        private void CalculatePercent(object? parameter)
        {
            if (_isErrorState || string.IsNullOrEmpty(_previousInput)) return;

            double num1 = double.Parse(_previousInput);
            double current = double.Parse(Display);
            Display = (num1 * current / 100).ToString();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}