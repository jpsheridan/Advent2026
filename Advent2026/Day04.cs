using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms.VisualStyles;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace AdventCode
{
    public class Day04 : DayClass
    {
        int maxl = 2;
        int minl = 17;
        public override string Part1()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            StreamReader sr = new StreamReader("c:\\temp\\advent_2026\\advent_2026_" + this.GetType().Name + ".txt");

            string ln = "";
            int sum = 0;

            while ((ln = sr.ReadLine()) != null)
            {

                sum += StringMatch(ln);
 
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
            string a = "";
            while ((ln = sr.ReadLine()) != null)
            {
                a += ln;
                
            }

            // if we split the string into chunks then there
            for (int i = 2; i< a.Length; i++)
            {
                bool match = true;
                for (int j = 1; j < (a.Length/i); j++)
                {
                    string x1 = a.Substring(0, i);
                    string y1 = a.Substring(i * j, i);

                    for (int k = 0; k < i; k++)
                    {
                        string x2 = x1.Substring(k, 1);
                        string y2 = y1.Substring(k, 1);

                        if (x2 != "?" &&  y2 !="?" && x2!=y2)
                        {
                            match = false;
                            break;
                        }
                    }
                    if (!match)
                    {
                        break;
                    }
                }
                if (match)
                {
                    sum = i;
                    break;
                }
            }

            //sum += StringMatch(a);

            sr.Close();

            sw.Stop();

            string ret = "Answer : " + sum.ToString();
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;

        }

        int StringMatch(string ln)
        {
            string s = ln.Replace("?", "");
            if (s == "" || s.Length == 1)
            {
                return 1;
            }

            List<string> l = new List<string>();
            for (int i = 0; i < s.Length; i++)
            {
                string a = s.Substring(i, 1);
                if (!l.Contains(a))
                {
                    l.Add(a);
                }
            }
            if (l.Count == 1)
            {
                return 1;
            }
            if (ln.Length == 2)
            {
                return 2;
            }


            if (l.Count > maxl)
            {
                maxl = l.Count;
            }

            minl = ln.Length;

            for (int i = l.Count; i < ln.Length; i++)
            {
                bool match = true;
                
                for (int j = 0; j < i;j++)
                {
                    string g = "";
                    for (int k = j; k < ln.Length;k+=i)
                    {
                        string f = ln.Substring(k, 1);
                        if (f != "?")
                        {
                            if (g=="")
                            {
                                g = f;
                            }
                            else if (g!=f)
                            {
                                match = false;
                                break;
                            }
                        }
                    }
                    if (!match)
                    {
                        break;
                    }
                }

                if (match)
                {
                    minl = i;
                    break;
                }
            }

            return minl;
            //int v1 = minl;

            //minl = ln.Length;
            //minl = Math.Min(ln.Length, 16);
            //if (minl > 10)
            //{
            //    s = buildstring2(ln, l, "");
            //}
            //else
            //{
            //s = buildstring(ln, l, "");
            //}

            //if (minl != v1)
            //{
                //int abc = 0;
            //}

            //return minl;
            //for (int i = 0; i < ln.Length; i++)
            //{
            //    string a = ln.Substring(i, 1);
            //    bool got1 = false;
            //    if (a!= "?")
            //    {
            //        if (!got1)
            //        {
            //            got1 = true;
            //        }
            //    }
            //}

            // Debug.WriteLine(ln);
            //return 0;
        }

        string buildstring(string ln, List<string> l, string cur)
        {
            int pos = 0;
            for (int i = 0; i < l.Count; i++)
            {
                pos = 0;
                string n = cur + l[i];

                if (n.Length > minl)
                {
                    return "";
                }

                if (n.Length > 1)
                {
                    string t = "";
                    while (t.Length < ln.Length)
                    {
                        t += n;
                    }
                    bool match = true;
                    
                    for (int j = 0; j < ln.Length; j++)
                    {
                        if (ln.Substring(j, 1) != "?")
                        {
                            if (t.Substring(j, 1) != ln.Substring(j, 1))
                            {
                                pos = j;
                                match = false;
                                break;
                            }
                        }
                    }
                    if (match)
                    {
                        if (n.Length < minl)
                        {
                            minl = n.Length;
                        }
                        return n;
                    }
                }


                if (pos == 0 || pos >= n.Length)
                {
                    string s = buildstring(ln, l, n);
                }
                
            }


            return "";
        }


        string buildstring2(string ln, List<string> l, string cur)
        {
            int pos = 0;
            for (int i = 0; i < l.Count; i++)
            {
                pos = 0;
                string n = cur + l[i];

                if (n.Length> minl)
                {
                    return "";
                }

                if (n.Length > 10)
                {
                    string t = "";
                    while(t.Length < ln.Length)
                    {
                        t += n;
                    }
                    bool match = true;
                    
                    for (int j = 0; j < ln.Length; j++)
                    {
                        if (ln.Substring(j,1)!="?")
                        {
                            if (t.Substring(j, 1) != ln.Substring(j,1))
                            {
                                pos = j;
                                if (pos < n.Length)
                                {
                                    return "";
                                }
                                match = false;
                                break;
                            }
                        }
                    }
                    if (match)
                    {
                        if (n.Length< minl)
                        {
                            minl = n.Length;
                        }
                        return n;
                    }
                }

                if (pos == 0 || pos >= n.Length)
                {
                    string s = buildstring2(ln, l, n);
                }
                
            }


            return "";
        }

            
    }
}
