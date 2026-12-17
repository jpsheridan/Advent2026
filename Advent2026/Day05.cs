using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using System.Security.Cryptography;
using System.ComponentModel;
using System.Threading;
using System.Diagnostics.Eventing.Reader;

namespace AdventCode
{
    public class Day05 : DayClass
    {
        List<int> vals = new List<int>();
        public override string Part1()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            string inp = "[1->9] [*7] [oct] [0->9] [3] [bksp] [*9] [/2] [6]";
            string test = "[9] [*9] [/2] [1->9] [oct] [bksp]";


            string[] inst = inp.Split(' ');
            //string[] inst = test.Split(' ');


            for (int i = 0; i < inst.Length; i++)
            {
                RunProcess(inst, inst[i], 0, 0);
            }


            int tot = 0;
            vals.Sort();
            for (int i = 0; i < vals.Count; i++)
            {
                tot += vals[i];
                Debug.WriteLine(vals[i].ToString());
            }

            sw.Stop();
            string ret = "Answer : " + tot.ToString();
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;
        }

        public override string Part2()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            vals.Clear();
            string inp = "[1->9] [*7] [oct] [0->9] [3] [bksp] [*9] [/2] [6]";
            string test = "[9] [*9] [/2] [1->9] [oct] [bksp]";


            string[] inst = inp.Split(' ');
            //string[] inst = test.Split(' ');

            int num = 0;

            for (int i = 0; i < inst.Length; i++)
            {
                RunProcess2(inst, inst[i], 0, 0);
            }


            int tot = 0;
            vals.Sort();
            for (int i = 0; i < vals.Count; i++)
            {
                tot += vals[i];
                Debug.WriteLine(vals[i].ToString());
            }

            sw.Stop();
            string ret = "Answer : " + tot.ToString();
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;

        }

        void RunProcess(string[] inst, string thisinst, int press, int curval)
        {
            press++;
            if (press == 4)
            {
                return;
            }
            
            curval = ProcessInst(curval, thisinst);

            if (!vals.Contains(curval))
            {
                vals.Add(curval);
            }

            for (int i = 0; i < inst.Length; i++)
            {
                RunProcess(inst, inst[i], press, curval );
            }
            
        }

        void RunProcess2(string[] inst, string thisinst, int press, int curval)
        {
            press++;
            if (press == 50000)
            {
                return;
            }

            int newval = ProcessInst(curval, thisinst);
            if (newval == curval)
            {
                return;
            }
            if (!vals.Contains(newval))
            {
                vals.Add(newval);
            }
            else
            {
                return;
            }

            for (int i = 0; i < inst.Length; i++)
            {
                RunProcess2(inst, inst[i], press, newval);
            }

        }

        int ProcessInst(int num, string inst)
        {
            string a = num.ToString();
            string b = "";
            string c = "";

            if (inst.Substring(1, 1) == "*")
            {
                b = inst.Substring(2, 1);
                int k = int.Parse(a) * int.Parse(b);
                if (k > 10000)
                {
                    k = num;
                }
                return k;
            }

            if (inst.Substring(1, 1) == "/")
            {
                b = inst.Substring(2, 1);
                return int.Parse(a) / int.Parse(b);
            }


            if (inst == "[oct]")
            {
                int d = int.Parse(a);
                b = Convert.ToString(d, 8);
                if (int.Parse(b) < 10000)
                {
                    a = b;
                }
            }
            else if (inst == "[bksp]")
            {
                a = a.Substring(0, a.Length - 1);

                if (a=="")
                {
                    a = "0";
                }
            }
            else if (inst.Contains(">"))
            {
                b = inst.Substring(1, 1);
                c = inst.Substring(4, 1);
                a = a.Replace(b, c);
            }
            else
            {
                b = a + inst.Substring(1,1);
                if (int.Parse(b) < 10000)
                {
                    a = b;
                }
                
            }

            return int.Parse(a);
        }
    }
}
