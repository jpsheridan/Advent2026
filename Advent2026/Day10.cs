//using State = (int, int, int, int, int, int, int, int, int, int, int, int, int);
//using State = global::System.ValueTuple<int, int, int>;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using System.Security.Cryptography;
using System.ComponentModel;
using System.Security.Cryptography.Xml;

namespace AdventCode
{
    public class Day10 : DayClass
    {

        int minsteps = 100000;
        
        List<(int dx, int dy)> moves = new List<(int dx, int dy)>();
        //Dictionary<string, int> minmoves = new Dictionary<string, int>();
        Dictionary<State, int> minmoves = new Dictionary<State, int>();
        //Dictionary<long, int> minmoves = new Dictionary<long, int>();
        public override string Part1()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            StreamReader sr = new StreamReader("c:\\temp\\advent_2026\\advent_2026_" + this.GetType().Name + "_test.txt");
            List<string> gridlist = new List<string>();
            long tot = 1;
            string? ln = "";
            while ((ln = sr.ReadLine()) != null)
            {
                if (ln == "")
                {
                    if (gridlist.Count > 0)
                    {
                        string[,] grid = GetGridFromList(gridlist);
                        int steps = MoveBots(grid);

                        tot *= (long)steps;
                        gridlist.Clear();
                    }
                    
                }
                else
                {
                    gridlist.Add(ln);
                }
            }
            sr.Close();

            sw.Stop();

            //long tot = (long)steps1 * steps2 * steps3 * steps4 * steps5;
            string ret = "Answer : " + tot.ToString();
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;
        }

        public override string Part2()
        {

            Stopwatch sw = new Stopwatch();
            sw.Start();

            StreamReader sr = new StreamReader("c:\\temp\\advent_2026\\advent_2026_" + this.GetType().Name + ".txt");
            List<string> gridlist = new List<string>();
            long tot = 1;
            string ln = "";
            moves.Add((-1, 0));
            moves.Add((1, 0));
            moves.Add((0, -1));
            moves.Add((0, 1));

            while ((ln = sr.ReadLine()) != null)
            {
                if (ln == "")
                {
                    if (gridlist.Count > 0)
                    {
                        string[,] grid = GetGridFromList(gridlist);
                        int steps = MoveBotsBroadcastQueue(grid);

                        tot *= (long)steps;
                        Debug.WriteLine(steps.ToString());
                        gridlist.Clear();
                    }

                }
                else
                {
                    gridlist.Add(ln);
                }
            }
            sr.Close();

            sw.Stop();

            //long tot = (long)steps1 * steps2 * steps3 * steps4 * steps5;
            string ret = "Answer : " + tot.ToString();
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;

        }

        int MoveBots(string[,] grid)
        {
            List<(int x, int y)> startpos = GetStarts(grid);
            int totsteps = 0;
            foreach ((int x, int y) in startpos)
            {
                HashSet<(int, int)> visited = new HashSet<(int, int)>();
                minsteps = 500;
                int thisstep = CountSteps(grid, x, y, 0, visited);
                //Debug.WriteLine(thisstep.ToString());

                totsteps += thisstep;
            }
            //Debug.WriteLine(totsteps.ToString());
            return totsteps;
        }

        int MoveBotsBroadcast(string[,] grid)
        {
            List<(int x, int y)> startpos = GetStarts(grid);

            //HashSet<(int, int)> visited = new HashSet<(int, int)>();
            minsteps = 500;
            //minmoves = new Dictionary<long, int>();
            //minmoves = new Dictionary<string, int>();
            minmoves = new Dictionary<State, int>();
            
            int thisstep = CountStepsBroadcast(grid, startpos, 0, (-2, -2));
            
            // 1st grid = 29
            // 2nd grid = 31  (26)
            // 3rd grid = 195 (30)
            // 4th grid = 366 (70)
            // 5th grid = (496)

            return thisstep;
        }

