using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdventOfCodeUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        }
        
        private int selectedDay = 0;
        private Days.Day1 day1 = new Days.Day1();
        private Days.Day2 day2 = new Days.Day2();
        private Days.Day3 day3 = new Days.Day3();
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedDay = comboBox1.SelectedIndex + 1;
            ;
            switch (selectedDay)
            {
                case 1:
                    txtInput.Text = day1.showInput();
                    break;
                case 2:
                    txtInput.Text = day2.showInput();
                    break;
                case 3: 
                    txtInput.Text = day3.showInput();
                    break;
                default:
                    txtInput.Text = "Not implemented yet!!!";
                    break;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            switch (selectedDay)
            {
                case 1:
                    txtSolution1.Text = day1.runSolutionOne();
                    txtSolution2.Text = day1.runSolutionTwo();
                    break;
                case 2:
                    txtSolution1.Text = day2.runSolutionOne();
                    txtSolution2.Text = day2.runSolutionTwo();
                    break;
                case 3:
                    txtSolution1.Text = day3.runSolutionOne();
                    txtSolution2.Text = day3.runSolutionTwo();
                    break;
                default:
                    txtInput.Text = "Not implemented yet!!!";
                    break;



            }
        }
    }
}
