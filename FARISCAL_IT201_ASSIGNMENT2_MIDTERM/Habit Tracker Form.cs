using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FARISCAL_IT201_ASSIGNMENT2_MIDTERM
{
    public partial class Habit_Tracker_Form : Form
    {
        public Habit_Tracker_Form()
        {
            InitializeComponent();
        }

        private void Habit_Tracker_Form_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                    throw new Exception("Habit cannot be empty.");

                listBox1.Items.Add($"{textBox1.Text} - Not Done");

                textBox1.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Input Error");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a habit.");
                return;
            }

            string selected = listBox1.SelectedItem.ToString();

            if (selected.Contains("Done"))
            {
                MessageBox.Show("Already marked as done.");
                return;
            }

            listBox1.Items[listBox1.SelectedIndex] = selected.Replace("Not Done", "Done");
        }
    }
}
