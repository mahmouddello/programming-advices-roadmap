using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace _02___Collections.Exercises
{
    internal class Exercise_D8
    {
        /*
         * Create 100,000 Person { Id, Name } objects. Look up 10,000 random IDs using people.Find(...) and then using Dictionary<int, Person>. 
         * Measure both with Stopwatch. Also measure the time to build each. 
         * Explain the results and when the dictionary's extra build cost is worth it.
         */

        public class Person
        {
            public int Id { get; set; }
            public string Name { get; set; }

            public Person(int id, string name)
            {
                Id = id;
                Name = name;
            }
        }

        static void Main(string[] args)
        {
            const int PeopleCount = 100000;
            const int LookupCount = 10000;

            // 1. Build the list (timed)
            var sw = Stopwatch.StartNew();
            var people = new List<Person>(PeopleCount);
            for (int i = 1; i <= PeopleCount; i++)
                people.Add(new Person(i, "Person " + i));

            sw.Stop();
            Console.WriteLine($"Build list:\t{sw.Elapsed.TotalMilliseconds:F2} ms (count = {people.Count})");

            // 2. Build the dictionary (timed)
            sw.Restart();
            Dictionary<int, Person> byId = people.ToDictionary(p => p.Id);
            sw.Stop();
            Console.WriteLine($"Build dictionary: {sw.Elapsed.TotalMilliseconds:F2} ms (count = {byId.Count})");

            // 3. One Random, one array of IDs, used by BOTH tests
            var random = new Random(12345);              // fixed seed: repeatable runs
            int[] ids = new int[LookupCount];
            for (int i = 0; i < ids.Length; i++)
                ids[i] = random.Next(1, PeopleCount + 1);

            // 4. Warm-up (JIT)
            people.Find(p => p.Id == ids[0]);
            Person warm; byId.TryGetValue(ids[0], out warm);

            // 5. List lookups
            int found = 0;
            sw.Restart();
            foreach (int id in ids)
            {
                Person p = people.Find(x => x.Id == id);
                if (p != null) found++;
            }
            sw.Stop();
            Console.WriteLine($"List lookups:       {sw.Elapsed.TotalMilliseconds:F2} ms (found {found})");


            // 6. Dictionary lookups
            found = 0;
            sw.Restart();
            foreach (int id in ids)
            {
                Person p;
                if (byId.TryGetValue(id, out p)) found++;
            }
            sw.Stop();
            Console.WriteLine($"Dictionary lookups: {sw.Elapsed.TotalMilliseconds:F2} ms (found {found})");
        }

    }
}
