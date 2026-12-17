using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
using System.Security.Cryptography.Xml;
using System.Collections;

namespace AdventCode
{
    public class Day08 : DayClass
    {
        public override string Part1()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            // main
            // Seed: vpfbcgqd
            // Password start: 1400
            // Password length: 16

            // Seed: abcde
            // Password start: 60
            // Password length: 8

            //string seed = "abcde";
            //int pwdstart = 60;
            //int pwdlen = 16;
            string seed = "vpfbcgqd";
            int pwdstart = 1400;
            int pwdlen = 16;
            int max = pwdstart + pwdlen;

            string pwd = seed;
            int i = 0;
            while (pwd.Length < max)
            {
                i++;
                string s = pwd.Substring(i-1,i);
                pwd += ReverseString(s);
                
            }
          
            
            string ret = "Answer : " + pwd.Substring(pwdstart-1, pwdlen);
            sw.Stop();
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;
        }

        public override string Part2()
        {

            Stopwatch sw = new Stopwatch();
            sw.Start();

            // main
            // Seed: vpfbcgqd
            // Password start: 100000000001400
            // Password length: 16

            // Seed: abcde
            // Password start: 60
            // Password length: 8

            //string seed = "abcde";
            //long pwdstart = 100000000000060;  // (between 2^46 & 2^47)
            //long pwdlen = 8;
            
            string seed = "vpfbcgqd";
            long pwdstart = 100000000001400;
            int pwdlen = 16;
            
            long max = pwdstart + pwdlen;

            string pwd = seed;
            long i = 0;
            long j = seed.Length;

            while (j < max)
            {
                i++;
                j += i;
                //string s = pwd.Substring((int)i - 1, (int)i);
                //pwd += ReverseString(s);
            }

            // distance from previous
            long thispos1 = pwdstart - (j - i);
            //// but the string was reversed so actual =
            long newmax1 = (i - thispos1) + i;
            j = seed.Length;
            i = 0;
            while (j < newmax1)
            {
                i++;
                j += i;
            }

            long thispos2 = newmax1 - (j - i);
            int newmax2 = (int)i - (int)thispos2 + (int)i;
            j = seed.Length;
            i = 0;
            while (j < newmax2)
            {
                i++;
                j += i;

                string s = pwd.Substring((int)i - 1, (int)i);
                pwd += ReverseString(s);
            }

            string ret = "Answer : " + pwd.Substring(newmax2-1, pwdlen);
            sw.Stop();
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;

        }


     

    public static string ReverseString(string s)
        {
            char[] array = s.ToCharArray();
            Array.Reverse(array);
            return new string(array);
        }

    }
}
