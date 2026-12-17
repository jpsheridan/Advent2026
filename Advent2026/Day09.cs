using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using System.CodeDom;
using System.Windows.Forms;
using System.Runtime.Serialization.Formatters;
using System.Windows.Forms.VisualStyles;

namespace AdventCode
{
    public class Day09 : DayClass
    {
        List<string> badturns = new List<string>();
        bool mchg = false;
        int ms = 0;
        int startx = 0;
        string msum = "";
        public override string Part1()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            //string fname = @"c:\temp\advent_2026\advent_2026_" + this.GetType().Name + "_test2.txt";

            string fname = @"c:\temp\advent_2026\advent_2026_" + this.GetType().Name + "c.txt";
            if (!(fname.Contains("test")))
            {
                startx = 1;
            }
            StreamReader sr = new StreamReader(@fname);


            string ret = "Answer : "; // + maxa.ToString();
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;
        }
        public override string Part2()
        {

            //string fname = @"c:\temp\advent_2026\advent_2026_" + this.GetType().Name + "_test2.txt";
            string fname = @"c:\temp\advent_2026\advent_2026_" + this.GetType().Name + "c.txt";
            StreamReader sr = new StreamReader(@fname);
            if (!(fname.Contains("test")))
            {
                startx = 1;
            }
            else
            {
                startx = 0;
            }
            string ln = "";
            Stopwatch sw = new Stopwatch();
            sw.Start();
            string[,] grid = new string[6, 6];
            if ((fname.Contains("test")))
            {
                grid = new string[10, 10];
            }
            else
            {
                grid = new string[140, 140];
            }
            
            int r = 0;
            while ((ln = sr.ReadLine()) != null)
            {
                for (int c = 0; c < ln.Length; c++)
                {
                    grid[c, r] = ln.Substring(c, 1);
                }
                r++;
            }
            if (grid[0, 0] == ".")
                grid[0, 0] = "F";
            if (grid[0, grid.GetLength(1) - 1] == ".")
                grid[0, grid.GetLength(1) - 1] = "L";
            if (grid[grid.GetLength(0) - 1, 0] == ".")
                grid[grid.GetLength(0) - 1, 0] = "7";
            if (grid[grid.GetLength(0) - 1, grid.GetLength(1) - 1] == ".")
                grid[grid.GetLength(0) - 1, grid.GetLength(1) - 1] = "J";
            mchg = true;
            while (mchg)
            {
                grid = ProcessGrid(grid);
            }
            Utils.DrawGrid(grid);
            long sum = 0;
            int blanks = 0;
            int blocks = 0;
            for (int y = 0; y < grid.GetLength(1); y++)
            {
                string s = "";
                for (int x = 0; x < grid.GetLength(0); x++)
                {
                    if (grid[x, y] == ".")
                    {
                        blanks++;
                    }
                    if (grid[x, y] == "#")
                    {
                        blocks++;
                    }
                    int p = 0;
                    switch (grid[x, y])
                    {
                        case "|":
                            p = 2;
                            break;
                        case "-":
                            p = 3;
                            break;
                        case "F":
                            p = 5;
                            break;
                        case "7":
                            p = 7;
                            break;
                        case "L":
                            p = 11;
                            break;
                        case "J":
                            p = 13;
                            break;
                    }
                    s += grid[x, y];
                    if (p > 0)
                    {
                        int t = (1 + (x * 1000) + y) * p;
                        //Debug.WriteLine(t.ToString());
                        sum += t;
                    }
                }
                //Debug.WriteLine(s);
            }
            Debug.WriteLine(sum.ToString());
            //List<int> visited = new List<int>();
            bool[] visited = new bool[grid.GetLength(0) * grid.GetLength(1)];
            Dictionary<int, string> turns = new Dictionary<int, string>();
            int maxsteps = grid.GetLength(0) * grid.GetLength(1);
            //var thread = new System.Threading.Thread(() => { GuessBlanks(grid, 1, 0, 0, 0, 1, maxsteps - blocks, visited); }, 256 * 1024 * 1024);
            var thread = new System.Threading.Thread(() => { GuessBlanks2(grid, 1, 0, 0, 0, 1, maxsteps - blocks, visited); }, 256 * 1024 * 1024);
            //var thread = new System.Threading.Thread(() => { GuessBlanks3(grid, 1, 0, 0, 0, 1, maxsteps - blocks, visited, turns); }, 256 * 1024 * 1024);
            thread.Start();
            thread.Join();
            //GuessBlanks2(grid, 1, 0, 0, 0, 1, maxsteps - blocks,blanks);
            //7987654246
            //7989280264
            //7990036284
            //7992052797
            //7992906521
            //ans: 8697144750

            //Debug.WriteLine(blanks.ToString());
            //Debug.WriteLine(ms.ToString());
            sw.Stop();
            Debug.WriteLine(sw.ElapsedMilliseconds.ToString());
            string ret = "Answer : "+ msum;
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;
        }
        void GuessBlanks(string[,] grid, int curx, int cury, int fromx, int fromy, int steps, int maxsteps, List<int> visited)
        {
            int newx = curx;
            int newy = cury;
            string[,] newgrid = (string[,])grid.Clone();

            if (steps > maxsteps)
            {
                return;
            }

            if (curx > grid.GetLength(0) - 1 || curx < 0)
            {
                return;
            }
            if (cury < 0 || cury > grid.GetLength(0) - 1)
            {
                return;
            }



            while (steps <= maxsteps)
            {
                if (steps > ms)
                {
                    ms = steps;
                }

                if (curx == startx && cury == 0)
                {
                    if (steps == maxsteps)
                    {
                        msum = CalcGrid(grid).ToString();
                        Debug.WriteLine("Sum = " + msum);
                        return;
                    }

                }

                //if (grid[curx, cury] == "*")
                int v = (curx * 1000) + cury;
                if (visited.Contains(v))
                {
                    return;
                }
                visited.Add(v);


                switch (grid[curx, cury])
                {
                    case "|":
                        if (fromy == cury - 1)
                        {
                            newy = cury + 1;
                        }
                        else
                        {
                            newy = cury - 1;
                        }
                        break;
                    case "-":
                        if (fromx == curx - 1)
                        {
                            newx = curx + 1;
                        }
                        else
                        {
                            newx = curx - 1;
                        }
                        break;
                    case "F":
                        if (fromx == curx + 1)
                        {
                            newy = cury + 1;
                            newy = cury + 1;
                        }
                        else
                        {
                            newx = curx + 1;
                        }
                        break;
                    case "7":
                        if (fromx == curx - 1)
                        {
                            newy = cury + 1;
                        }
                        else
                        {
                            newx = curx - 1;
                        }
                        break;
                    case "L":
                        if (fromx == curx + 1)
                        {
                            newy = cury - 1;
                        }
                        else
                        {
                            newx = curx + 1;
                        }
                        break;
                    case "J":
                        if (fromx == curx - 1)
                        {
                            newy = cury - 1;
                        }
                        else
                        {
                            newx = curx - 1;
                        }
                        break;
                    case "#":
                        return;
                    case ".":
                        steps++;
                        List<int> newvisited = new List<int>();
                        if (curx == fromx + 1)
                        {
                            if (cury < grid.GetLength(1) - 1)
                            {
                                if ((curx + 1 < grid.GetLength(0) - 2) && (grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J" || grid[curx + 1, cury] == "-"))
                                {
                                }
                                else if ((cury > 0) && (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == "F"))
                                {
                                }
                                else
                                {
                                    if (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L" || grid[curx, cury + 1] == ".")
                                    {
                                        newgrid = (string[,])grid.Clone();
                                        newvisited = new List<int>(visited);
                                        newgrid[curx, cury] = "7";
                                        GuessBlanks(newgrid, curx, cury + 1, curx, cury, steps, maxsteps, newvisited);
                                    }
                                }
                            }

                            if (cury > 0)
                            {
                                if ((curx + 1 < grid.GetLength(0) - 2) && (grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J" || grid[curx + 1, cury] == "-"))
                                {

                                }
                                else if ((cury < grid.GetLength(1) - 2) && (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L"))
                                {

                                }
                                else if (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "F" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == ".")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newvisited = new List<int>(visited);
                                    newgrid[curx, cury] = "J";
                                    GuessBlanks(newgrid, curx, cury - 1, curx, cury, steps, maxsteps, newvisited);
                                }
                            }

                            if (curx < grid.GetLength(0) - 1)
                            {
                                if ((cury > 0) && (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == "F"))
                                {

                                }
                                else if ((cury < grid.GetLength(1) - 2) && (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L"))
                                {

                                }
                                else if (grid[curx + 1, cury] == "-" || grid[curx + 1, cury] == "." || grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newvisited = new List<int>(visited);
                                    newgrid[curx, cury] = "-";
                                    GuessBlanks(newgrid, curx + 1, cury, curx, cury, steps, maxsteps, newvisited);
                                }
                            }
                            return;
                        }
                        else if (curx == fromx - 1)
                        {
                            if (cury > 0)
                            {
                                if ((curx > 0) && (grid[curx - 1, cury] == "L" || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "-"))
                                {

                                }
                                else if ((cury < grid.GetLength(1) - 2) && (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L"))
                                {

                                }
                                else if (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "F" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == ".")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newvisited = new List<int>(visited);
                                    newgrid[curx, cury] = "L";
                                    GuessBlanks(newgrid, curx, cury - 1, curx, cury, steps, maxsteps, newvisited);
                                }
                            }

                            if (cury < grid.GetLength(1) - 1)
                            {
                                if ((curx > 0) && (grid[curx - 1, cury] == "L" || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "-"))
                                {

                                }
                                else if ((cury > 0) && (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == "F"))
                                {

                                }
                                else if (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L" || grid[curx, cury + 1] == ".")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = new List<int>(visited);
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "F";
                                    GuessBlanks(newgrid, curx, cury + 1, curx, cury, steps, maxsteps, newvisited);
                                }
                            }
                            if (curx > 0)
                            {
                                if ((cury < grid.GetLength(1) - 2) && (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L"))
                                {

                                }
                                else if ((cury > 0) && (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == "F"))
                                {

                                }
                                else if (grid[curx - 1, cury] == "-" || grid[curx - 1, cury] == "." || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "L")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = new List<int>(visited);
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "-";
                                    GuessBlanks(newgrid, curx - 1, cury, curx, cury, steps, maxsteps, newvisited);
                                }
                            }
                            return;
                        }
                        else if (cury == fromy + 1)
                        {
                            if (curx < grid.GetLength(0) - 1)
                            {
                                if ((curx > 0) && (grid[curx - 1, cury] == "L" || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "-"))
                                {

                                }
                                else if ((cury < grid.GetLength(1) - 2) && (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L"))
                                {

                                }
                                if (grid[curx + 1, cury] == "-" || grid[curx + 1, cury] == "." || grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = new List<int>(visited);
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "L";
                                    GuessBlanks(newgrid, curx + 1, cury, curx, cury, steps, maxsteps, newvisited);
                                }
                            }

                            if (curx > 0)
                            {
                                if ((curx + 1 < grid.GetLength(0) - 2) && (grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J" || grid[curx + 1, cury] == "-"))
                                {

                                }
                                else if ((cury < grid.GetLength(1) - 2) && (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L"))
                                {

                                }
                                if (grid[curx - 1, cury] == "-" || grid[curx - 1, cury] == "." || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "L")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = new List<int>(visited);
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "J";
                                    GuessBlanks(newgrid, curx - 1, cury, curx, cury, steps, maxsteps, newvisited);
                                }
                            }

                            if (cury < grid.GetLength(1) - 1)
                            {
                                if ((curx + 1 < grid.GetLength(0) - 2) && (grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J" || grid[curx + 1, cury] == "-"))
                                {

                                }
                                else if ((curx > 0) && (grid[curx - 1, cury] == "L" || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "-"))
                                {

                                }
                                if (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L" || grid[curx, cury + 1] == ".")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = new List<int>(visited);
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "|";
                                    GuessBlanks(newgrid, curx, cury + 1, curx, cury, steps, maxsteps, newvisited);
                                }
                            }
                            return;
                        }
                        else if (cury == fromy - 1)
                        {
                            if (curx < grid.GetLength(0) - 1)
                            {
                                if ((curx > 0) && (grid[curx - 1, cury] == "L" || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "-"))
                                {

                                }
                                else if ((cury > 0) && (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == "F"))
                                {

                                }
                                else if (grid[curx + 1, cury] == "-" || grid[curx + 1, cury] == "." || grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newvisited = new List<int>(visited);
                                    newgrid[curx, cury] = "F";
                                    GuessBlanks(newgrid, curx + 1, cury, curx, cury, steps, maxsteps, newvisited);
                                }
                            }


                            if (curx > 0)
                            {
                                if ((curx + 1 < grid.GetLength(0) - 2) && (grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J" || grid[curx + 1, cury] == "-"))
                                {

                                }
                                else if ((cury > 0) && (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == "F"))
                                {

                                }
                                if (grid[curx - 1, cury] == "-" || grid[curx - 1, cury] == "." || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "L")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = new List<int>(visited);
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "7";
                                    GuessBlanks(newgrid, curx - 1, cury, curx, cury, steps, maxsteps, newvisited);
                                }
                            }

                            if (cury < grid.GetLength(1) - 1)
                            {
                                if ((curx + 1 < grid.GetLength(0) - 2) && (grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J" || grid[curx + 1, cury] == "-"))
                                {

                                }
                                else if ((curx > 0) && (grid[curx - 1, cury] == "L" || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "-"))
                                {

                                }
                                if (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L" || grid[curx, cury + 1] == ".")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = new List<int>(visited);
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "|";
                                    GuessBlanks(newgrid, curx, cury - 1, curx, cury, steps, maxsteps, newvisited);
                                }
                            }
                            return;
                        }
                        break;
                }

                if (newx > grid.GetLength(0) - 1 || newx < 0)
                {
                    return;
                }
                if (newy < 0 || newy > grid.GetLength(0) - 1)
                {
                    return;
                }
                //grid[fromx, fromy] = "*";
                fromx = curx;
                fromy = cury;
                curx = newx;
                cury = newy;
                steps++;
            }

        }

       
        void GuessBlanks2(string[,] grid, int curx, int cury, int fromx, int fromy, int steps, int maxsteps, bool[] visited)
        {
            int newx = curx;
            int newy = cury;
            string[,] newgrid = (string[,])grid.Clone();

            if (steps > maxsteps)
            {
                return;
            }

            if (curx > grid.GetLength(0) - 1 || curx < 0)
            {
                return;
            }
            if (cury < 0 || cury > grid.GetLength(0) - 1)
            {
                return;
            }



            while (steps <= maxsteps)
            {
                if (steps > ms)
                {
                    ms = steps;
                }

                if (curx == startx && cury == 0)
                {
                    if (steps == maxsteps)
                    {
                        msum = CalcGrid(grid).ToString();
                        Debug.WriteLine("Sum = " + msum);
                        return;
                    }

                }

                //if (grid[curx, cury] == "*")
                int v = (curx * grid.GetLength(0)) + cury;
                if (visited[v])
                {
                    return;
                }

                visited[v] = true;


                switch (grid[curx, cury])
                {
                    case "|":
                        if (fromy == cury - 1)
                        {
                            newy = cury + 1;
                        }
                        else
                        {
                            newy = cury - 1;
                        }
                        break;
                    case "-":
                        if (fromx == curx - 1)
                        {
                            newx = curx + 1;
                        }
                        else
                        {
                            newx = curx - 1;
                        }
                        break;
                    case "F":
                        if (fromx == curx + 1)
                        {
                            newy = cury + 1;
                            newy = cury + 1;
                        }
                        else
                        {
                            newx = curx + 1;
                        }
                        break;
                    case "7":
                        if (fromx == curx - 1)
                        {
                            newy = cury + 1;
                        }
                        else
                        {
                            newx = curx - 1;
                        }
                        break;
                    case "L":
                        if (fromx == curx + 1)
                        {
                            newy = cury - 1;
                        }
                        else
                        {
                            newx = curx + 1;
                        }
                        break;
                    case "J":
                        if (fromx == curx - 1)
                        {
                            newy = cury - 1;
                        }
                        else
                        {
                            newx = curx - 1;
                        }
                        break;
                    case "#":
                        return;
                    case ".":
                        steps++;
                        bool[] newvisited = new bool[0];
                        if (curx == fromx + 1)
                        {
                            if (cury < grid.GetLength(1) - 1)
                            {
                                if ((curx + 1 < grid.GetLength(0) - 2) && (grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J" || grid[curx + 1, cury] == "-"))
                                {
                                }
                                else if ((cury > 0) && (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == "F"))
                                {
                                }
                                else
                                {
                                    if (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L" || grid[curx, cury + 1] == ".")
                                    {
                                        newgrid = (string[,])grid.Clone();
                                        newvisited = (bool[])visited.Clone();
                                        newgrid[curx, cury] = "7";
                                        GuessBlanks2(newgrid, curx, cury + 1, curx, cury, steps, maxsteps, newvisited);
                                    }
                                }
                            }

                            if (cury > 0)
                            {
                                if ((curx + 1 < grid.GetLength(0) - 2) && (grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J" || grid[curx + 1, cury] == "-"))
                                {

                                }
                                else if ((cury < grid.GetLength(1) - 2) && (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L"))
                                {

                                }
                                else if (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "F" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == ".")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newvisited = (bool[])visited.Clone();
                                    newgrid[curx, cury] = "J";
                                    GuessBlanks2(newgrid, curx, cury - 1, curx, cury, steps, maxsteps, newvisited);
                                }
                            }

                            if (curx < grid.GetLength(0) - 1)
                            {
                                if ((cury > 0) && (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == "F"))
                                {

                                }
                                else if ((cury < grid.GetLength(1) - 2) && (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L"))
                                {

                                }
                                else if (grid[curx + 1, cury] == "-" || grid[curx + 1, cury] == "." || grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newvisited = (bool[])visited.Clone();
                                    newgrid[curx, cury] = "-";
                                    GuessBlanks2(newgrid, curx + 1, cury, curx, cury, steps, maxsteps, newvisited);
                                }
                            }
                            return;
                        }
                        else if (curx == fromx - 1)
                        {
                            if (cury > 0)
                            {
                                if ((curx > 0) && (grid[curx - 1, cury] == "L" || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "-"))
                                {

                                }
                                else if ((cury < grid.GetLength(1) - 2) && (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L"))
                                {

                                }
                                else if (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "F" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == ".")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newvisited = (bool[])visited.Clone();
                                    newgrid[curx, cury] = "L";
                                    GuessBlanks2(newgrid, curx, cury - 1, curx, cury, steps, maxsteps, newvisited);
                                }
                            }

                            if (cury < grid.GetLength(1) - 1)
                            {
                                if ((curx > 0) && (grid[curx - 1, cury] == "L" || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "-"))
                                {

                                }
                                else if ((cury > 0) && (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == "F"))
                                {

                                }
                                else if (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L" || grid[curx, cury + 1] == ".")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = (bool[])visited.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "F";
                                    GuessBlanks2(newgrid, curx, cury + 1, curx, cury, steps, maxsteps, newvisited);
                                }
                            }
                            if (curx > 0)
                            {
                                if ((cury < grid.GetLength(1) - 2) && (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L"))
                                {

                                }
                                else if ((cury > 0) && (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == "F"))
                                {

                                }
                                else if (grid[curx - 1, cury] == "-" || grid[curx - 1, cury] == "." || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "L")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = (bool[])visited.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "-";
                                    GuessBlanks2(newgrid, curx - 1, cury, curx, cury, steps, maxsteps, newvisited);
                                }
                            }
                            return;
                        }
                        else if (cury == fromy + 1)
                        {
                            if (curx < grid.GetLength(0) - 1)
                            {
                                if ((curx > 0) && (grid[curx - 1, cury] == "L" || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "-"))
                                {

                                }
                                else if ((cury < grid.GetLength(1) - 2) && (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L"))
                                {

                                }
                                if (grid[curx + 1, cury] == "-" || grid[curx + 1, cury] == "." || grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = (bool[])visited.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "L";
                                    GuessBlanks2(newgrid, curx + 1, cury, curx, cury, steps, maxsteps, newvisited);
                                }
                            }

                            if (curx > 0)
                            {
                                if ((curx + 1 < grid.GetLength(0) - 2) && (grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J" || grid[curx + 1, cury] == "-"))
                                {

                                }
                                else if ((cury < grid.GetLength(1) - 2) && (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L"))
                                {

                                }
                                if (grid[curx - 1, cury] == "-" || grid[curx - 1, cury] == "." || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "L")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = (bool[])visited.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "J";
                                    GuessBlanks2(newgrid, curx - 1, cury, curx, cury, steps, maxsteps, newvisited);
                                }
                            }

                            if (cury < grid.GetLength(1) - 1)
                            {
                                if ((curx + 1 < grid.GetLength(0) - 2) && (grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J" || grid[curx + 1, cury] == "-"))
                                {

                                }
                                else if ((curx > 0) && (grid[curx - 1, cury] == "L" || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "-"))
                                {

                                }
                                if (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L" || grid[curx, cury + 1] == ".")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = (bool[])visited.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "|";
                                    GuessBlanks2(newgrid, curx, cury + 1, curx, cury, steps, maxsteps, newvisited);
                                }
                            }
                            return;
                        }
                        else if (cury == fromy - 1)
                        {
                            if (curx < grid.GetLength(0) - 1)
                            {
                                if ((curx > 0) && (grid[curx - 1, cury] == "L" || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "-"))
                                {

                                }
                                else if ((cury > 0) && (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == "F"))
                                {

                                }
                                else if (grid[curx + 1, cury] == "-" || grid[curx + 1, cury] == "." || grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newvisited = (bool[])visited.Clone();
                                    newgrid[curx, cury] = "F";
                                    GuessBlanks2(newgrid, curx + 1, cury, curx, cury, steps, maxsteps, newvisited);
                                }
                            }


                            if (curx > 0)
                            {
                                if ((curx + 1 < grid.GetLength(0) - 2) && (grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J" || grid[curx + 1, cury] == "-"))
                                {

                                }
                                else if ((cury > 0) && (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == "F"))
                                {

                                }
                                if (grid[curx - 1, cury] == "-" || grid[curx - 1, cury] == "." || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "L")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = (bool[])visited.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "7";
                                    GuessBlanks2(newgrid, curx - 1, cury, curx, cury, steps, maxsteps, newvisited);
                                }
                            }

                            if (cury < grid.GetLength(1) - 1)
                            {
                                if ((curx + 1 < grid.GetLength(0) - 2) && (grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J" || grid[curx + 1, cury] == "-"))
                                {

                                }
                                else if ((curx > 0) && (grid[curx - 1, cury] == "L" || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "-"))
                                {

                                }
                                if (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L" || grid[curx, cury + 1] == ".")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = (bool[])visited.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "|";
                                    GuessBlanks2(newgrid, curx, cury - 1, curx, cury, steps, maxsteps, newvisited);
                                }
                            }
                            return;
                        }
                        break;
                }

                if (newx > grid.GetLength(0) - 1 || newx < 0)
                {
                    return;
                }
                if (newy < 0 || newy > grid.GetLength(0) - 1)
                {
                    return;
                }
                //grid[fromx, fromy] = "*";
                fromx = curx;
                fromy = cury;
                curx = newx;
                cury = newy;
                steps++;
            }

        }

        void GuessBlanks3(string[,] grid, int curx, int cury, int fromx, int fromy, int steps, int maxsteps, bool[] visited, Dictionary<int, string> turns)
        {
            int newx = curx;
            int newy = cury;
            string[,] newgrid = (string[,])grid.Clone();
            Dictionary<int, string> newturns = new Dictionary<int, string>();

            if (steps > maxsteps)
            {
                return;
            }

            if (curx > grid.GetLength(0) - 1 || curx < 0)
            {
                return;
            }
            if (cury < 0 || cury > grid.GetLength(0) - 1)
            {
                return;
            }



            while (steps <= maxsteps)
            {
                if (steps > ms)
                {
                    ms = steps;
                }

                if (curx == startx && cury == 0)
                {
                    if (steps == maxsteps)
                    {
                        msum = CalcGrid(grid).ToString();
                        Debug.WriteLine("Sum = " + msum);
                        return;
                    }

                }

                //if (grid[curx, cury] == "*")
                int v = (curx * grid.GetLength(0)) + cury;
                if (visited[v])
                {
                    if (turns.Count>0)
                    {
                        if (turns.ContainsKey(v))
                        {
                            badturns.Add(turns[v]);
                        }
                        
                    }
                    return;
                }

                visited[v] = true;


                switch (grid[curx, cury])
                {
                    case "|":
                        if (fromy == cury - 1)
                        {
                            newy = cury + 1;
                        }
                        else
                        {
                            newy = cury - 1;
                        }
                        break;
                    case "-":
                        if (fromx == curx - 1)
                        {
                            newx = curx + 1;
                        }
                        else
                        {
                            newx = curx - 1;
                        }
                        break;
                    case "F":
                        if (fromx == curx + 1)
                        {
                            newy = cury + 1;
                            newy = cury + 1;
                        }
                        else
                        {
                            newx = curx + 1;
                        }
                        break;
                    case "7":
                        if (fromx == curx - 1)
                        {
                            newy = cury + 1;
                        }
                        else
                        {
                            newx = curx - 1;
                        }
                        break;
                    case "L":
                        if (fromx == curx + 1)
                        {
                            newy = cury - 1;
                        }
                        else
                        {
                            newx = curx + 1;
                        }
                        break;
                    case "J":
                        if (fromx == curx - 1)
                        {
                            newy = cury - 1;
                        }
                        else
                        {
                            newx = curx - 1;
                        }
                        break;
                    case "#":
                        return;
                    case ".":
                        steps++;
                        bool[] newvisited = new bool[0];
                        int curpos = curx * grid.GetLength(0) + cury;
                        if (curx == fromx + 1)
                        {
                            if (cury < grid.GetLength(1) - 1)
                            {
                                if ((curx + 1 < grid.GetLength(0) - 2) && (grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J" || grid[curx + 1, cury] == "-"))
                                {
                                }
                                else if ((cury > 0) && (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == "F"))
                                {
                                }
                                else
                                {
                                    if (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L" || grid[curx, cury + 1] == ".")
                                    {
                                        string t = curpos.ToString() + "D";
                                        if (!badturns.Contains(t))
                                        {
                                            newturns = new Dictionary<int, string>(turns);
                                            newturns[curpos] = "D";

                                            newgrid = (string[,])grid.Clone();
                                            newvisited = (bool[])visited.Clone();
                                            newgrid[curx, cury] = "7";
                                            GuessBlanks3(newgrid, curx, cury + 1, curx, cury, steps, maxsteps, newvisited, newturns);
                                        }
                                    }
                                }
                            }

                            if (cury > 0)
                            {
                                if ((curx + 1 < grid.GetLength(0) - 2) && (grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J" || grid[curx + 1, cury] == "-"))
                                {

                                }
                                else if ((cury < grid.GetLength(1) - 2) && (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L"))
                                {

                                }
                                else if (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "F" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == ".")
                                {
                                    string t = curpos.ToString() + "U";
                                    if (!badturns.Contains(t))
                                    {
                                        newturns = new Dictionary<int, string>(turns);
                                        newturns[curpos] = "U";
                                        newgrid = (string[,])grid.Clone();
                                        newvisited = (bool[])visited.Clone();
                                        newgrid[curx, cury] = "J";
                                        GuessBlanks3(newgrid, curx, cury - 1, curx, cury, steps, maxsteps, newvisited, newturns);
                                    }
                                }
                            }

                            if (curx < grid.GetLength(0) - 1)
                            {
                                if ((cury > 0) && (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == "F"))
                                {

                                }
                                else if ((cury < grid.GetLength(1) - 2) && (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L"))
                                {

                                }
                                else if (grid[curx + 1, cury] == "-" || grid[curx + 1, cury] == "." || grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J")
                                {
                                    string t = curpos.ToString() + "R";
                                    if (!badturns.Contains(t))
                                    {
                                        newturns = new Dictionary<int, string>(turns);
                                        newturns[curpos] = "R";
                                        newgrid = (string[,])grid.Clone();
                                        newvisited = (bool[])visited.Clone();
                                        newgrid[curx, cury] = "-";
                                        GuessBlanks3(newgrid, curx + 1, cury, curx, cury, steps, maxsteps, newvisited, newturns);
                                    }
                                }
                            }
                            return;
                        }
                        else if (curx == fromx - 1)
                        {
                            if (cury > 0)
                            {
                                if ((curx > 0) && (grid[curx - 1, cury] == "L" || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "-"))
                                {

                                }
                                else if ((cury < grid.GetLength(1) - 2) && (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L"))
                                {

                                }
                                else if (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "F" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == ".")
                                {
                                    string t = curpos.ToString() + "U";
                                    if (!badturns.Contains(t))
                                    {
                                        newturns = new Dictionary<int, string>(turns);
                                        newturns[curpos] = "U";
                                        newgrid = (string[,])grid.Clone();
                                        //newgrid[fromx, fromy] = "*";
                                        newvisited = (bool[])visited.Clone();
                                        newgrid[curx, cury] = "L";
                                        GuessBlanks3(newgrid, curx, cury - 1, curx, cury, steps, maxsteps, newvisited, newturns);
                                    }
                                }
                            }

                            if (cury < grid.GetLength(1) - 1)
                            {
                                if ((curx > 0) && (grid[curx - 1, cury] == "L" || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "-"))
                                {

                                }
                                else if ((cury > 0) && (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == "F"))
                                {

                                }
                                else if (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L" || grid[curx, cury + 1] == ".")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = (bool[])visited.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "F";
                                    GuessBlanks3(newgrid, curx, cury + 1, curx, cury, steps, maxsteps, newvisited, newturns);
                                }
                            }
                            if (curx > 0)
                            {
                                if ((cury < grid.GetLength(1) - 2) && (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L"))
                                {

                                }
                                else if ((cury > 0) && (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == "F"))
                                {

                                }
                                else if (grid[curx - 1, cury] == "-" || grid[curx - 1, cury] == "." || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "L")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = (bool[])visited.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "-";
                                    GuessBlanks3(newgrid, curx - 1, cury, curx, cury, steps, maxsteps, newvisited, newturns);
                                }
                            }
                            return;
                        }
                        else if (cury == fromy + 1)
                        {
                            if (curx < grid.GetLength(0) - 1)
                            {
                                if ((curx > 0) && (grid[curx - 1, cury] == "L" || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "-"))
                                {

                                }
                                else if ((cury < grid.GetLength(1) - 2) && (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L"))
                                {

                                }
                                if (grid[curx + 1, cury] == "-" || grid[curx + 1, cury] == "." || grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = (bool[])visited.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "L";
                                    GuessBlanks3(newgrid, curx + 1, cury, curx, cury, steps, maxsteps, newvisited, newturns);
                                }
                            }

                            if (curx > 0)
                            {
                                if ((curx + 1 < grid.GetLength(0) - 2) && (grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J" || grid[curx + 1, cury] == "-"))
                                {

                                }
                                else if ((cury < grid.GetLength(1) - 2) && (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L"))
                                {

                                }
                                if (grid[curx - 1, cury] == "-" || grid[curx - 1, cury] == "." || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "L")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = (bool[])visited.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "J";
                                    GuessBlanks3(newgrid, curx - 1, cury, curx, cury, steps, maxsteps, newvisited, newturns);
                                }
                            }

                            if (cury < grid.GetLength(1) - 1)
                            {
                                if ((curx + 1 < grid.GetLength(0) - 2) && (grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J" || grid[curx + 1, cury] == "-"))
                                {

                                }
                                else if ((curx > 0) && (grid[curx - 1, cury] == "L" || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "-"))
                                {

                                }
                                if (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L" || grid[curx, cury + 1] == ".")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = (bool[])visited.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "|";
                                    GuessBlanks3(newgrid, curx, cury + 1, curx, cury, steps, maxsteps, newvisited, newturns);
                                }
                            }
                            return;
                        }
                        else if (cury == fromy - 1)
                        {
                            if (curx < grid.GetLength(0) - 1)
                            {
                                if ((curx > 0) && (grid[curx - 1, cury] == "L" || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "-"))
                                {

                                }
                                else if ((cury > 0) && (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == "F"))
                                {

                                }
                                else if (grid[curx + 1, cury] == "-" || grid[curx + 1, cury] == "." || grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newvisited = (bool[])visited.Clone();
                                    newgrid[curx, cury] = "F";
                                    GuessBlanks3(newgrid, curx + 1, cury, curx, cury, steps, maxsteps, newvisited, newturns);
                                }
                            }


                            if (curx > 0)
                            {
                                if ((curx + 1 < grid.GetLength(0) - 2) && (grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J" || grid[curx + 1, cury] == "-"))
                                {

                                }
                                else if ((cury > 0) && (grid[curx, cury - 1] == "|" || grid[curx, cury - 1] == "7" || grid[curx, cury - 1] == "F"))
                                {

                                }
                                if (grid[curx - 1, cury] == "-" || grid[curx - 1, cury] == "." || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "L")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = (bool[])visited.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "7";
                                    GuessBlanks3(newgrid, curx - 1, cury, curx, cury, steps, maxsteps, newvisited, newturns);
                                }
                            }

                            if (cury < grid.GetLength(1) - 1)
                            {
                                if ((curx + 1 < grid.GetLength(0) - 2) && (grid[curx + 1, cury] == "7" || grid[curx + 1, cury] == "J" || grid[curx + 1, cury] == "-"))
                                {

                                }
                                else if ((curx > 0) && (grid[curx - 1, cury] == "L" || grid[curx - 1, cury] == "F" || grid[curx - 1, cury] == "-"))
                                {

                                }
                                if (grid[curx, cury + 1] == "|" || grid[curx, cury + 1] == "J" || grid[curx, cury + 1] == "L" || grid[curx, cury + 1] == ".")
                                {
                                    newgrid = (string[,])grid.Clone();
                                    newvisited = (bool[])visited.Clone();
                                    //newgrid[fromx, fromy] = "*";
                                    newgrid[curx, cury] = "|";
                                    GuessBlanks3(newgrid, curx, cury - 1, curx, cury, steps, maxsteps, newvisited, newturns);
                                }
                            }
                            return;
                        }
                        break;
                }

                if (newx > grid.GetLength(0) - 1 || newx < 0)
                {
                    return;
                }
                if (newy < 0 || newy > grid.GetLength(0) - 1)
                {
                    return;
                }
                //grid[fromx, fromy] = "*";
                fromx = curx;
                fromy = cury;
                curx = newx;
                cury = newy;
                steps++;
            }

        }
        int CalcGrid(string[,] grid)
        {
            int sum = 0;
            for (int y = 0; y < grid.GetLength(1); y++)
            {
                string s = "";
                for (int x = 0; x < grid.GetLength(0); x++)
                {
                    int p = 0;
                    switch (grid[x, y])
                    {
                        case "|":
                            p = 2;
                            break;
                        case "-":
                            p = 3;
                            break;
                        case "F":
                            p = 5;
                            break;
                        case "7":
                            p = 7;
                            break;
                        case "L":
                            p = 11;
                            break;
                        case "J":
                            p = 13;
                            break;
                    }
                    s += grid[x, y];
                    if (p > 0)
                    {
                        int t = (1 + (x * 1000) + y) * p;
                        //Debug.WriteLine(t.ToString());
                        sum += t;
                    }

                }
                //Debug.WriteLine(s);
            }
            return sum;
        }

        string[,] ProcessGrid(string[,] grid)
        {
            mchg = false;
            string[,] newgrid = (string[,])grid.Clone();

            for (int y = 0; y < grid.GetLength(1); y++)
            {
                for (int x = 0; x < grid.GetLength(0); x++)
                {
                    if (grid[x, y] == ".")
                    {
                        bool l = false;
                        bool r = false;
                        bool t = false;
                        bool b = false;

                        bool lb = false;
                        bool rb = false;
                        bool tb = false;
                        bool bb = false;

                        string ts = "";
                        string bs = "";
                        string rs = "";
                        string ls = "";

                        if (x == 0 && y == 1)
                        {
                            int abc = 0;
                        }

                        if (x == 0)
                        {
                            lb = true;
                        }
                        if (x == grid.GetLength(0) - 1)
                        {
                            rb = true;
                        }
                        if (y == 0)
                        {
                            tb = true;
                        }
                        if (y == grid.GetLength(1) - 1)
                        {
                            bb = true;
                        }
                        if (x > 0)
                        {
                            ls = grid[x - 1, y];
                            if (ls == "#" || ls == "7" || ls == "J" || ls == "|")
                            {
                                lb = true;
                            }
                            if (grid[x - 1, y] == "F" || grid[x - 1, y] == "-" || grid[x - 1, y] == "L")
                            {
                                l = true;
                            }
                        }
                        if (x < grid.GetLength(0) - 1)
                        {
                            rs = grid[x + 1, y];
                            if (rs == "#" || rs == "F" || rs == "L" || rs == "|")
                            {
                                rb = true;
                            }
                            if (grid[x + 1, y] == "J" || grid[x + 1, y] == "-" || grid[x + 1, y] == "7")
                            {
                                r = true;
                            }
                        }

                        if (y > 0)
                        {
                            ts = grid[x, y - 1];
                            if (ts == "#" || ts == "J" || ts == "L" || ts == "-")
                            {
                                tb = true;
                            }
                            if (grid[x, y - 1] == "F" || grid[x, y - 1] == "|" || grid[x, y - 1] == "7")
                            {
                                t = true;
                            }
                        }
                        if (y < grid.GetLength(1) - 1)
                        {
                            bs = grid[x, y + 1];
                            if (bs == "#" || bs == "F" || bs == "7" || bs == "-")
                            {
                                bb = true;
                            }
                            if (grid[x, y + 1] == "L" || grid[x, y + 1] == "|" || grid[x, y + 1] == "J")
                            {
                                b = true;
                            }
                        }

                        if (l && r)
                        {
                            newgrid[x, y] = "-";
                            mchg = true;
                        }
                        else if ((l && t))
                        {
                            newgrid[x, y] = "J";
                            mchg = true;
                        }
                        else if (l && b)
                        {
                            newgrid[x, y] = "7";
                            mchg = true;
                        }
                        else if (t && b)
                        {
                            newgrid[x, y] = "|";
                            mchg = true;
                        }
                        else if (r && t)
                        {
                            newgrid[x, y] = "L";
                            mchg = true;
                        }
                        else if (r && b)
                        {
                            newgrid[x, y] = "F";
                            mchg = true;
                        }
                        else if (!lb && rb && tb && !bb)
                        {
                            newgrid[x, y] = "7";
                            mchg = true;
                        }
                        else if (!lb && rb && !tb && bb)
                        {
                            newgrid[x, y] = "J";
                            mchg = true;
                        }
                        else if (lb && !rb && !tb && bb)
                        {
                            newgrid[x, y] = "L";
                            mchg = true;
                        }
                        else if (!rb && lb && tb && !bb)
                        {
                            newgrid[x, y] = "F";
                            mchg = true;
                        }
                        else if (!rb && !lb && bb && tb)
                        {
                            newgrid[x, y] = "-";
                            mchg = true;
                        }
                        else if (!bb && lb && rb && !tb)
                        {
                            newgrid[x, y] = "|";
                            mchg = true;
                        }

                    }
                }

            }
            return newgrid;
        }
    }

}
    
