using LINQTut08.Shared;
using System;
using System.Linq;

namespace LINQTut08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // RunGroupByExample();
            // RunLookupExample();
            RunGroupByWithQuerySyntax();

        }
        // the defferacne between GroupBy and ToLookup is that GroupBy returns an IEnumerable<IGrouping<TKey, TElement>>
        // while ToLookup returns an ILookup<TKey, TElement>. The main difference is that ILookup<TKey, TElement> 
        // is a more efficient data structure for lookups, while IEnumerable<IGrouping<TKey, TElement>> is more flexible 
        // and can be used for more complex operations. In general, if you need to perform lookups on the grouped data, 
        // you should use ToLookup. If you need to perform more complex operations on the grouped data, you should use GroupBy.
        private static void RunGroupByExample()
        {
            Console.WriteLine();
            Console.WriteLine("+++++++++++++++++++++++");
            Console.WriteLine("GroupBy (Method Syntax");
            Console.WriteLine("+++++++++++++++++++++++");
            Console.WriteLine();

            var employees = Repository.LoadEmployees();
            var result = employees.GroupBy(x => x.Department);
            foreach (var item in result) // results mean group of employees in the same department AND item is the group of employees in the same department
            {
                item.Print($"Employee in '{item.Key}' Department");
            }
        }

        private static void RunLookupExample()
        {
            Console.WriteLine();
            Console.WriteLine("+++++++++++++++++++++++");
            Console.WriteLine("ToLookup (Method Syntax)");
            Console.WriteLine("+++++++++++++++++++++++"); 
            Console.WriteLine();

            var employees = Repository.LoadEmployees(); 
            var result = employees.ToLookup(x => x.Department);
            foreach (var item in result) 
            {
                item.Print($"Employee in '{item.Key}' Department");
            }
        }

        private static void RunGroupByWithQuerySyntax()
        {
            Console.WriteLine();
            Console.WriteLine("+++++++++++++++++++++++");
            Console.WriteLine("GroupBy (Query Syntax");
            Console.WriteLine("+++++++++++++++++++++++"); 
            Console.WriteLine();

            var employees = Repository.LoadEmployees();
            var result = from emp in employees
                         group emp by emp.Department;
            
            foreach (var item in result)
            {
                item.Print($"Employee in '{item.Key}' Department");
            }
        }
    }
}