        int MoveBotsBroadcastQueue(string[,] grid)
        {
            int steps = 0;
            
            minmoves.Clear();
            minsteps = 1000;

            HashSet<(int x, int y)> startpos = GetStartsHash(grid);
            State st = GetStateHash(startpos);
            
            Queue<(HashSet<(int x, int y)>, int)> q = new Queue<(HashSet<(int x, int y)>, int)>();

            q.Enqueue((startpos, 0));
            minmoves.Add(st, steps);

            while (q.TryDequeue(out (HashSet<(int x, int y)>, int) curpos))
            {
                foreach ((int dx, int dy) in moves)
                {
                    HashSet<(int, int)> newpos = new HashSet<(int, int)>();
                    
                    bool moved = false;
                    bool home = true;
                    foreach((int curx, int cury) in curpos.Item1)
                    {
                        int newx = curx+dx;
                        int newy = cury+dy;
                        if (grid[newx, newy] != "#")
                        {
                            if (grid[newx, newy] != "S")
                            {
                                home = false;
                            }
                            moved = true;

                            newpos.Add((newx, newy));
                        }
                        else
                        {
                            if (grid[curx, cury] != "S")
                            {
                                home = false;
                            }
                            newpos.Add((curx, cury));
                        }
                    }
                    if (moved && home)
                    {

                        if (curpos.Item2+1 < minsteps)
                        {
                            minsteps = curpos.Item2+1;
                            return minsteps;
                        }
                    }
                    else if (moved)
                    {
                        State newstate = GetStateHash(newpos);
                        if (minmoves.ContainsKey(newstate))
                        {
                            if (curpos.Item2+1 < minmoves[newstate])
                            {
                                minmoves[newstate] = curpos.Item2+1;
                                q.Enqueue((newpos, curpos.Item2+1));
                            }
                        } 
                        else
                        {
                            minmoves[newstate] = curpos.Item2+1;
                            q.Enqueue((newpos, curpos.Item2+1));
                        }
                    }
                }

            }
     

            return minsteps;
        }

        State GetStateHash2(List<(int, int)> botpos)
        {
            int tp = 0 ;
            int[] c = new int[24];

            foreach ((int curx, int cury) in botpos)
            {
                c[tp]= curx;
                c[tp+1] = cury;

                tp+=2;
            }
           
            Span<int> coords = stackalloc int[]
            {
                c[0], c[1], c[2], c[3], c[4], c[5],
                c[6], c[7], c[8], c[9], c[10], c[11],
                c[12], c[13], c[14], c[15], c[16], c[17],
                c[18], c[19], c[20], c[21], c[22], c[23],
            };

            return PackState(coords);

        }

        
        List<(int x, int y)> GetStarts(string[,] grid)
        {
            List<(int x, int y)> startpos = new List<(int x, int y)>();

            for (int x1 = 0; x1 < grid.GetLength(0); x1++)
            {
                for (int y1=0; y1 < grid.GetLength(1); y1++)
                {
                    if (grid[x1,y1] == "@")
                    {
                        startpos.Add((x1, y1));
                    }
                }
            }

            return startpos;
        }

        State GetStateHash(HashSet<(int, int)> botpos)
        {
            ulong a = 0, b = 0, c = 0;
            int i = 0;

            foreach ((int curx, int cury) in botpos)    //.OrderBy(p => p.Item1).ThenBy(p => p.Item2))
            {
                // Pack x (8 bits) and y (8 bits) into 16 bits per bot (4 bots per ulong)
                ulong packed = ((ulong)(byte)curx << 8) | (byte)cury;
                int shift = (i % 4) * 16;

                switch (i / 4)
                {
                    case 0: a |= packed << shift; break;
                    case 1: b |= packed << shift; break;
                    case 2: c |= packed << shift; break;
                }
                i++;
            }

            return new State(a, b, c);
        }
        HashSet<(int x, int y)> GetStartsHash(string[,] grid)
        {
            HashSet<(int x, int y)> startpos = new HashSet<(int x, int y)>();

            for (int x1 = 0; x1 < grid.GetLength(0); x1++)
            {
                for (int y1=0; y1 < grid.GetLength(1); y1++)
                {
                    if (grid[x1,y1] == "@")
                    {
                        startpos.Add((x1, y1));
                    }
                }
            }

            return startpos;
        }


