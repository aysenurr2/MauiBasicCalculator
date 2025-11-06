namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        private double _firstNumber = 0;
        
        private string _currentOperation = string.Empty;
       
        private bool _isSecondNumber = false;

        public MainPage()
        {
            InitializeComponent();
            InputEntry.Text = "0";
        }

        
        private void OperationButton_Clicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null)
                return;

            if (double.TryParse(InputEntry.Text, out double number))
            {
                _firstNumber = number;
                _currentOperation = button.Text;

                ResultLabel.Text = $"{_firstNumber} {_currentOperation}";

                InputEntry.Text = "";
                _isSecondNumber = true;
            }
            else
            {
                DisplayAlert("Hata", "Lütfen geçerli bir sayı girin.", "Tamam");
            }
        }

        
        private void EqualsButton_Clicked(object sender, EventArgs e)
        {
            if (!_isSecondNumber || string.IsNullOrEmpty(_currentOperation) || !double.TryParse(InputEntry.Text, out double secondNumber))
            {
                return;
            }

            double result = 0;
            bool operationSuccess = true;

            switch (_currentOperation)
            {
                case "+":
                    result = _firstNumber + secondNumber;
                    break;
                case "-":
                    result = _firstNumber - secondNumber;
                    break;
                case "*":
                    result = _firstNumber * secondNumber;
                    break;
                case "/":
                    if (secondNumber != 0)
                    {
                        result = _firstNumber / secondNumber;
                    }
                    else
                    {
                        DisplayAlert("Hata", "Sıfıra bölme yapılamaz.", "Tamam");
                        operationSuccess = false;
                    }
                    break;
                default:
                    operationSuccess = false;
                    break;
            }

            if (operationSuccess)
            {
                ResultLabel.Text = $"{_firstNumber} {_currentOperation} {secondNumber} =";
                InputEntry.Text = result.ToString();

                _firstNumber = result;
                _isSecondNumber = false;
                _currentOperation = string.Empty;
            }
        }

        
        private void ClearButton_Clicked(object sender, EventArgs e)
        {
            _firstNumber = 0;
            _currentOperation = string.Empty;
            _isSecondNumber = false;
            InputEntry.Text = "0";
            ResultLabel.Text = "0";
        }
    }

}
