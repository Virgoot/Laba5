using System;
using System.Windows.Forms;

namespace Lab6_WinForms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnGuessFunction_Click(object sender, EventArgs e)
        {
            GuessFunctionForm guessFunctionForm = new GuessFunctionForm();
            guessFunctionForm.Show();
        }

        private void btnArrayOperations_Click(object sender, EventArgs e)
        {
            ArrayForm arrayForm = new ArrayForm();
            arrayForm.Show();
        }

        private void btnGame_Click(object sender, EventArgs e)
        {
            GameForm gameForm = new GameForm();
            gameForm.Show();
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            AboutForm aboutForm = new AboutForm();
            aboutForm.Show();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
