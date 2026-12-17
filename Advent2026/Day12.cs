using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;

namespace AdventCode
{
    
    
    class Rooms
    {
        public List<string> recursive = new List<string>();
        public string[,] maze = new string[0,0];
        public long LR = long.MaxValue/2;
        public long RL = long.MaxValue/2;
        public long LT = long.MaxValue/2;
        public long TL = long.MaxValue/2;
        public long LB = long.MaxValue/2;
        public long BL = long.MaxValue/2;
        public long BT = long.MaxValue/2;
        public long TB = long.MaxValue/2;
        public long TR = long.MaxValue/2;
        public long RT = long.MaxValue/2;
        public long BR = long.MaxValue/2;
        public long RB = long.MaxValue/2;
        public bool valid = false;
        public bool left = false;
        public bool right = false;
        public bool top = false;
        public bool bot  = false;

        public Dictionary<string, long> paths = new Dictionary<string, long>();

    }

    class Day12:DayClass
    {

        long maxstep = long.MaxValue/2;
        public override string Part1()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            StreamReader sr = new StreamReader("c:\\temp\\advent_2026\\advent_2026_" + this.GetType().Name + ".txt");

            string? ln = "";
            Dictionary<string, Rooms> drooms= new Dictionary<string, Rooms>();
            
            string Room = "";
            List<string> rows = new List<string>();
            List<string> maze = new List<string>();
            while ((ln = sr.ReadLine()) != null)
            {
                if (ln.Contains("Room"))
                {
                    Room = ln.Substring(6,1);
                }
                else if (ln != "")
                {
                    if (ln.Contains("#"))
                    {
                        maze.Add(ln);
                    }
                    else
                    {
                        rows.Add(ln);
                    }
                }
                if (ln == "" && maze.Count > 0)
                {
                    Rooms thisroom  = new Rooms();
                    thisroom.maze = GetGridFromList(maze,0);
                    thisroom.recursive = new List<string>(rows);
                    GetShortestPathsMaze(thisroom);

                    drooms.Add(Room, thisroom);
                    
                    for (int i = 0; i < 10; i++)
                    {
                        string newroom = Room + "_" + i.ToString();
                        thisroom  = new Rooms();
                        thisroom.maze = GetGridFromList(rows, i);

                        drooms.Add(newroom, thisroom);
                    }
                    rows.Clear();
                    maze.Clear();
                    
                }
                
            }

            for (int i = 0; i < 10; i++)
            {
                foreach(string r in drooms.Keys)
                {
                    if (r.Contains("_" + i.ToString()))
                    {
                        GetShortestPaths(drooms, drooms[r]);
                    }
                }                
            }
            



            
            sr.Close();
            
            sw.Stop();

            
            string ret = "Answer : " + (drooms["T_8"].LR-1).ToString();
            ret += Environment.NewLine + "Time: " + sw.ElapsedMilliseconds.ToString();
            return ret;
        }

        public override string Part2()
        {

            string ret = "";
            return ret;

        }

        public string[,] GetGridFromList(List<string> glist, int level)
        {
            // start from 0,0


            string ln = "";
            int r = 0;
            int c = 0;

            r++;
            c = glist[0].Length;
            r = glist.Count;
            
            string[,] grid = new string[c, r];

            r = 0;
            c = 0;

            for (int i = 0; i < glist.Count; i++)
            {
                ln = glist[i];
               for (c = 0; c < ln.Length; c++)
                {
                    if (level == 0)
                    {
                        grid[c, r] = ln.Substring(c, 1);    
                    }
                    else
                    {
                        grid[c, r] = ln.Substring(c, 1) + "_" + (level-1).ToString();    
                    }
                    
                }
                r++;
            }
            return grid;
        }

