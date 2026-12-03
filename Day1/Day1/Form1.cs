using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Day1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            Dictionary<long, long> myDictionary = new Dictionary<long, long>();
            foreach (string line in txtInput.Text.Trim().Split('\n'))
            {
                if (myDictionary.ContainsKey(long.Parse(line.Trim())))
                {
                    myDictionary[long.Parse(line.Trim())] += 1;
                }
                else {
                    myDictionary.Add(long.Parse(line.Trim()), 1);
                }
            }

            var top3 = (from n in myDictionary.ToList() orderby n.Value descending select n).Take(3).ToList();

            var bottom3 = (from n in myDictionary.ToList() orderby n.Value ascending select n).Take(3).ToList();

            var value = (top3[0].Key * top3[1].Key) * top3[2].Key;

            var value2 = (bottom3[0].Key * bottom3[1].Key) * bottom3[2].Key;

            txtSolution1.Text = "top3[0].Key = " + top3[0].Key + " top3[1].Key = " + top3[1].Key + " top3[2].Key = " + top3[2].Key + " answer =" + value.ToString();

            txtSolution2.Text = "bottom3[0].Key = " + bottom3[0].Key + " bottom3[1].Key = " + bottom3[1].Key + " bottom3[2].Key = " + bottom3[2].Key + " answer" + value.ToString();

        }

        private void txtSolution2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtSolution1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtInput_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
