//using State = global::System.ValueTuple<int, int, int, int, int, int, int, int, int, int, int, int, int>;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;

namespace AdventCode
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            for (int i = 1; i <= 25; i++)
            {
                comboBox1.Items.Add("Day " + i.ToString() + " - Part 1");
                comboBox1.Items.Add("Day " + i.ToString() + " - Part 2");

            }
            int d = DateTime.Today.Day-1;
            comboBox1.SelectedIndex = d*2-8;
            //comboBox1.SelectedIndex = 46;

        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            DayClass day = new DayClass();

            string ret = "";
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                case 1:
                    day = new Day01();
                    break;
                case 2:
                case 3:
                    day = new Day02();
                    break;
                case 4:
                case 5:
                    day = new Day03();
                    break;
                case 6:
                case 7:
                    day = new Day04();
                    break;
                case 8:
                case 9:
                    day = new Day05();
                    break;
                case 10:
                case 11:
                    day = new Day06();
                    break;
                case 12:
                case 13:
                    day = new Day07();
                    break;
                case 14:
                case 15:
                    day = new Day08();
                    break;
                case 16:
                case 17:
                    day = new Day09();
                    break;
                case 18:
                case 19:
                    day = new Day10();
                    break;
                case 20:
                case 21:
                    day = new Day11();
                    break;
                case 22:
                case 23:
                    day = new Day12();
                    break;
                
            }

            string cr = Environment.NewLine;
            //if (comboBox1.SelectedIndex%2==0)
            //{
                ret = "Part1:" + cr + day.Part1();
            //}
            //else
            //{
                ret += cr+cr+ "Part 2: " + cr + day.Part2();
            //}

            textBox1.Text = ret;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