        void GetShortestPaths(Dictionary<string, Rooms> drooms, Rooms room)
        {
            
            // paths from middle of each side
            // need to find LT, LR, LB, BR, TR, TB

            int full = room.maze.GetLength(0)-1;
            int mid = full/2;

            int x = 0;
            int y = 0;

            // flood fill from each of 4 positions.
            // L 
            x= 0; 
            y=mid;

            string[,] g1 = (string[,])room.maze.Clone();
            long[,] g2 = new long[0,0];
            //g[x,y] = "1";
            g2 = FloodFill(drooms, g1, x, y, "L");
            long steps = 0;
            steps =   g2[mid, 0];
            if (steps < maxstep)
            {
                room.LT = steps;
                room.TL = steps;
                room.left = true;
                room.top = true;
                room.valid = true;
            }


            steps = g2[full, mid];
            if (steps < maxstep)
            {
                room.LR = steps;
                room.RL = steps;
                room.left = true;
                room.right = true;
                room.valid = true;
            }


            steps = g2[mid, full];
            if (steps < maxstep)
            {
                room.LB = steps;
                room.BL = steps;
                room.left = true;
                room.bot = true;
                room.valid = true;
            }
            
            x = mid;
            y = 0;
            g1 = (string[,])room.maze.Clone();;
            g2 = FloodFill(drooms, g1, x, y, "T");

            steps = g2[full, mid];
            if (steps < maxstep)
            {
                room.TR = steps;
                room.RT = steps;
                room.right = true;
                room.top = true;
            }
            
            steps = g2[mid, full];
            if (steps < maxstep)
            {
                room.TB = steps;
                room.BT = steps;
                room.bot = true;
                room.top = true;
            }

            x = mid;
            y = full;
            g1 = (string[,])room.maze.Clone();;
            g2 = FloodFill(drooms, g1, x, y, "B");

            steps = g2[full, mid];
            if (steps < maxstep)
            {
                room.BR = steps;
                room.RB = steps;
                room.bot = true;
                room.right = true;
            }

            room.paths["LT"] = room.LT;
            room.paths["TL"] = room.TL;
            room.paths["LR"] = room.LR;
            room.paths["RL"] = room.RL;
            room.paths["LB"] = room.LB;
            room.paths["BL"] = room.BL;
            room.paths["TR"] = room.TR;
            room.paths["RT"] = room.RT;
            room.paths["TB"] = room.TB;
            room.paths["BT"] = room.BT;
            room.paths["BR"] = room.BR;
            room.paths["RB"] = room.RB;
        }


        void GetShortestPathsMaze(Rooms room)
        {
            
            // paths from middle of each side
            // need to find LT, LR, LB, BR, TR, TB

            int full = room.maze.GetLength(0)-1;
            int mid = full/2;

            int x = 0;
            int y = 0;

            // flood fill from each of 4 positions.
            // L 
            x= 0; 
            y=mid;

            string[,] g = (string[,])room.maze.Clone();;
            g[x,y] = "1";
            FloodFillMaze(g, x, y);

            int steps = 0;
            if (int.TryParse(g[mid, 0], out steps))
            {
                room.LT = steps;
                room.TL = steps;
                room.valid = true;
                room.left = true;
                room.top = true;
            }
            
            if (int.TryParse(g[full, mid], out steps))
            {
                room.LR = steps;
                room.RL = steps;
                room.valid = true;
                room.left = true;
                room.right = true;
            }

            if (int.TryParse(g[mid, full], out steps))
            {
                room.LB = steps;
                room.BL = steps;
                room.valid = true;
                room.left = true;
                room.bot = true;
            }

            x = mid;
            y = 0;
            g = (string[,])room.maze.Clone();;
            g[x,y] = "1";
            FloodFillMaze(g, x, y);
            if (int.TryParse(g[full, mid], out steps))
            {
                room.TR = steps;
                room.RT = steps;
                room.right = true;
                room.top = true;
                room.valid = true;
            }

            if (int.TryParse(g[mid, full], out steps))
            {
                room.TB = steps;
                room.BT = steps;
                room.valid = true;
                room.bot = true;
                room.top = true;
            }

            x = mid;
            y = full;
            g = (string[,])room.maze.Clone();;
            g[x,y] = "1";
            FloodFillMaze(g, x, y);

            if (int.TryParse(g[full, mid], out steps))
            {
                room.BR = steps;
                room.RB = steps;
                room.bot = true;
                room.right = true;
            }

            room.paths["LT"] = room.LT;
            room.paths["TL"] = room.TL;
            room.paths["LR"] = room.LR;
            room.paths["RL"] = room.RL;
            room.paths["LB"] = room.LB;
            room.paths["BL"] = room.BL;
            room.paths["TR"] = room.TR;
            room.paths["RT"] = room.RT;
            room.paths["TB"] = room.TB;
            room.paths["BT"] = room.BT;
            room.paths["BR"] = room.BR;
            room.paths["RB"] = room.RB;

        }

