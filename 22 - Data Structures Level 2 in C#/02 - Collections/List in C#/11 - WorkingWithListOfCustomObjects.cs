using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02___Collections.List_in_C_
{
    public class Person2
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person2(string name, int age)
        {
            this.Name = name;
            this.Age = age;
        }

        public override string ToString()
        {
            return $"Name: {this.Name}, Age: {this.Age}";
        }
    }

    internal class _11___WorkingWithListOfCustomObjects
    {
        static void Main(string[] args)
        {
            List<Person2> people = new List<Person2>
            {
                new Person2("Alice", 18),
                new Person2("Hamdi", 22),
                new Person2("Ahmed", 19),
                new Person2("Alp", 21),
                new Person2("Mahmoud", 24),
                new Person2("Anas", 24),
            };

            // Iterating over the list and printing details of each person
            foreach (Person2 person in people)
                Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");

            // or using string.join with overriding .ToString in Person2 class
            Console.WriteLine(new string('-', 25));
            Console.WriteLine(string.Join("\n", people));

            // Using Find
            PrintDivider();
            Person2 person2 = people.Find(p => p.Name == "Mahmoud"); // Find here is a List method, not LINQ.
            if (person2 != null)
                Console.WriteLine("Found Person, Details:\n" + person2.ToString());

            // Finding and updating the age of a person named "Mahmoud"
            PrintDivider();
            Person2 searchResult = people.FirstOrDefault(p => p.Name == "Alp");
            if (searchResult != null)
            {
                searchResult.Age = 22;
                Console.WriteLine($"Updated {searchResult.Name}'s age to {searchResult.Age}");
            }

            // Using FindAll + Any
            PrintDivider();
            List<Person2> peopleOver20 = people.FindAll(p => p.Age > 20); // FindAll is a list method, not LINQ, while Any is.
            Console.WriteLine(
                peopleOver20.Any()
                    ? "People with age over 20:\n" + string.Join("\n", peopleOver20)
                    : "No People over 20"
            );

            // Using Any
            PrintDivider();
            bool containsMahmoud = people.Any(p => p.Name == "Mahmoud");
            Console.WriteLine(containsMahmoud ? "List contains Mahmoud" : "List doesn't contain Mahmoud");

            // Using Exists
            PrintDivider();
            bool existsOver25 = people.Exists(p => p.Age > 25);
            Console.WriteLine(existsOver25 ? "people over 25 exists" : "people are younger than 25");
        }

        static void PrintDivider()
        {
            Console.WriteLine(new string('-', 25));
        }
    }
}
