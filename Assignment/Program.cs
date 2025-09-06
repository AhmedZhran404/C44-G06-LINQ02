namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Aggregate Operators

            #region Q01

            // 1. Uses Count to get the number of odd numbers in the array

            /// int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            /// 
            /// var result = Arr.Count(N => N % 2 != 0);
            /// 
            /// result = (from num in Arr
            ///           where num % 2 != 0
            ///           select num).Count();
            /// 
            /// Console.WriteLine(result);

            #endregion

            #region Q02

            // 2.Return a list of customers and how many orders each has.

            /// var res = CustomerList.Select(order => new { order.CustomerName, Count = order.Orders.Count()});
            /// 
            /// res = from customer in CustomerList
            ///       select new
            ///       {
            ///           customer.CustomerName,
            ///           Count = customer.Orders.Count(),
            ///       };
            /// 
            /// foreach (var order in res)
            ///     Console.WriteLine(order);

            #endregion

            #region Q03

            // 3. Return a list of categories and how many products each has

            /// var res01 = ProductList.Select(p => new
            /// {
            ///     p.Category,
            ///     Count = p.Category.Count()
            /// }).Distinct();
            /// 
            /// var res02 = ProductList.GroupBy(p => p.Category)
            ///                        .Select(pGroup => new
            ///                        {
            ///                            pGroup.Key,
            ///                            Count = pGroup.Count()
            ///                        });
            /// 
            /// var res03 = from product in ProductList
            ///             group product by product.Category
            ///             into productGroup
            ///             select new
            ///             {
            ///                 productGroup.Key,
            ///                 Count = productGroup.Count()
            ///             };
            /// 
            /// foreach (var item in res03)
            ///     Console.WriteLine(item);

            #endregion

            #region Q04

            // 4. Get the total of the numbers in an array.

            /// int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            /// 
            /// var res = Arr.Sum();
            /// 
            /// res = (from num in Arr
            ///       select num).Sum();
            /// 
            /// Console.WriteLine(res);

            #endregion

            #region Q05

            // Get the total number of characters of all words in dictionary_english.txt
            // (Read dictionary_english.txt into Array of String First).

            /// string[] words = File.ReadAllLines("dictionary_english.txt");
            /// 
            /// var res = words.Sum(p => p.Count());
            /// 
            /// res = (from word in words
            ///        select word).Sum(p => p.Count());
            /// 
            /// res = (from word in words
            ///        select word.Count()).Sum();
            /// 
            /// res = (from word in words
            ///        select word.Length).Sum();
            /// 
            /// Console.WriteLine(res);

            #endregion

            #region Q06

            // 6. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            /// string[] words = File.ReadAllLines("dictionary_english.txt");
            /// 
            /// var res = words.Min(x => x.Length);
            /// 
            /// res = (from word in words
            ///        select word.Length).Min();
            /// 
            /// // var res01 = words
            /// //     .Select(w => new { Word = w, Count = w.Length })
            /// //     .OrderBy(x => x.Count)
            /// //     .First();
            /// // Console.WriteLine(res01);
            /// 
            /// foreach (var word in words)
            ///     Console.WriteLine(word);

            #endregion

            #region Q07

            // 7. Get the length of the longest word in dictionary_english.txt
            // (Read dictionary_english.txt into Array of String First).

            // string[] words = File.ReadAllLines("dictionary_english.txt");

            /// var res = words.Max(x => x.Length);
            /// 
            /// res = (from word in words
            ///        select word.Count()).Max();
            /// 
            /// //var res01 = words.Select(w => new { w, Count = w.Length }).OrderByDescending(x => x.Count).First();
            /// //
            /// //var res02 = (from word in words
            /// //             orderby word.Length descending
            /// //             select new { word, Count = word.Length }).First();
            /// 
            /// Console.WriteLine(res02);

            #endregion

            #region Q08
            // 8. Get the average length of the words in dictionary_english.txt
            // (Read dictionary_english.txt into Array of String First).

            /// string[] words = File.ReadAllLines("dictionary_english.txt");
            /// 
            /// var res = words.Average(w => w.Count());
            /// 
            /// res = (from word in words
            ///       select word.Length).Average();
            /// 
            /// Console.WriteLine(res);

            #endregion

            #region Q09

            // 9. Get the total units in stock for each product category.

            /// var res = ProductList.Where(p => p.UnitsInStock > 0)
            ///                      .GroupBy(pGroup => pGroup.Category)
            ///                      .Select(p => new
            ///                      {
            ///                          p.Key,
            ///                          TotalUnitsInStock = p.Sum(p => p.UnitsInStock)
            ///                      });
            /// 
            /// res = from product in ProductList
            ///       group product by product.Category
            ///       into productGroup
            ///       select new
            ///       {
            ///           productGroup.Key,
            ///           TotalUnitsInStock = productGroup.Sum(p => p.UnitsInStock)
            ///       };
            /// 
            /// foreach(var item in res) 
            ///     Console.WriteLine(item);

            #endregion

            #region Q10

            // 10. Get the cheapest price among each category's products

            /// var res = ProductList.GroupBy(pGroup => pGroup.Category)
            ///                      .Select(p => new
            ///                      {
            ///                          p.Key,
            ///                          CheapestPrice = p.Min(p => p.UnitPrice)
            ///                      });
            /// 
            /// var res = from product in ProductList
            ///           group product by product.Category
            ///           into pGroup
            ///           select new
            ///           {
            ///               pGroup.Key,
            ///               CheapestPrice = pGroup.Min(p => p.UnitPrice)
            ///           };
            /// 
            /// foreach (var item in res)
            ///     Console.WriteLine(item);

            #endregion

            #region Q11

            // 11. Get the products with the cheapest price in each category (Use Let)

            /// var res = from product in ProductList
            ///           group product by product.Category into pGroup
            ///           let minPrice = pGroup.Min(p => p.UnitPrice)
            ///           select new
            ///           {
            ///               Category = pGroup.Key,
            ///               CheapestPrice = minPrice
            ///           };
            /// // OR
            /// var res01 = from product in ProductList
            ///             group product by product.Category into pProduct
            ///             let minPrice = pProduct.Min(p => p.UnitPrice)
            ///             from prod in pProduct
            ///             where minPrice == prod.UnitPrice
            ///             select new
            ///             {
            ///                 prod.Category,
            ///                 prod.ProductName,
            ///                 prod.UnitPrice
            ///             };
            /// 
            /// foreach (var item in res01)
            ///     Console.WriteLine(item);
            /// 

            #endregion

            #region Q12

            // 12.Get the most expensive price among each category's products.

            /// var res = ProductList.GroupBy(p => p.Category)
            ///                      .Select(p => new
            ///                      {
            ///                          p.Key,
            ///                          ExpensivePrice = p.Max(p => p.UnitPrice)
            ///                      });
            /// 
            /// res = from product in ProductList
            ///       group product by product.Category
            ///       into pGroub
            ///       select new
            ///       {
            ///           pGroub.Key,
            ///           ExpensivePrice = pGroub.Max(p => p.UnitPrice)
            ///       };
            /// 
            /// 
            /// foreach (var item in res)
            ///     Console.WriteLine(item);
            ///     


            #endregion

            #region Q13

            // 13. Get the products with the most expensive price in each category.

            /// var res = ProductList.GroupBy(p => p.Category)
            ///                      .SelectMany(pGroup =>
            ///                      {
            ///                          var maxPrice = pGroup.Max(p => p.UnitPrice);
            /// 
            ///                          return pGroup.Where(p => p.UnitPrice == maxPrice)
            ///                                  .Select(p => new
            ///                                  {
            ///                                      Category = pGroup.Key,
            ///                                      ProductName = p.ProductName,
            ///                                      ExpensivePrice = p.UnitPrice
            ///                                  });
            ///                      });
            /// 
            /// res = from product in ProductList
            ///       group product by product.Category
            ///       into pGroup
            ///       let maxPrice = pGroup.Max(p => p.UnitPrice)
            ///       from p in pGroup
            ///       where p.UnitPrice == maxPrice
            ///        select new
            ///        {
            ///            Category = pGroup.Key,
            ///            ProductName = p.ProductName,
            ///            ExpensivePrice = p.UnitPrice
            ///        };
            /// 
            /// 
            ///  foreach (var item in res)
            ///      Console.WriteLine(item);

            #endregion

            #region Q14

            // 14. Get the average price of each category's products.

            /// var res = ProductList.GroupBy(p => p.Category)
            ///                      .Select(p => new
            ///                      {
            ///                          p.Key,
            ///                          AveragePrice = p.Average(p => p.UnitPrice)
            ///                      });
            /// 
            /// res = from product in ProductList
            ///       group product by product.Category
            ///       into PGroup
            ///       select new
            ///       {
            ///           PGroup.Key,
            ///           AveragePrice = PGroup.Average(p => p.UnitPrice)
            ///       };
            /// 
            /// foreach (var item in res)
            ///     Console.WriteLine(item);

            #endregion

            #endregion

            #region LINQ - Set Operators

            #region Q01

            // 1. Find the unique Category names from Product List

            /// var res = ProductList.Select(p => p.Category).Distinct();
            /// 
            /// res = (from product in ProductList
            ///        select product.Category).Distinct();
            /// 
            /// foreach (var item in res)
            ///     Console.WriteLine(item);

            #endregion

            #region Q02

            // 2. Produce a Sequence containing the unique first letter from both product and customer names.

            /// var res = ProductList.Select(p => p.ProductName[0])
            ///                      .Union(CustomerList.Select(c => c.CustomerName[0]));
            /// 
            /// res = (from product in ProductList
            ///        select product.ProductName[0])
            ///       .Union
            ///       (from customer in CustomerList
            ///         select customer.CustomerName[0]);
            /// 
            /// foreach (var item in res)
            ///     Console.WriteLine(item);

            #endregion

            #region Q03

            // 3. Create one sequence that contains the common first letter from both product and customer names.

            /// var res = ProductList.Select(p => p.ProductName[0])
            ///                      .Intersect(CustomerList.Select(p => p.CustomerName[0]));
            /// 
            /// res = (from product in ProductList
            ///        select product.ProductName[0])
            ///       .Union
            ///       (from customer in CustomerList
            ///        select customer.CustomerName[0]);
            /// 
            /// foreach (var item in res)
            ///     Console.WriteLine(item);

            #endregion

            #region Q04

            // 4. Create one sequence that contains the first letters of product names that are not also first letters of customer names.

            /// var res = ProductList.Select(p => p.ProductName[0])
            ///                       .Except(CustomerList.Select(p => p.CustomerName[0]));
            /// 
            /// res = (from product in ProductList
            ///        select product.ProductName[0])
            ///       .Except
            ///       (from customer in CustomerList
            ///        select customer.CustomerName[0]);
            /// 
            /// foreach (var item in res)
            ///     Console.WriteLine(item);


            #endregion

            #endregion

            #region LINQ - Element Operators

            #region Q01

            // 1. Get first Product out of Stock 

            /// var res = ProductList.Where(p=> p.UnitsInStock == 0).First();
            /// 
            /// res= (from product in ProductList
            ///      where product.UnitsInStock == 0
            ///      select product).First();
            /// 
            /// Console.WriteLine(res);

            #endregion

            #region Q02

            // 2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.

            /// var res = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            /// 
            /// res =(from p in ProductList
            ///       where p.UnitPrice > 1000
            ///       select p).FirstOrDefault();
            /// 
            /// Console.WriteLine(res?.ProductName ?? "No product");

            #endregion

            #endregion

            #region LINQ - Partitioning Operators

            #region Q01

            // 1. Get the first 3 orders from customers in Washington

            /// var res = CustomerList.Where(c => c.Address.Contains("Washington") || c.City == "Washington")
            ///                       .SelectMany(c => c.Orders)
            ///                       .Take(3);
            /// 
            /// res = (from customer in CustomerList
            ///       where customer.City == "Washington"
            ///       from order in customer.Orders
            ///       select order).Take(3);
            /// 
            /// 
            /// foreach (var item in res)
            ///     Console.WriteLine(item);

            #endregion

            #region Q02

            // 2. Get all but the first 2 orders from customers in Washington.

            /// var res = CustomerList.Where(p => p.City == "Washington")
            ///                        .SelectMany(c => c.Orders)
            ///                        .Skip(2);
            /// 
            /// res = (from customer in CustomerList
            ///        where customer.City == "Washington"
            ///        from order in customer.Orders
            ///        select order).Skip(2);
            /// 
            /// foreach (var item in res)
            ///     Console.WriteLine(item);

            /// Check ON the COUNT Of The Total Count Orders In Each City
            /// var res01 = CustomerList.GroupBy(c => c.City)
            ///                         .Select(g => new
            ///                         {
            ///                             City = g.Key,
            ///                             CountOrders = g.Sum(c => c.Orders.Count())
            ///                         });
            /// 

            #endregion

            #region Q03

            // 3. Return elements starting from the beginning of the array until a number is hit that is less than its position in the array.

            /// int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            /// 
            /// var res = numbers.TakeWhile((num, index) => num >= index);
            /// // Take The Number That Match The Condtion If It Find The First Element That Not Match The Condion Id Stop Taken
            /// 
            /// foreach (int num in res)
            ///     Console.WriteLine(num);

            #endregion

            #region Q04

            // 4.Get the elements of the array starting from the first element divisible by 3.

            /// int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            /// 
            /// var res = numbers.SkipWhile(num => num % 3 != 0);
            /// 
            /// foreach (int num in res)
            ///     Console.WriteLine(num);

            #endregion

            #endregion

            #region LINQ - Quantifiers

            #region Q01

            // 1. Determine if any of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First)
            // contain the substring 'ei'.

            /// string[] words = File.ReadAllLines("dictionary_english.txt");
            /// 
            /// var res = words.Any(w => w.Contains("ei"));
            /// 
            /// rse = (from w in words
            ///        where w.Contains("ei")
            ///        select w).Any()
            /// 
            /// Console.WriteLine(res);

            #endregion

            #region Q02

            // 2. Return a grouped a list of products only for categories that have at least one product that is out of stock.

            /// var res = ProductList.GroupBy(p => p.Category)
            ///                      .Where(g => g.Any(p => p.UnitsInStock == 0))
            ///                      .Select(g => new
            ///                      {
            ///                          Category = g.Key,
            ///                          Products = g.Select(p => p.ProductName)
            ///                      });
            /// 
            /// res = from p in ProductList
            ///       group p by p.Category into g
            ///       where g.Any(p => p.UnitsInStock == 0)
            ///       select new
            ///       {
            ///           Category = g.Key,
            ///           Products = g.Select(p => p.ProductName)
            ///       };
            /// 
            /// foreach (var item in res)
            /// {
            ///     Console.WriteLine(item.Category);
            ///     foreach (var item02 in item.Products)
            ///         Console.WriteLine(item02);
            /// 
            ///     Console.WriteLine("*");
            /// }

            #endregion

            #region Q03

            // 3. Return a grouped a list of products only for categories that have all of their products in stock.

            /// var res = ProductList.GroupBy(p => p.Category)
            ///                      .Where(p => p.All(p => p.UnitsInStock > 0))
            ///                      .Select(p => new
            ///                      {
            ///                          p.Key,
            ///                          ProductName = p.Select(p => p.ProductName)
            ///                      });
            /// 
            /// res = from p in ProductList
            ///       group p by p.Category
            ///       into g
            ///       where g.All(p => p.UnitsInStock > 0)
            ///       select new
            ///       {
            ///           g.Key,
            ///           ProductName = g.Select(p => p.ProductName)
            ///       };
            /// 
            /// foreach (var item in res)
            /// {
            ///     Console.WriteLine(item.Key);
            ///     foreach (var item02 in item.ProductName)
            ///         Console.WriteLine(item02);
            /// 
            ///     Console.WriteLine("*");
            /// }


            #endregion

            #endregion

            #region LINQ – Grouping Operators

            #region Q01

            // 1.Use group by to partition a list of numbers by their remainder when divided by 5

            // List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

            /// var res01 = numbers.GroupBy(n => n % 5)
            ///                  .OrderBy(g => g.Key);
            /// 
            /// res01 = from n in numbers
            ///         group n by n % 5
            ///         into g
            ///         orderby g.Key
            ///         select g;

            /// foreach (var group in res01)
            /// {
            ///     Console.WriteLine($"Numbers with a remainder of {group.Key} when divided by 5:");
            ///     foreach (var number in group.OrderBy(n => n))
            ///     {
            ///         Console.WriteLine(number);
            ///     }
            ///     Console.WriteLine();
            /// }

            // OR

            /// var res02 = numbers.GroupBy(num => num % 5)
            ///                  .Select(numGroup => new
            ///                  {
            ///                      Remainder = numGroup.Key,
            ///                      Numbers = numGroup
            ///                  });
            /// 
            /// res02 = from num in numbers
            ///         group num by num % 5
            ///         into numGroup
            ///         select new
            ///         {
            ///             Remainder = numGroup.Key,
            ///             Numbers = numGroup
            ///         };


            /// foreach (var item in res02)
            /// {
            ///     Console.WriteLine($"Numbers with a remainder of {item.Remainder} when divided by 5:");
            ///     foreach (var num in item.Numbers)
            ///     {
            ///         Console.WriteLine(num);
            ///     }
            ///     Console.WriteLine();
            /// }


            #endregion

            #region Q02

            // 2.	Uses group by to partition a list of words by their first letter.
            // Use dictionary_english.txt for Input

            string[] words = File.ReadAllLines("dictionary_english.txt");

            /// var res01 = words.GroupBy(w => w[0])
            ///                  .Select(wGroup => new
            ///                  {
            ///                      Letter = wGroup.Key,
            ///                      Words = wGroup
            ///                  });
            /// 
            /// res01 = from word in words
            ///         group word by word[0]
            ///         into wordGroup
            ///         select new
            ///         {
            ///             Letter = wordGroup.Key,
            ///             Words = wordGroup
            ///         };
            /// 
            /// foreach (var group in res01)
            /// {
            ///     Console.WriteLine($"Letter: {group.Letter}");
            ///     foreach (var word in group.Words)
            ///     {
            ///         Console.WriteLine($"   {word}");
            ///     }
            /// }

            // OR

            /// var res02 = words.GroupBy(w => w[0])
            ///                  .OrderBy(wGroup => wGroup.Key);
            /// 
            /// res02 = from word in words
            ///         group word by word[0]
            ///         into wordGroup
            ///         orderby wordGroup.Key
            ///         select wordGroup;
            /// 
            /// foreach (var item in res02)
            /// {
            ///     Console.WriteLine($"Letter: {item.Key}");
            ///     foreach (var word in item)
            ///         Console.WriteLine($"\t{word}");
            /// }


            #endregion

            #region Q03

            //3.Consider this Array as an Input
            //Use Group By with a custom comparer that matches words that are consists of the same Characters Together

            string[] Arr = { "from", "salt", "earn", " last", "near", "form" };

            /// var res = Arr.Select(w => w.Trim())
            ///              .GroupBy(w => string.Concat(w.OrderBy(c => c)));
            /// 
            /// res = from w in Arr
            ///       let word = w.Trim()
            ///       group word by string.Concat(word.OrderBy(c => c))
            ///       into g
            ///       select g;
            /// 
            /// 
            /// foreach (var group in res)
            /// {
            ///     foreach (var word in group)
            ///     {
            ///         Console.WriteLine(word);
            ///     }
            ///     Console.WriteLine("....");
            /// }


            #endregion

            #endregion
        }
    }
}
