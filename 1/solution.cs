
class Program {
    static void PartOne(string[] input) {
        var d = new Dictionary<string, int>{};

        foreach (var l in input) {
            if ( !d.ContainsKey(l) ) { d.Add(l, 0); }
            d[l] += 1;
        }

        d.Add("0", 0); // add a compare value

        // create array that holds keys with the most common
        const int cap = 3;
        string[]? most_common = new string[cap];

        // fill array with "0"s to compare to
        for (int i = 0; i < most_common.Length; i++) {
            most_common[i] = "0";
        }

        foreach (var kv in d) {
            //Console.WriteLine($"{kv.Key} : {kv.Value}");
            AddItem(most_common, kv.Key, d, GreaterThan);
        }

        int product = 1;
        for (int i = 0; i < most_common.Length; i++) {
            //Console.WriteLine($"{i}: {most_common[i]}");
            product = product * int.Parse(most_common[i]);
        }
        Console.WriteLine(product);
    } // End PartOne

    static void PartTwo(string[] input) {
        var d = new Dictionary<string, int>{};

        foreach (var l in input) {
            if ( !d.ContainsKey(l) ) { d.Add(l, 0); }
            d[l] += 1;
        }

        d.Add("0", int.MaxValue); // add a compare value

        // create array that holds keys for least common keys
        const int cap = 3;
        string[]? least_common = new string[cap];

        // fill array with "0"s to compare to
        for (int i = 0; i < least_common.Length; i++) {
            least_common[i] = "0";
        }

        foreach (var kv in d) {
            //Console.WriteLine($"{kv.Key} : {kv.Value}");
            AddItem(least_common, kv.Key, d, LessThan);
        }

        int product = 1;
        for (int i = 0; i < least_common.Length; i++) {
            //Console.WriteLine($"{i}: {least_common[i]}");
            product = product * int.Parse(least_common[i]);
        }
        Console.WriteLine(product);
    } // End PartTwo

    static bool GreaterThan(int a, int b) {
        return a > b;
    }

    static bool LessThan(int a, int b) {
        return a < b;
    }

    static void AddItem(string[] a, string k, 
            Dictionary<string, int> d, Func<int, int, bool> predicate) {
        // goes through array a and compares value of element at i to k's value in d
        // replaces it if bigger and moves replaced and all subsequent values
        // to next index

        for (int i = 0; i < a.Length; i++) {
            string k2 = a[i];
            if ( predicate(d[k], d[k2]) ) {
            //if ( d[k] > d[k2] ) {

                string prev = a[i];
                string tmp;
                a[i] = k;

                // DEBUG
                //Console.WriteLine($"at idx:{i} {prev} ({d[prev]}) is replaced with {k}({d[k]})");

                for (int j = i + 1; j < a.Length; j++) {
                    tmp = a[j];
                    a[j] = prev;

                    // DEBUG
                    //Console.WriteLine($"\tat idx:{j} {tmp} is replaced with {prev}");

                    prev = tmp;
                }
                return;
            }
        }
    } // End  AddCommon

    static void Main(string[] args) {

        string[] lines = File.ReadAllLines("input", System.Text.Encoding.UTF8)[..^1];
        if (args.Length > 0) {
            if (args[0] == "1") {
                PartOne(lines);
            }
            else if (args[0] == "2") {
                PartTwo(lines);
            }
        }
        else {
            Console.WriteLine("Usage: dotnet run <name>.cs 1|2");
        }
    } // End static void Main
} // End Class Program

