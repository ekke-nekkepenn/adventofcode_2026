
class Program {
    static void Main() {

        string[] lines = File.ReadAllLines("input", System.Text.Encoding.UTF8)[..^1];
        var d = new Dictionary<string, int>{};

        foreach (var l in lines) {
            if ( !d.ContainsKey(l) ) { d.Add(l, 0); }
            d[l] += 1;
        }

        d.Add("0", 0); // add a compare value

        // create sorted array that holds keys with the most occurences
        const int cap = 3;
        string[]? most_occurences = new string[cap];

        // fill array with "0"s to compare to
        for (int i = 0; i < most_occurences.Length; i++) {
            most_occurences[i] = "0";
        }

        foreach (var kv in d) {
            //Console.WriteLine($"{kv.Key} : {kv.Value}");
            idk_what_to_name_it(most_occurences, kv.Key, d);
        }

    static void idk_what_to_name_it(string[] a, string k, Dictionary<string, int> d) {
        // goes through array a and compares each a[i]'s value to k's value
        // replaces it if bigger and moves replaced and value and all following values
        // to next index

        for (int i = 0; i < a.Length; i++) {
            string k2 = a[i];
            if ( d[k] > d[k2] ) {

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
        


    }

    int product = 1;
    for (int i = 0; i < most_occurences.Length; i++) {
        //Console.WriteLine($"{i}: {most_occurences[i]}");
        product = product * int.Parse(most_occurences[i]);
    }
    Console.WriteLine(product);

    
    } // End static void Main
} // End Class Program

