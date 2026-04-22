using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace FARISCAL_IT201_ASSIGNMENT2_MIDTERM
{
    public partial class Focus_Timer_Form : Form
    {
        int timeLeft;

        public Focus_Timer_Form()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(textBox1.Text, out timeLeft))
                    throw new Exception("Please enter a valid number.");

                if (timeLeft <= 0)
                    throw new Exception("Time must be greater than 0.");

                timeLeft *= 60; // convert minutes to seconds
                timer1.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Input Error");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (timeLeft > 0)
            {
                timeLeft--;

                TimeSpan t = TimeSpan.FromSeconds(timeLeft);
                label1.Text = t.ToString(@"mm\:ss"); // change label1 to your label name
            }
            else
            {
                timer1.Stop();
                MessageBox.Show("Time's up!");
            }
        }
    }
}
