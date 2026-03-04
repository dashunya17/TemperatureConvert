namespace Temperature
{
    partial class Form1
    {
        private TextBox txtInput;
        private TextBox txtResult;
        private Button btnToFahrenheit;
        private Button btnToCelsius;
        private Button btnClear;
        private Label lblInput;
        private Label lblResult;

        private void InitializeComponent()
        {
            this.Text = "Термометр";
            this.Size = new Size(350, 250);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Ввод температуры
            lblInput = new Label();
            lblInput.Text = "Температура:";
            lblInput.Location = new Point(30, 30);
            lblInput.Size = new Size(80, 20);

            txtInput = new TextBox();
            txtInput.Location = new Point(120, 27);
            txtInput.Size = new Size(150, 20);

            // Кнопки конвертации
            btnToFahrenheit = new Button();
            btnToFahrenheit.Text = "в °F";
            btnToFahrenheit.Location = new Point(30, 70);
            btnToFahrenheit.Size = new Size(80, 30);
            btnToFahrenheit.Click += Fahrenheit;

            btnToCelsius = new Button();
            btnToCelsius.Text = "в °C";
            btnToCelsius.Location = new Point(120, 70);
            btnToCelsius.Size = new Size(80, 30);
            btnToCelsius.Click += Celsius;

            btnClear = new Button();
            btnClear.Text = "Очистить";
            btnClear.Location = new Point(210, 70);
            btnClear.Size = new Size(80, 30);
            btnClear.Click += Clear;

            // Результат
            lblResult = new Label();
            lblResult.Text = "Результат:";
            lblResult.Location = new Point(30, 120);
            lblResult.Size = new Size(80, 20);

            txtResult = new TextBox();
            txtResult.Location = new Point(30, 145);
            txtResult.Size = new Size(260, 20);
            txtResult.ReadOnly = true;

            // Добавляем все на форму
            this.Controls.Add(lblInput);
            this.Controls.Add(txtInput);
            this.Controls.Add(btnToFahrenheit);
            this.Controls.Add(btnToCelsius);
            this.Controls.Add(btnClear);
            this.Controls.Add(lblResult);
            this.Controls.Add(txtResult);
        }
    }
}