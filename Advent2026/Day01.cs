using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using System.Security.Cryptography;

namespace AdventCode
{
    public class Day01:DayClass
    {
        public override string Part1()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            StreamReader sr = new StreamReader("c:\\temp\\advent_2026\\advent_2026_" + this.GetType().Name + ".txt");

            string ln = "";
            

            List<string>dir = new List<string>();   

            while ((ln = sr.ReadLine()) != null)
            {
                dir.Add(ln);
            }

            sw.Stop();
            sr.Close();

            int c = MoveSafe(50, dir);

            string ret = "Answer : " + c.ToString();
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;
        }

        public override string Part2()
        {

            Stopwatch sw = new Stopwatch();
            sw.Start();
            StreamReader sr = new StreamReader("c:\\temp\\advent_2026\\advent_2026_" + this.GetType().Name + ".txt");

            string ln = "";

            List<string> dir = new List<string>();

            while ((ln = sr.ReadLine()) != null)
            {
                dir.Add(ln);
            }

            sw.Stop();
            sr.Close();

            int c = MoveSafeP2(50, dir);

            string ret = "Answer : " + c.ToString();
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;

        }

        int MoveSafe(int startpos, List<string> dir)
        {
            int c = 0;

            int curpos = startpos;
            foreach (string d in dir)
            {
                int num = int.Parse(d.Substring(1, d.Length-1));
                if (d.StartsWith("R"))
                {
                    curpos += num;
                }
                else
                {
                    curpos -= num;
                    if (curpos < 0)
                    {
                        curpos += 100;
                    }

                }

                curpos %= 100;
                if (curpos == 0)
                {
                    c++;
                }
                

            }
            return c;
        }

        int MoveSafeP2(int startpos, List<string> dir)
        {
            int c = 0;

            int curpos = startpos;
            foreach (string d in dir)
            {
                int num = int.Parse(d.Substring(1, d.Length - 1));

                if (d.StartsWith("R"))
                {
                    curpos += num;

                    if (curpos > 99)
                    {
                        c += curpos / 100;
                        curpos %= 100;
                    }
                }
                else
                {
                    if (curpos == 0)
                    {
                        curpos = 100;
                    }
                    curpos -= num;
                    if (curpos == 0)
                    {
                        c++;
                    }
                    else if (curpos < 0)
                    {
                        while (curpos < 0)
                        {
                            c++;
                            curpos += 100;
                        }
                        
                        if (curpos == 0)
                        {
                            c++;
                        }
                    }

                }




            }
            return c;
        }

    }
}