        int CountStepsBroadcast(string[,] grid, List<(int x, int y)> botpos, int steps, (int dx, int dy) lastmove)
        {

            if (steps > minsteps)
            {
                return steps;
            }

            bool home = true;
            
            int tp = 0 ;
            int[] c = new int[24];

            foreach ((int curx, int cury) in botpos)
            {
                if (grid[curx, cury] != "S")
                {
                    home = false;
                    //break;
                }
                //thispos += curx.ToString() + "," + cury.ToString() + "|";
                
                //thispos += (curx * turn) + cury * (1000 * turn);
                //int ipos = (curx ) + cury * 1000 ;
                c[tp]= curx;
                c[tp+1] = cury;

                tp+=2;
            }
            if (home)
            {
                minsteps = steps;
                return minsteps;
            }

            Span<int> coords = stackalloc int[]
            {
                c[0], c[1], c[2], c[3], c[4], c[5],
               // c[6], c[7], c[8], c[9], c[10], c[11],
               // c[12], c[13], c[14], c[15], c[16], c[17],
               // c[18], c[19], c[20], c[21], c[22], c[23],
            };

            State thisstate = PackState(coords);

            
            if (minmoves.ContainsKey(thisstate))
            {
                if (minmoves[thisstate] < steps)
                {
                    return 500;
                }
                else
                {
                    minmoves[thisstate] = steps;
                }
            }
            else
            {
                minmoves[thisstate] = steps;
            }
            foreach ((int dx, int dy) in moves)
            {
                if ((dx != 0 && dx != lastmove.dx * -1) || (dy != 0 && dy != lastmove.dy * -1))
                //if (dx != lastmove.dx * -1 && dy != lastmove.dy * -1)
                {
                    List<(int x, int y)> newpos = new List<(int x, int y)>();
                    bool botmoved = false;
                    foreach ((int curx, int cury) in botpos)
                    {
                        int newx = curx + dx;
                        int newy = cury + dy;

                        if (grid[newx, newy] != "#")
                        {
                            botmoved = true;
                            newpos.Add((newx, newy));
                        }
                        else
                        {
                            
                            newpos.Add((curx, cury));
                        }
                    }
                    if (botmoved)
                    {
                        int thissteps = CountStepsBroadcast(grid, newpos, steps + 1, (dx, dy));
                        if (thissteps < minsteps)
                        {
                            minsteps = thissteps;
                        }
                    }
                }
            }
            return minsteps;
        }

        int CountSteps(string[,] grid, int x, int y, int steps,  HashSet<(int, int)> visited)
        {

            int newx = 0;
            int newy = 0;
            
            if (grid[x,y] == "S")
            {
                return steps;
            }
            if (steps > minsteps)
            {
                return minsteps;
            }

            steps++;
            
            
            newx = x - 1;
            newy = y;
            
            HashSet<(int, int)> newvisited = new HashSet<(int, int)>(visited);
            newvisited.Add((x, y));
            if (grid[newx, newy] != "#" && !newvisited.Contains((newx, newy)))
            {
                int thisstep = CountSteps(grid, newx, newy, steps, newvisited);
                if (thisstep < minsteps)
                {
                    minsteps = thisstep;
                }
            }

            newx = x + 1;
            newy = y;

            if (grid[newx, newy] != "#" && !newvisited.Contains((newx, newy)))
            {
                int thisstep = CountSteps(grid, newx, newy, steps , newvisited);
                if (thisstep < minsteps)
                {
                    minsteps = thisstep;
                }
            }

            newx = x;
            newy = y - 1;

            if (grid[newx, newy] != "#" && !newvisited.Contains((newx, newy)))
            {
                int thisstep = CountSteps(grid, newx, newy, steps , newvisited);
                if (thisstep < minsteps)
                {
                    minsteps = thisstep;
                }
            }

            newx = x;
            newy = y + 1;

            if (grid[newx, newy] != "#" && !newvisited.Contains((newx, newy)))
            {
                int thisstep = CountSteps(grid, newx, newy, steps , newvisited);
                if (thisstep < minsteps)
                {
                    minsteps = thisstep;
                }
            }
            return minsteps;
        }

        public static string[,] GetGridFromList(List<string> gridlist)
        {
            
            string ln = "";
            int r = 0;
            int c = 0;

            ln = gridlist[0];
            r++;
            c = ln.Length;
            r = gridlist.Count();

            string[,] grid = new string[c, r];

            r = 0;
            c = 0;

            foreach (string gridrow in gridlist)
            {

                for (c = 0; c < ln.Length; c++)
                {
                    grid[c, r] = gridrow.Substring(c, 1);
                }
                r++;
            }

            return grid;
        }

    static State PackState(ReadOnlySpan<int> coords)
    {
        ulong a = 0, b = 0, c = 0;

            for (int i = 0; i < 24; i++)
            {
                ulong value = (ulong)coords[i];

                int bit = i * 6;

                if (bit < 64)
                {
                    a |= value << bit;

                    if (bit > 58)
                        b |= value >> (64 - bit);
                }
                else if (bit < 128)
                {
                    bit -= 64;
                    b |= value << bit;

                    if (bit > 58)
                        c |= value >> (64 - bit);
                }
                else
                {
                    c |= value << (bit - 128);
                }
            }

            return new State(a, b, c);
        }

    public readonly struct State : IEquatable<State>
    {
        public readonly ulong A;
        public readonly ulong B;
        public readonly ulong C;

    public State(ulong a, ulong b, ulong c)
    {
        A = a;
        B = b;
        C = c;
    }

        public bool Equals(State other) =>
            A == other.A &&
            B == other.B &&
            C == other.C;

        public override bool Equals(object? obj) =>
            obj is State other && Equals(other);

        public override int GetHashCode() =>
            HashCode.Combine(A, B, C);
}
    }
}