        void FloodFillMaze(string[,] grid, int curx, int cury)
        {
            Queue<(int x, int y)> q = new Queue<(int x, int y)>();

            q.Enqueue((curx, cury));
            
            int newx =0;
            int newy = 0;

            List<(int, int)> moves = new List<(int, int)>();

            moves.Add((1, 0));
            moves.Add((-1, 0));
            moves.Add((0, 1));
            moves.Add((0, -1));

            while (q.TryDequeue(out (int x, int y) curpos))
            {
                int steps = int.Parse(grid[curpos.x, curpos.y]);


                foreach ((int dx, int dy) in moves)
                {
                    newx = curpos.x + dx;
                    newy = curpos.y + dy;
                    if (newx >= 0 && newx < grid.GetLength(0) && newy >= 0 && newy < grid.GetLength(1))
                    {
                        if (grid[newx, newy]==".")
                        {
                            grid[newx, newy] = (steps+1).ToString();
                            q.Enqueue((newx, newy));
                        }
        
                    }
                }
            }
        }

        long[,] FloodFill(Dictionary<string, Rooms> drooms, string[,] grid, int curx, int cury, string fr)
        {
            Queue<(int x, int y, string f)> q = new Queue<(int x, int y, string f)>();

            q.Enqueue((curx, cury, fr));
            
            int newx =0;
            int newy = 0;

            int full = grid.GetLength(0)-1;
            int mid = full/2;
            

            List<(int, int)> moves = new List<(int, int)>();
           
            long[,] newg = new long[grid.GetLength(0), grid.GetLength(1)];

            for (int r = 0; r < grid.GetLength(0); r++)
            {
                for (int c = 0; c < grid.GetLength(1); c++)
                {
                    newg[r, c] = maxstep;
                }
            }
            
            
            Dictionary<(int, int, string), long> mins = new Dictionary<(int, int, string), long>();
            mins[(curx, cury, fr)] = 0;

            while (q.TryDequeue(out (int x, int y, string f) curpos))
            {
                if (drooms[grid[curpos.x, curpos.y]].right && curpos.f != "R")
                {
                    newx = curpos.x + 1;
                    newy = curpos.y;
                    if (newx >= 0 && newx < grid.GetLength(0) && newy >= 0 && newy < grid.GetLength(1))
                    {
                        if (drooms[grid[newx, newy]].left && curpos.f != "R")
                        {
                            long step = drooms[grid[curpos.x, curpos.y]].paths[curpos.f + "R"];
                            if (step  < maxstep)
                            {
                                if (mins.ContainsKey((newx, newy, curpos.f)))
                                {
                                    if (mins[curpos] + step < mins[(newx, newy, curpos.f)])
                                    {
                                        mins[(newx, newy, "L")] = mins[curpos] + step;    
                                        q.Enqueue((newx, newy, "L"));
                                    }    
                                }
                                else
                                {
                                    mins[(newx, newy, "L")] = mins[curpos] + step;
                                    q.Enqueue((newx, newy, "L"));

                                    UpdateGrid(newg, "L", newx, newy,  full, mid, mins[curpos] + step, drooms[grid[newx, newy]].paths);
                                    
                                }
                            }
                        }
                    }
                }

                newx = curpos.x - 1;
                newy = curpos.y;
                if (newx >= 0 && newx < grid.GetLength(0) && newy >= 0 && newy < grid.GetLength(1))
                {
                    if (drooms[grid[newx, newy]].right && curpos.f != "L")
                    {
                        long step = drooms[grid[curpos.x, curpos.y]].paths[curpos.f + "L"];
                        if (step  < maxstep)
                        {
                            if (mins.ContainsKey((newx, newy, curpos.f)))
                            {
                                if (mins[curpos] + step < mins[(newx, newy, curpos.f)])
                                {
                                    mins[(newx, newy, "R")] = mins[curpos] + step;    
                                    q.Enqueue((newx, newy, "R"));
                                }    
                            }
                            else
                            {
                                mins[(newx, newy, "R")] = mins[curpos] + step;
                                q.Enqueue((newx, newy, "R"));

                                UpdateGrid(newg, "R", newx, newy,  full, mid, mins[curpos] + step, drooms[grid[newx, newy]].paths);
                            }
                        }
                    }
                }
                
                newx = curpos.x;
                newy = curpos.y + 1;
                if (newx >= 0 && newx < grid.GetLength(0) && newy >= 0 && newy < grid.GetLength(1))
                {
                    if (drooms[grid[newx, newy]].top && curpos.f != "B")
                    {
                        long step = drooms[grid[curpos.x, curpos.y]].paths[curpos.f + "B"];
                        if (step  < maxstep)
                        {
                            if (mins.ContainsKey((newx, newy, curpos.f)))
                            {
                                if (mins[curpos] + step < mins[(newx, newy, curpos.f)])
                                {
                                    mins[(newx, newy, "T")] = mins[curpos] + step;    
                                    q.Enqueue((newx, newy, "T"));
                                }    
                            }
                            else
                            {
                                mins[(newx, newy, "T")] = mins[curpos] + step;
                                q.Enqueue((newx, newy, "T"));

                                UpdateGrid(newg, "T", newx, newy,  full, mid, mins[curpos] + step, drooms[grid[newx, newy]].paths);
                            }
                        }
                    }
                }

                newx = curpos.x;
                newy = curpos.y - 1;
                if (newx >= 0 && newx < grid.GetLength(0) && newy >= 0 && newy < grid.GetLength(1))
                {
                    if (drooms[grid[newx, newy]].bot && curpos.f != "T")
                    {
                        long step = drooms[grid[curpos.x, curpos.y]].paths[curpos.f + "T"];
                        
                        if (step  < maxstep)
                        {
                            if (mins.ContainsKey((newx, newy, curpos.f)))
                            {
                                if (mins[curpos] + step < mins[(newx, newy, curpos.f)])
                                {
                                    mins[(newx, newy, "B")] = mins[curpos] + step;    
                                    q.Enqueue((newx, newy, "B"));
                                }    
                            }
                            else
                            {
                                mins[(newx, newy, "B")] = mins[curpos] + step;
                                q.Enqueue((newx, newy, "B"));

                                UpdateGrid(newg, "B", newx, newy,  full, mid, mins[curpos] + step, drooms[grid[newx, newy]].paths);
                            }
                        }
                    }
                }

            }


            return newg;

        }

        
    

        void UpdateGrid(long[,] grid, string from, int newx, int newy, int full, int mid, long steps, Dictionary<string, long> paths)
        {
            if (newx == full && newy == mid)
            {
                if (from != "R")
                    grid[newx, newy] =  steps +  paths[from + "R"] ;
            }
            
            if (newx == mid  && newy == 0)
            {
                if (from != "T")
                    grid[newx, newy] =  steps +  paths[from + "T"];
            }

            if (newx == mid && newy == full)
            {
                if (from != "B")
                    grid[newx, newy] =  steps +  paths[from + "B"];
            }

            if (newx == 0 && newy == mid)
            {
                if (from != "L")
                {
                    grid[newx, newy] =  steps +  paths[from + "L"];    
                }
                
            }

        }
    }

}
