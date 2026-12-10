
using System.Dynamic;
using System.Globalization;
using System.Reflection.Metadata;

class Programm
{
    static void PartOne(string input)
    {
        var waypoints = new WayPoints(wp: "roygbv");

        foreach (var c in input)
        {
            waypoints.GoToNextWP(c);
        }

        Console.WriteLine(waypoints.Distance);


    }
    static void PartTwo(string input)
    {

    }


    public class WayPoints
    {
        int distance, pos;
        string wp;

        public WayPoints(string wp)
        {
            this.Distance = 0;
            this.pos = 0;
            this.wp = wp;
        }

        public int Distance
        {
            get { return this.distance; }
            set { this.distance = value; }
        }

        public int Pos
        {
            get { return this.pos; }
            set
            {
                this.pos = value % this.wp.Length;
            }
        }

        public void GoToNextWP(char wp)
        {
            while (true)
            {
                this.Pos++;
                this.Distance++;

                char c = this.wp[this.Pos];
                if (c == wp)
                {
                    return;
                }
            }

        }
    }


    static void Main(string[] args)
    {
        if (args.Length > 0)
        {
            // remove '\n' at the end
            string input = File.ReadAllText("input")[..^1];
            if (args[0] == "1")
            {
                PartOne(input);
            }
            else if (args[0] == "2")
            {
                PartTwo(input);
            }
        }
        else
        {
            Console.WriteLine("Usage: dotnet run <name>.cs 1|2");
        }

    }

} // End class Programm