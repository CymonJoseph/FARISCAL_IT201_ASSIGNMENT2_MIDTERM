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
    public partial class Daily_Planner_Form : Form
    {
        public Daily_Planner_Form()
        {
            InitializeComponent();
        }

        private void Daily_Planner_Form_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                    throw new Exception("Task cannot be empty.");

                if (comboBox1.SelectedIndex == -1)
                    throw new Exception("Please select priority.");

                listBox1.Items.Add($"{textBox1.Text} - {comboBox1.SelectedItem}");

                textBox1.Clear();
                comboBox1.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Input Error");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            comboBox1.SelectedIndex = -1;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
