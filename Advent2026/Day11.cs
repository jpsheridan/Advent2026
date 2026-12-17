using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using System.Collections.Concurrent;
using System.Diagnostics.Eventing.Reader;
using System.Collections.Specialized;
using System.ComponentModel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace AdventCode
{
    public class Day11 : DayClass
    {
        Dictionary<string, long> modPaths = new Dictionary<string, long>();
        Dictionary<string, long> modPathsWithDac = new Dictionary<string, long>();
        
        object o = new object();
        public override string Part1()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            StreamReader sr = new StreamReader("c:\\temp\\advent_2026\\advent_2026_" + this.GetType().Name + ".txt");

            string ln = "";
            List<string[]> inst = new List<string[]>();
            List<(long, long, long, long)> inst2 = new List<(long, long, long, long)>();
            while ((ln = sr.ReadLine()) != null)
            {
                string[] prog = new string[6];
                string[] p = ln.Split(' ');


                if (p[3] == "+")
                {
                    prog[0] = "ADD";
                }
                else
                {
                    prog[0] = "SUB";
                }
                prog[1] = p[2];
                prog[2] = p[4];
                if (ln.Contains("if"))
                {
                    prog[3] = p[7];
                    prog[4] = p[8];
                }

                inst.Add(prog);

                long v = 0;
                if (prog[1]== "acc")
                {
                    v = long.Parse(prog[2]);
                }
                else
                {
                    v = long.Parse(prog[1]);
                }
                long op = 0;
                long opval = 0;
                if (prog[3]== "<")
                {
                    op = -1;
                    opval = long.Parse(prog[4]);
                }
                else if (prog[3]== ">")
                {
                    op = 1;
                    opval = long.Parse(prog[4]);
                }
                int addsub = 0;
                if (prog[0]== "ADD")
                {
                    addsub = 1;
                }
                else
                {
                    addsub = -1;
                }
                inst2.Add((addsub, v, op, opval));
            }

            sr.Close();


            long acc = RunProg(inst2, 2026);


            sw.Stop();


            string ret = "Answer : " + acc.ToString();
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;
        }
        public override string Part2()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            //StreamReader sr = new StreamReader("c:\\temp\\advent_2026\\advent_2026_" + this.GetType().Name + "_test.txt");
            StreamReader sr = new StreamReader("c:\\temp\\advent_2026\\advent_2026_" + this.GetType().Name + ".txt");

            string ln = "";
            List<string[]> inst = new List<string[]>();
            List<(long, long, long, long)> inst2 = new List<(long, long, long, long)>();
            while ((ln = sr.ReadLine()) != null)
            {
                string[] prog = new string[6];
                string[] p = ln.Split(' ');


                if (p[3] == "+")
                {
                    prog[0] = "ADD";
                }
                else
                {
                    prog[0] = "SUB";
                }
                prog[1] = p[2];
                prog[2] = p[4];
                if (ln.Contains("if"))
                {
                    prog[3] = p[7];
                    prog[4] = p[8];
                }

                inst.Add(prog);

                long v = 0;
                if (prog[1] == "acc")
                {
                    v = long.Parse(prog[2]);
                }
                else
                {
                    v = long.Parse(prog[1]);
                }
                long op = 0;
                long opval = 0;
                if (prog[3] == "<")
                {
                    op = -1;
                    opval = long.Parse(prog[4]);
                }
                else if (prog[3] == ">")
                {
                    op = 1;
                    opval = long.Parse(prog[4]);
                }
                int addsub = 0;
                if (prog[0] == "ADD")
                {
                    addsub = 1;
                }
                else
                {
                    addsub = -1;
                }
                inst2.Add((addsub, v, op, opval));
            }

            sr.Close();

            long acc = RunProg3(inst2, 2026);


            sw.Stop();


            string ret = "Answer : " + acc.ToString();
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;


        }

        long RunProg(List<(long, long, long, long)> prog, long acc)
        {
            for (int i = 0; i < prog.Count; i++)
            {
                bool ok = false;
                if (prog[i].Item3 < 0)
                {
                    if (acc < prog[i].Item4)
                    {
                        ok = true;
                    }
                }
                else if (prog[i].Item3 > 0)
                {
                    if (acc > prog[i].Item4)
                    {
                        ok = true;
                    }
                }
                else
                {
                    ok = true;
                }
                if (ok)
                {
                    if (prog[i].Item1 > 0)
                    {
                        acc += prog[i].Item2;
                    }
                    else
                    {
                        acc = prog[i].Item2 - acc;
                    }
                }
                //Debug.WriteLine(acc.ToString());
            }


            return acc;

        }

        

        long RunProg3(List<(long, long, long, long)> prog, long acc)
        {

            HashSet<(long, long)> curval = new HashSet<(long, long)>();
            //List<string> l = new List<string>();

            curval.Add((acc, acc));

            for (int i = prog.Count - 1; i >= 0; i--)
            {
                HashSet<(long, long)> newval = new HashSet<(long, long)>();
                
                Parallel.ForEach(curval, v =>
                //foreach (var(s,e) in curval)
                {
                    long n1 = v.Item1;
                    long n2 = 0;
                    long n3 = 0;
                    long n4 = 0;

                    if (prog[i].Item3 != 0)
                    {
                        if (v.Item1 == v.Item2)
                        {
                            if (prog[i].Item1 == 1)
                            {
                                n2 = n1 - prog[i].Item2;
                            }
                            else
                            {
                                n2 = prog[i].Item2 - n1;
                            }

                            if (
                                (prog[i].Item3 > 0 && n1 <= prog[i].Item4)
                                || (prog[i].Item3 < 0 && n1 >= prog[i].Item4)
                                )
                            {
                                if (!newval.Contains((n1, n1)))
                                {
                                    lock (o)
                                        newval.Add((n1, n1));
                                }
                            }
                            
                            if ((prog[i].Item3 > 0 && n2 > prog[i].Item4)
                                || (prog[i].Item3 < 0 && n2 < prog[i].Item4))
                            {
                                if (!newval.Contains((n2, n2)))
                                {
                                    lock (o)
                                        newval.Add((n2, n2));
                                }
                            }
                        }
                        else
                        {
                            n3 = v.Item2;

                            if (prog[i].Item1 > 0)
                            {
                                n2 = n1 - prog[i].Item2;
                                n4 = n3 - prog[i].Item2;
                            }
                            else
                            {
                                n2 = prog[i].Item2 - n1;
                                n4 = prog[i].Item2 - n3;
                            }

                            // original range is all one side of comparison.
                            // adjusted range is all one side
                            // straddle  (even with = end?)

                            // original range is all non-move side of comparison.
                            if (
                                (prog[i].Item3 > 0 && n3 <= prog[i].Item4)
                                || (prog[i].Item3 < 0 && n1 >= prog[i].Item4)
                                )
                            {
                                if (!newval.Contains((n1, n3)))
                                {
                                    lock (o)
                                        newval.Add((n1, n3));
                                }
                            }
                            // adjusted range is all move side
                            if ((prog[i].Item3 > 0 && n2 > prog[i].Item4)
                                || (prog[i].Item3 < 0 && n4 < prog[i].Item4))
                            {
                                if (!newval.Contains((n2, n4)))
                                {
                                    lock (o)
                                        newval.Add((n2, n4));
                                }
                            }

                            // straddle  (even with = end?)
                            long i4 = prog[i].Item4;
                            if (prog[i].Item3 > 0 && n1 <= i4 && n3 >= i4)
                            {
                                n3 = i4+1;
                                if (!newval.Contains((n1, n3)))
                                {
                                    lock (o)
                                        newval.Add((n1, n3));
                                }
                            }


                            if (prog[i].Item3 > 0 && n2 <= prog[i].Item4 && n4 > prog[i].Item4)
                            {
                                n2 = prog[i].Item4+1 ;
                                if (!newval.Contains((n2, n4)))
                                {
                                    lock (o)
                                        newval.Add((n2, n4));
                                }
                            }

                            if (prog[i].Item3 < 0 && n1 <= i4 && n3 > i4)
                            {
                                n1 = i4;
                                if (!newval.Contains((n1, n3)))
                                {
                                    lock (o)
                                        newval.Add((n1, n3));
                                }
                            }


                            if (prog[i].Item3 < 0 && n2 < prog[i].Item4 && n4 >= prog[i].Item4)
                            {
                                n4 = prog[i].Item4-1;
                                if (!newval.Contains((n2, n4)))
                                {
                                lock (o)
                                    newval.Add((n2, n4));
                                }
                            }

                        }

                    }
                    else
                    {
                        if (prog[i].Item1 > 0)
                        {
                            n1 -= prog[i].Item2;
                            if (v.Item1 == v.Item2)
                            {
                                n2 = n1;
                            }
                            else
                            {
                                n2 = v.Item2 - prog[i].Item2;
                            }
                        }
                        else
                        {
                            n1 = prog[i].Item2 - n1;
                            if (v.Item1 == v.Item2)
                            {
                                n2 = n1;
                            }
                            else
                            {
                                n2 = prog[i].Item2 - v.Item2;
                            }
                        }
                        if (!newval.Contains((n1, n2)))
                        {
                            lock (o)
                                newval.Add((n1, n2));
                        }
                    }
                }
                );

                curval = CollapseRanges2(newval);
                //curval = new List<string>(newval);
                //curval.Sort();
                newval.Clear();
            }


            curval = CollapseRanges2(curval);

            return CountValues2(curval);

        }

        public static HashSet<(long, long)> CollapseRanges2(HashSet<(long, long)> items)
        {
            var parsed = new List<(long Start, long End)>();

            foreach (var (s,e) in items)
            {
                if (s==e)
                {
                    parsed.Add((s, e));
                }
                else
                {
                    parsed.Add((Math.Min(s, e), Math.Max(s, e)));
                }

            }
            
            var res = new HashSet<(long Start, long End)>();

            if (parsed.Count == 0)
            {
                return res;
            }

            parsed = parsed.OrderBy(p => p.Start).ThenBy(p => p.End).ToList();

            long start = parsed[0].Start;
            long end = parsed[0].End;

            foreach (var (s, e) in parsed.Skip(1))
            {
                if (s <= end + 1)
                {
                    end = Math.Max(end, e);
                }
                else
                {
                    res.Add((start, end));
                    start = s;
                    end = e;
                }
            }
            res.Add((start, end));

            return res;
        }

        public static List<string> CollapseRanges(List<string> items)
        {
            var parsed = new List<(long Start, long End)>();

            foreach (string i in items)
            {
                string[] p = i.Split('|');

                if (p.Length==1)
                {
                    long n = long.Parse(p[0]);
                    parsed.Add((n, n));
                }
                else
                {
                     if (p.Length==2)
                    {
                        long a = long.Parse(p[0]);
                        long b = long.Parse(p[1]);

                        parsed.Add((Math.Min(a, b), Math.Max(a, b)));
                    }
                    else
                    {
                        
                    }
                }

            }
            List<string> res= new List<string>();

            if (parsed.Count == 0)
            {
                return res;
            }

            parsed=parsed.OrderBy(p=>p.Start).ThenBy(p=>p.End).ToList();

            long start = parsed[0].Start;
            long end = parsed[0].End;

            foreach (var (s, e) in parsed.Skip(1))
            {
                if (s<= end+1)
                {
                    end = Math.Max(end, e);
                }
                else
                {
                    res.Add(FormatRange(start, end));
                    start = s;
                    end = e;
                }
            }
            res.Add(FormatRange(start, end));

            return res;
        }

        private static string FormatRange(long s, long e)
        {
            if (s == e)
            {
                return s.ToString();
            }
            else
            {
                return s.ToString() + "|" + e.ToString();
            }
            
        }

        long CountValues(List<string> values)
        {
            long sum = 0;
            foreach (string r in values)
            {
                string[] p = r.Split('|');

                
                if (p.Length==1)
                {
                    sum++;
                }
                else
                {

                    sum += long.Parse(p[1]) - long.Parse(p[0]) + 1;


                }
            }

            return sum;
        }


        long CountValues2(HashSet<(long, long)> values)
        {
            long sum = 0;
            foreach (var (s,e) in values)
            {
                sum += e - s + 1;
            }

            return sum;
        }

        bool ValInList(long v, List<string> values)
        {
            
            foreach (string r in values)
            {
                string[] p = r.Split('|');


                if (p.Length == 1)
                {
                    if (long.Parse(p[0])==v)
                    {
                        return true;
                    }
                }
                else
                {

                    if (v >= long.Parse(p[0]) && v <= long.Parse(p[1]))
                    {
                        return true;
                    }


                }
            }

            return false;
        }

        bool ValInList2(long v, List<(long, long)> values)
        {
            foreach (var (s, e)  in values)
            {

                    if (v >= s && v <= e)
                    {
                        return true;
                    }
            }

            return false;
        }
    }
}
