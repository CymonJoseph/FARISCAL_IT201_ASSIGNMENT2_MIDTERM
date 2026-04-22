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
    public partial class Notes_or_Journal_Form : Form
    {
        public Notes_or_Journal_Form()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                    throw new Exception("Note cannot be empty.");

                listBox1.Items.Add($"{DateTime.Now:MM/dd/yyyy hh:mm tt} - {textBox1.Text}");

                textBox1.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Input Error");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }
    }
}
