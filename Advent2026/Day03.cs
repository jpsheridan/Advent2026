using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;

namespace AdventCode
{
    public class Day03:DayClass
    {
        public override string Part1()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            string[,] grid = Utils.GetGridFromFile0("c:\\temp\\advent_2026\\advent_2026_" + this.GetType().Name + ".txt");


            int sum = 0;

            for (int j = 0; j < grid.GetLength(1)-1; j++)
            {
                for (int i = 0; i < grid.GetLength(0) - 1; i++)
                {
                    for (int k = i + 1; k < grid.GetLength(0); k++)
                    {
                        int dist = k - i;
                        if (j + dist < grid.GetLength(0))
                        {
                            if (grid[i, j] == "#" && grid[k, j] == "#")  // top 2 corners
                            {
                                if (grid[i,j+dist] == "#" && grid[k, j + dist] == "#")
                                {
                                    sum++;
                                }
                            }
                        }
                    }
                }
            }
            sw.Stop();
            
            
            //int c = 0;

            string ret = "Answer : " + sum.ToString();
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;
        }

        public override string Part2()
        {

            Stopwatch sw = new Stopwatch();
            sw.Start();

            string[,] grid = Utils.GetGridFromFile0("c:\\temp\\advent_2026\\advent_2026_" + this.GetType().Name + ".txt");


            int sum = 0;

            for (int j = 0; j < grid.GetLength(1) - 1; j++)
            {
                for (int i = 0; i < grid.GetLength(0) - 1; i++)
                {
                    for (int k = i + 1; k < grid.GetLength(0); k++)
                    {
                        int dist = k - i;
                        if (j + dist < grid.GetLength(0))
                        {
                            if (grid[i, j] == "#" && grid[k, j] == "#")  // top 2 corners
                            {
                                if (grid[i, j + dist] == "#" && grid[k, j + dist] == "#")
                                {
                                    sum++;
                                }
                            }
                        }
                    }
                    // rotations 
                    // across a, down b 
                    // across -b, down a
                    // across -a, down a+b
                    if (i > 0 && grid[i, j] == "#")
                    {
                        for (int a = i + 1; a < Math.Min(grid.GetLength(0), 500); a++)
                        {
                            for (int b = j + 1; b < Math.Min(grid.GetLength(1), 500); b++)
                            {
                                if (grid[a, b] == "#")
                                {
                                    int xp = a - i;
                                    int yp = b - j;
                                    if ((i - yp) >= 0 && (j + xp) < grid.GetLength(1))
                                    {
                                        if (grid[i - yp, j + xp] == "#")
                                        {
                                            int x1 = i - yp + xp;
                                            int y1 = j + xp + yp;

                                            if (x1 >= 0 && x1 < grid.GetLength(0) && y1 >= 0 && y1 < grid.GetLength(1))
                                            {
                                                if (grid[x1, y1] == "#")
                                                {
                                                    sum++;
                                                    Debug.WriteLine(i.ToString() + " - " + j.ToString() + " - " + a.ToString() + " - " + b.ToString());
                                                }
                                            }
                                        }
                                    }  
                                }
                            }
                        }
                    }
                }
            }


  
            sw.Stop();


            //int c = 0;

            string ret = "Answer : " + sum.ToString();
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;
        }
    }
}
