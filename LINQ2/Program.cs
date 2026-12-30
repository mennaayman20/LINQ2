using static LINQ2.DataSource.Source;
using LINQ2.Models;
//using System.Diagnostics.Metrics;
//using System.Drawing;
//using System.Globalization;
//using System.Xml.Linq;
namespace LINQ2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Get top 3 most expensive products
            var top3Expensive = ProductList
                .OrderByDescending(p => p.UnitPrice)
                .Take(3);
            foreach (var p in top3Expensive)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

            // 2. Show page 2 of products, with page size = 5
            int pageSize = 5;
            int pageNumber = 2;
            var page2Products = ProductList
                .Skip((pageNumber - 1) * pageSize) // Skip 5
                .Take(pageSize);
            foreach (var p in page2Products)
                Console.WriteLine($"{p.ProductID}: {p.ProductName}");

            // 3. Take products as long as UnitPrice < $25 (ordered by price)
            Console.WriteLine("\n=== Q3: TakeWhile UnitPrice < 25 ===");
            var under25 = ProductList
                .OrderBy(p => p.UnitPrice)
                .TakeWhile(p => p.UnitPrice < 25);
            foreach (var p in under25)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

            // 4. Check if ALL products in "Seafood" are in stock
            Console.WriteLine("\n=== Q4: All Seafood In Stock ===");
            var seafood = ProductList.Where(p => p.Category == "Seafood").ToList();
            bool allSeafoodInStock = seafood.Any() && seafood.All(p => p.UnitsInStock > 0);
            Console.WriteLine(allSeafoodInStock);

            // 5. Check if ID list contains 9
            Console.WriteLine("\n=== Q5: Contains 9 ===");
            int[] ids = { 3, 9, 13, 18 };
            Console.WriteLine(ids.Contains(9));

            // 6. Group products by Category and print count
            Console.WriteLine("\n=== Q6: GroupBy Category (Count) ===");
            var categoryCounts = ProductList.GroupBy(p => p.Category);
            foreach (var group in categoryCounts)
                Console.WriteLine($"{group.Key}: {group.Count()}");

            // 7. Group products by Category and project only product names
            Console.WriteLine("\n=== Q7: GroupBy Category (Names) ===");
            var namesByCategory = ProductList.GroupBy(p => p.Category, p => p.ProductName);
            foreach (var group in namesByCategory)
                Console.WriteLine($"{group.Key} -> {string.Join(", ", group)}");

            // 8. Categories with MORE THAN 3 products
            Console.WriteLine("\n=== Q8: Categories > 3 Products ===");
            var categoriesOver3 = ProductList
                .GroupBy(p => p.Category)
                .Where(g => g.Count() > 3)
                .Select(g => g.Key);
            Console.WriteLine(string.Join(", ", categoriesOver3));

            // 9. Query Syntax: group customers by Country -> { Country, Count, TotalOrderValue }
            Console.WriteLine("\n=== Q9: Customers By Country (Query Syntax) ===");
            var customersByCountry =
                from c in CustomerList
                group c by c.Country into g
                select new
                {
                    Country = g.Key,
                    Count = g.Count(),
                    TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total)) // غيّري Total لـ اسم الخاصية لو مختلف
                };
            foreach (var item in customersByCountry)
                Console.WriteLine($"{item.Country} | Count: {item.Count} | Total: {item.TotalOrderValue}");

            // 10. Total units in stock across all products
            Console.WriteLine("\n=== Q10: Total Units In Stock ===");
            Console.WriteLine(ProductList.Sum(p => p.UnitsInStock));

            // 11. Cheapest and Most Expensive product prices
            Console.WriteLine("\n=== Q11: Min & Max Price ===");
            Console.WriteLine($"Min: {ProductList.Min(p => p.UnitPrice)}, Max: {ProductList.Max(p => p.UnitPrice)}");

            // 12. Distinct list of all product categories
            Console.WriteLine("\n=== Q12: Distinct Categories ===");
            var distinctCategories = ProductList    .Select(p => p.Category).Distinct();
            Console.WriteLine(string.Join(", ", distinctCategories));

            // 13. Product IDs in setA but NOT in setB
            Console.WriteLine("\n=== Q13: setA Except setB ===");
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };
            Console.WriteLine(string.Join(", ", setA.Except(setB)));

            // 14. Countries in list1 but NOT in list2 (case-insensitive)
            Console.WriteLine("\n=== Q14: list1 Except list2 (IgnoreCase) ===");
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };
            var countriesOnlyInList1 = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine(string.Join(", ", countriesOnlyInList1));

            // 15. Dictionary<int, Product> by ProductID & retrieve ID = 18
            Console.WriteLine("\n=== Q15: Dictionary Product ID = 18 ===");
            var productsById = ProductList.ToDictionary(p => p.ProductID);
            if (productsById.TryGetValue(18, out var product18))
                Console.WriteLine($"{product18.ProductID} - {product18.ProductName}");
            else
                Console.WriteLine("Product 18 not found");

            // 16. First product with price > $50
            Console.WriteLine("\n=== Q16: First Price > 50 ===");
            var firstOver50 = ProductList.First(p => p.UnitPrice > 50);
            Console.WriteLine($"{firstOver50.ProductName} - {firstOver50.UnitPrice}");

            // 17. First product with price > $500 (null if not found)
            Console.WriteLine("\n=== Q17: FirstOrDefault Price > 500 ===");
            var firstOver500 = ProductList.FirstOrDefault(p => p.UnitPrice > 500);
            Console.WriteLine(firstOver500?.ProductName ?? "null");

            // 18. Multiplication table row for 7
            Console.WriteLine("\n=== Q18: Multiplication Table 7 ===");
            var multTable7 = Enumerable.Range(1, 12).Select(i => $"7 x {i} = {7 * i}");
            Console.WriteLine(string.Join(" | ", multTable7));

            // 19. Even numbers between 1 and 30
            Console.WriteLine("\n=== Q19: Evens 1..30 ===");
            var evens1To30 = Enumerable.Range(1, 30).Where(n => n % 2 == 0);
            Console.WriteLine(string.Join(", ", evens1To30));

            // 20. Concat first 3 product names with first 3 customer company names
            Console.WriteLine("\n=== Q20: Concat First 3 Names ===");
            var combinedNames = ProductList    
                .Take(3)
                .Select(p => p.ProductName)
                .Concat(CustomerList.Take(3).Select(c => c.CustomerName));
            Console.WriteLine(string.Join(", ", combinedNames));

            // 21. Zip product with customer by position
            Console.WriteLine("\n=== Q21: Zip Product & Customer ===");
            var salesPairs = ProductList.Zip(
                CustomerList    ,
                (p, c) => $"{p.ProductName} sold to {c.CustomerName}"
            );
            foreach (var line in salesPairs)
                Console.WriteLine(line);


        }
    }
}
