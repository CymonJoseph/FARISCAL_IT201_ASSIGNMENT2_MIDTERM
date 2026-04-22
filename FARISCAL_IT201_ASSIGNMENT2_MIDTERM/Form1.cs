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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            IsMdiContainer = true;
        }

        private void OpenChild(Form childForm)
        {
            foreach (Form form in this.MdiChildren)
            {
                if (form.GetType() == childForm.GetType())
                {
                    form.Activate();
                    return;
                }
            }

            childForm.MdiParent = this;
            childForm.Show();
        }

        private void toolStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dailyPlannerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild(new Daily_Planner_Form());
        }

        private void habitTrackerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild(new Habit_Tracker_Form());
        }

        private void notesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild(new Notes_or_Journal_Form());
        }

        private void focusTimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild(new Focus_Timer_Form());
        }

        private void exutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild(new About());
        }
    }
}
