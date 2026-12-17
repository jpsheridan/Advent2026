using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using System.Xml.Schema;

namespace AdventCode
{
    public class Day02:DayClass
    {
        public override string Part1()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            StreamReader sr = new StreamReader("c:\\temp\\advent_2026\\advent_2026_" + this.GetType().Name + "_test.txt");

            string ln = "";
      
            long sum = 0;

            ln = sr.ReadLine();


            string[] lst = ln.Split(',');

            foreach (string s in lst)
            {
                string[] nums = s.Split('-');

                long low = long.Parse(nums[0]);
                long high = long.Parse(nums[1]);

                long diff = high - low;

                for (long i = low; i <= high; i++)
                {
                    string thisnum = i.ToString();
                    if (thisnum.Length %2 ==0)
                    {
                        if (thisnum.Substring(0, thisnum.Length/2) == thisnum.Substring((thisnum.Length / 2)))
                        {
                            sum += i;
                        }
                    }
                    else
                    {
                        thisnum += "0";
                        i = long.Parse(thisnum);
                    }
                }
                
            }

            sw.Stop();
            sr.Close();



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
            long sum = 0;

            ln = sr.ReadLine();


            string[] lst = ln.Split(',');

            foreach (string s in lst)
            {
                string[] nums = s.Split('-');

                long low = long.Parse(nums[0]);
                long high = long.Parse(nums[1]);

                long diff = high - low;

                for (long i = low; i <= high; i++)
                {
                    string thisnum = i.ToString();

                    bool ok = false;

                    //if (thisnum.Substring(0, thisnum.Length / 2) == thisnum.Substring((thisnum.Length / 2)))
                    //{
                    //    sum += i;
                    //    ok = true;
                    //}


                    int max = thisnum.Length / 2;
                    int c = 1;
                    while (!ok && c <= max)
                    {
                        
                        if (thisnum.Length % c == 0)
                        {
                            bool nomatch = false;
                            string p0 = thisnum.Substring(0, c);
                            for (int j = c; j < thisnum.Length; j += c)
                            {
                                if (thisnum.Substring(j, c) != p0)
                                {
                                    nomatch = true;
                                    break;
                                }
                            }

                            if (!nomatch)
                            {
                                sum += i;
                                ok = true;
                                //Debug.WriteLine(thisnum);
                            }

                        }
                        c++;
                    }


                    //if (thisnum.Length % 2 == 0)
                    //{
                    //    bool ok = false;
                        
                    //    if (thisnum.Substring(0, thisnum.Length / 2) == thisnum.Substring((thisnum.Length / 2)))
                    //    {
                    //        sum += i;
                    //        ok = true;
                    //    }


                    //    int max = thisnum.Length/2 - 1;
                    //    int c = 1;
                    //    while (!ok && c < max)
                    //    {
                    //        c++;
                    //        if (thisnum.Length %c == 0)
                    //        {
                    //            bool nomatch = false;
                    //            string p0 = thisnum.Substring(0, c);
                    //            for (int j = c; j < thisnum.Length; j += c)
                    //            {
                    //                if (thisnum.Substring(j, c) != p0)
                    //                {
                    //                    nomatch = true;
                    //                }
                    //            }

                    //            if (!nomatch)
                    //            {
                    //                sum += i;
                    //                ok = true;
                    //            }
                                
                    //        }
                    //    }

                        
                    //}
                    //else
                    //{
                    //    bool ok = true;
                    //    string p0 = thisnum.Substring(0, 1);
                    //    for (int j = 1; j < thisnum.Length;j++)
                    //    {
                    //        if (thisnum.Substring(j,1) != p0)
                    //        {
                    //            ok = false;
                    //        }
                    //    }

                    //    if (ok)
                    //    {
                    //        sum += i;
                    //    }
                    //}
                }

            }

            sw.Stop();
            sr.Close();



            string ret = "Answer : " + sum.ToString();
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;

        }
    }
}
