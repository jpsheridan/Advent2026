using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
using System.Runtime.CompilerServices;

namespace AdventCode
{
    public class Day07 : DayClass
    {
        List<long> splitpos = new List<long>();
        Dictionary<long, long> splitpos2 = new Dictionary<long, long>();
        long modsplits = 0;
        public override string Part1()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            StreamReader sr = new StreamReader("c:\\temp\\advent_2026\\advent_2026_" + this.GetType().Name + ".txt");

            string ln = "";
            int sum = 0;

            Dictionary<string, string> inst = new Dictionary<string, string>();

            while ((ln = sr.ReadLine()) != null)
            {
                ln = ln.Replace(" is ", "&");
                string[] s = ln.Split('&');

                inst[s[0]] = s[1];

            }

            sr.Close();


            string pos = GetPos("SHOVEL", inst);

            sw.Stop();

            string ret = "Answer : " + pos;
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;
        }

        public override string Part2()
        {
            // done in python using z3 to solve equations defined in input.

            Stopwatch sw = new Stopwatch();
            sw.Start();
            StreamReader sr = new StreamReader("c:\\temp\\advent_2026\\advent_2026_" + this.GetType().Name + ".txt");

            string ln = "";
            
            Dictionary<string, string> inst = new Dictionary<string, string>();

            while ((ln = sr.ReadLine()) != null)
            {
                ln = ln.Replace(" is ", "&");
                string[] s = ln.Split('&');

                inst[s[0]] = s[1];

            }

            sr.Close();

            string pos = GetPos("SHOVEL", inst);

            sw.Stop();

            string ret = "Answer : " + pos;
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;
            //X (WFFG) = (11489, 10361).

        }

        string GetPos(string name, Dictionary<string, string> inst)
        {
            string n = inst[name];
            string ret = "";
            if (n.StartsWith("at"))
            {
                Debug.WriteLine(name + ": " + n.Substring(3, n.Length - 3));
                return n.Substring(3, n.Length - 3);
            }
            else if (n.Contains("from"))
            {
                string t = n.Replace(" from ", "&");
                string[] i1 = t.Split('&');
                string[] i2 = i1[0].Split(',');
                
                int x1 = int.Parse(i2[0]);
                int y1 = int.Parse(i2[1]);

                string l = GetPos(i1[1], inst);

                string[] i3 = l.Split(',');

                int x2 = int.Parse(i3[0]);
                int y2 = int.Parse(i3[1]);

                Debug.WriteLine(name + ": " + (x1 + x2).ToString() + "," + (y1 + y2).ToString());
                ret = (x1 + x2).ToString() + "," + (y1 + y2).ToString();

            }
            else if (n.Contains("between"))
            {
                string t = n.Replace("between ", "");
                t = t.Replace(" and ", ",");
                string[] i1 = t.Split(',');

                string s1 = GetPos(i1[0], inst);
                string s2 = GetPos(i1[1], inst);

                string[] i2 = s1.Split(',');
                string[] i3 = s2.Split(',');

                int x1 = int.Parse(i2[0]);
                int y1 = int.Parse(i2[1]);

                int x2 = int.Parse(i3[0]);
                int y2 = int.Parse(i3[1]);

                int p1 = ((x1 + x2) / 2);
                int p2 = ((y1 + y2) / 2);
                ret = p1.ToString() + "," + p2.ToString();

            }

            return ret;
        }

    }
}
