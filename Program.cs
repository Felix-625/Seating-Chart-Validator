using System;
using System.Collections.Generic;

namespace SeatingChartValidator
{
    public class SeatingPlan
    {
        private string[,] grid;
        private int rows, cols;
        private List<string> names;
        private Dictionary<string, List<string>> mustSitWith;
        private Dictionary<string, List<string>> mustSeparate;

        public SeatingPlan(int rows, int cols, List<string> names,
                           List<(string, string)> friends, List<(string, string)> enemies)
        {
            this.rows = rows;
            this.cols = cols;
            this.names = names;
            grid = new string[rows, cols];

            mustSitWith = new Dictionary<string, List<string>>();
            mustSeparate = new Dictionary<string, List<string>>();

            foreach (var (a, b) in friends)
            {
                if (!mustSitWith.ContainsKey(a)) mustSitWith[a] = new List<string>();
                if (!mustSitWith.ContainsKey(b)) mustSitWith[b] = new List<string>();
                mustSitWith[a].Add(b);
                mustSitWith[b].Add(a);
            }

            foreach (var (a, b) in enemies)
            {
                if (!mustSeparate.ContainsKey(a)) mustSeparate[a] = new List<string>();
                if (!mustSeparate.ContainsKey(b)) mustSeparate[b] = new List<string>();
                mustSeparate[a].Add(b);
                mustSeparate[b].Add(a);
            }
        }

        // Try to assign seats via backtracking
        public bool AssignSeats(int index = 0)
        {
            if (index >= names.Count) return true; // All seated

            string person = names[index];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (grid[r, c] == null)
                    {
                        grid[r, c] = person;
                        if (IsValid(r, c, person))
                        {
                            if (AssignSeats(index + 1)) return true;
                        }
                        grid[r, c] = null; // backtrack
                    }
                }
            }
            return false;
        }

        // Validate placement
        private bool IsValid(int row, int col, string person)
        {
            int[] dr = { -1, 1, 0, 0 };
            int[] dc = { 0, 0, -1, 1 };

            // Check friends must sit together
            if (mustSitWith.ContainsKey(person))
            {
                foreach (var friend in mustSitWith[person])
                {
                    if (names.Contains(friend))
                    {
                        // If friend already seated, check adjacency
                        if (FindPosition(friend, out int fr, out int fc))
                        {
                            bool adjacent = false;
                            for (int i = 0; i < 4; i++)
                            {
                                if (fr + dr[i] == row && fc + dc[i] == col)
                                {
                                    adjacent = true;
                                    break;
                                }
                            }
                            if (!adjacent) return false;
                        }
                    }
                }
            }

            // Check enemies must be apart
            if (mustSeparate.ContainsKey(person))
            {
                foreach (var enemy in mustSeparate[person])
                {
                    if (FindPosition(enemy, out int er, out int ec))
                    {
                        for (int i = 0; i < 4; i++)
                        {
                            if (er + dr[i] == row && ec + dc[i] == col)
                            {
                                return false; // enemy is adjacent
                            }
                        }
                    }
                }
            }

            return true;
        }

        // Find seat of a person
        private bool FindPosition(string name, out int row, out int col)
        {
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (grid[r, c] == name)
                    {
                        row = r;
                        col = c;
                        return true;
                    }
                }
            }
            row = col = -1;
            return false;
        }

        // Print final seating grid
        public void PrintGrid()
        {
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Console.Write((grid[r, c] ?? "EMPTY").PadRight(10));
                }
                Console.WriteLine();
            }
        }
    }

    public static class Program
    {
        public static void Main()
        {
            var names = new List<string> { "Alice", "Bob", "Charlie", "Diana" };
            var friends = new List<(string, string)> { ("Alice", "Bob") };
            var enemies = new List<(string, string)> { ("Charlie", "Diana") };

            SeatingPlan plan = new SeatingPlan(2, 2, names, friends, enemies);

            if (plan.AssignSeats())
            {
                Console.WriteLine("Seating arrangement found:");
                plan.PrintGrid();
            }
            else
            {
                Console.WriteLine("Impossible to assign seats with given constraints.");
            }
        }
    }
}

