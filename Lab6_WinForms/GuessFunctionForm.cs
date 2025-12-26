using System;
using System.Windows.Forms;

namespace Lab6_WinForms
{
    public partial class GuessFunctionForm : Form
    {
        private readonly FunctionCalculator _calculator;
        private readonly InputValidator _validator;
        private readonly GameTimer _timer;

        private double _correctAnswer;
        private int _attemptsLeft;

        public GuessFunctionForm()
        {
            InitializeComponent();
            _calculator = new FunctionCalculator();
            _validator = new InputValidator();
            _timer = new GameTimer();
        }

        private void GuessFunctionForm_Load(object sender, EventArgs e)
        {
            lblFormula.Text = $"Formula: {_calculator.GetFormula()}";
            txtGuess.Enabled = false;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!_validator.IsValidInt(txtAttempts.Text, out int attempts) || attempts <= 0)
            {
                MessageBox.Show("Please enter a valid number of attempts.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _attemptsLeft = attempts;
            lblResult.Text = $"Attempts left: {_attemptsLeft}";

            Random random = new Random();
            double x = random.NextDouble() * 10; // Generate a random x between 0 and 10
            txtX.Text = x.ToString("F2");
            _correctAnswer = _calculator.Calculate(x);

            txtGuess.Text = "";
            txtGuess.Enabled = true;
            btnGuess.Enabled = true;
            txtAttempts.Enabled = false;
            btnStart.Enabled = false;

            _timer.Start();
            lblTime.Text = "Time: 00:00";
        }

        private void btnGuess_Click(object sender, EventArgs e)
        {
            if (!_validator.IsValidDouble(txtGuess.Text, out double userGuess))
            {
                MessageBox.Show("Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _attemptsLeft--;

            if (Math.Abs(userGuess - _correctAnswer) < 0.01) // Check for correctness with a small tolerance
            {
                _timer.Stop();
                lblResult.Text = $"Correct! You guessed the answer in {_timer.GetElapsedTime()}.";
                EndGame();
            }
            else if (_attemptsLeft > 0)
            {
                string hint = userGuess < _correctAnswer ? "Too low." : "Too high.";
                lblResult.Text = $"{hint} Attempts left: {_attemptsLeft}";
            }
            else
            {
                _timer.Stop();
                lblResult.Text = $"Game over. The correct answer was {_correctAnswer:F2}.";
                EndGame();
            }

            lblTime.Text = $"Time: {_timer.GetElapsedTime()}";
        }

        private void EndGame()
        {
            txtGuess.Enabled = false;
            btnGuess.Enabled = false;
            txtAttempts.Enabled = true;
            btnStart.Enabled = true;
        }
    }
}
