using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace AdventCode
{
    
    public class Day06:DayClass
    {
        public override string Part1()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            StreamReader sr = new StreamReader("c:\\temp\\advent_2026\\advent_2026_" + this.GetType().Name + ".txt");

            string ln = "";
            int sum = 0;

            while ((ln = sr.ReadLine()) != null)
            {

                //sum += StringMatch(ln);

            }


            sr.Close();

            sw.Stop();

            string ret = "Answer : " + sum.ToString();
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;
        }

        public override string Part2()
        {

            Stopwatch sw = new Stopwatch();
            sw.Start();
            StreamReader sr = new StreamReader("c:\\temp\\advent_2026\\advent_2026_" + this.GetType().Name + ".txt");

            string ln = "";
            int sum = 0;

            while ((ln = sr.ReadLine()) != null)
            {

                //sum += StringMatch(ln);

            }


            sr.Close();

            sw.Stop();

            string ret = "Answer : " + sum.ToString();
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;



        }
    }
}
