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
            foreach (string line in textBox1.Text.Trim().Split('\n'))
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
            
            var value = (top3[0].Key * top3[1].Key) * top3[2].Key;

            textBox2.Text = "top3[0].Key = " + top3[0].Key + " top3[1].Key = " + top3[1].Key + " top3[2].Key = " + top3[2].Key + " " + value.ToString();


        }

        
    }
}
