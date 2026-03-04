namespace Temperature
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Fahrenheit(object sender, EventArgs e)
        {
            if (!double.TryParse(txtInput.Text, out double celsius))
            {
                MessageBox.Show("¬ведите число!");
                return;
            }

            double fahrenheit = ConvertFahrenheit(celsius);

            txtResult.Text = $"{celsius}∞C = {fahrenheit:F1}∞F";
        }

        private void Celsius(object sender, EventArgs e)
        {
            if (!double.TryParse(txtInput.Text, out double fahrenheit))
            {
                MessageBox.Show("¬ведите число!");
                return;
            }

            double celsius = ConvertCelsius(fahrenheit);

            txtResult.Text = $"{fahrenheit}∞F = {celsius:F1}∞C";
        }

        private double ConvertFahrenheit(double celsius)
        {
            return celsius * 9 / 5 + 32;
        }

        private double ConvertCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }

        private void Clear(object sender, EventArgs e)
        {
            txtInput.Clear();
            txtResult.Clear();
        }
    }
}