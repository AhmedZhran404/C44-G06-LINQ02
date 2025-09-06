using Demo.Data;
using System.Collections;
using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using static Demo.ListGenerator;
namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Element Operators - Immediate Execution [Valid Only With Fluent Syntax]

            #region First & Last & FirstOrDefault & LastOrDefault

            #region With First Overload 

            /// First & Last
            /// First() returns the first element in the list.
            /// Last() returns the last element in the list.
            /// Both throw InvalidOperationException if the list is empty,
            /// and NullReferenceException if the list itself is null.
            /// // var result = ProductList.First();
            /// // var result = ProductList.Last();

            /// FirstOrDefault & LastOrDefault
            /// FirstOrDefault() returns default(T) if the list is empty.
            /// LastOrDefault() returns default(T) if the list is empty.
            /// Both throw NullReferenceException if the list itself is null.
            /// // List<Product> TestList = new List<Product>();
            /// // var result = TestList.FirstOrDefault();
            /// // var result = TestList.LastOrDefault();

            /// Console.WriteLine(result?.ProductName ?? "NotFound"); 
            /// // Prints "NotFound" if result is null or ProductName is null.

            #endregion

            #region With Second Overload That Take Delegate

            /// First & Last
            /// Throw InvalidOperationException in two cases:
            /// 1. If the list is empty
            /// 2. If no element matches the condition
            /// Example:
            /// var res = ProductList.First(p => p.UnitsInStock == 200);

            /// FirstOrDefault & LastOrDefault
            /// Return default(T) in two cases:
            /// 1. If the list is empty
            /// 2. If no element matches the condition
            /// But they still throw NullReferenceException if the list itself is null.
            /// Example:
            /// var res = ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            /// var res = ProductList.LastOrDefault(p => p.UnitsInStock == 0);

            /// Console.WriteLine(res?.ProductName ?? "NotFound");


            #endregion

            #endregion

            #region ElementAt & ElemenAtOrDefault

            #region That Take int => (int index)

            /// ElementAt
            /// Takes an integer index as a parameter and returns the element at that index.
            /// Throws ArgumentOutOfRangeException if the index is negative or greater than/equal to the list count.
            /// Throws NullReferenceException if the list itself is null.
            /// Example:
            /// var res = ProductList.ElementAt(10);

            /// ElementAtOrDefault
            /// Takes an integer index as a parameter and returns the element at that index.
            /// Returns default(T) if the index is negative, greater than/equal to the list count, or if the list is empty.
            /// Throws NullReferenceException if the list itself is null.
            /// Example:
            /// var res = TestList.ElementAtOrDefault(100);


            ///Console.WriteLine(res);

            #endregion

            #region That Take The Struct As Parameter

            /// // ElementAt and ElementAtOrDefault can also take an Index struct.
            /// // Index(value, fromEnd):
            /// //   - value: the position
            /// //   - fromEnd: true means counting starts from the end, false from the start.
            /// //
            /// // Example:
            /// // new Index(10, false) -> element at position 10 from the start
            /// // new Index(10, true)  -> element at position 10 from the end
            /// //
            /// // ElementAt(Index) throws ArgumentOutOfRangeException if index is out of range.
            /// // ElementAtOrDefault(Index) returns default(T) if index is out of range.
            /// // Both throw NullReferenceException if the list itself is null.
            /// 
            /// var res = ProductList.ElementAtOrDefault(new Index(10, true));
            /// Console.WriteLine(res);

            #endregion


            #endregion

            #region Element Operators - With Query Expression [Hybrid Syntax]

            /// var res = (from product in ProductList
            ///           where product.UnitsInStock == 0
            ///           select product).FirstOrDefault();
            /// 
            /// Console.WriteLine(res);

            #endregion

            #endregion

            #region Aggregate Operators - Immediate Execution

            #region Count

            /// Count as Property
            /// => Returns the number of elements in a List<T>.
            /// var res = ProductList.Count; // Example: 77

            /// Count as Function (LINQ)
            /// Count() => Returns the number of elements in the sequence.
            /// Count(predicate) => Returns the number of elements that match the condition.
            /// var res = ProductList.Count(); 
            /// var res = ProductList.Count(p => p.UnitsInStock == 0);

            /// LongCount
            /// => Same as Count but returns a long instead of int.
            /// Useful if the sequence could have more than int.MaxValue elements.
            /// LongCount(), LongCount(predicate)
            /// var res = ProductList.LongCount();

            #endregion

            #region Max & Min

            /// Max() / Min()
            /// Return the maximum or minimum element.
            /// Sequence element type must implement IComparable<T>.
            /// var res = ProductList.Max();
            /// var res2 = ProductList.Min();

            /// With selector: return the max/min value of a property.
            /// var res = ProductList.Max(p => p.UnitsInStock); // 125
            /// var res2 = ProductList.Min(p => p.UnitsInStock); // 0

            /// MaxBy / MinBy
            /// Return the actual object with the max/min value.
            /// var res = ProductList.MaxBy(p => p.UnitsInStock);
            /// var res2 = ProductList.MinBy(p => p.UnitsInStock);

            #endregion

            #region Sum & Average

            /// Sum() => Returns the sum of numeric values.
            /// Average() => Returns the average of numeric values.
            /// var res = ProductList.Sum(p => p.UnitPrice);
            /// var res = ProductList.Average(p => p.UnitPrice);

            #endregion

            #region Aggregate

            /// Aggregate => Accumulator function.
            /// Applies a function cumulatively to the sequence elements.
            ///
            /// Example:
            /// string[] names = ["Mohamed", "Mahmoud", "El-Sayed", "El-Barbary"];
            /// var res = names.Aggregate((str1, str2) => $"{str1} {str2}");
            /// var res = names.Aggregate("Message",(str1, str2) => $"{str1} {str2}");
            /// 
            /// // Result: "Mohamed Mahmoud El-Sayed El-Barbary"

            #endregion

            #endregion

            #region Casting Operators - Immediate Execution

            /// // Casting Operatores 
            /// // var res = ProductList.Where(p => p.UnitsInStock == 0).ToList();
            /// // var res = ProductList.Where(p => p.UnitsInStock == 0).ToArray();
            /// // var res = ProductList.Where(p => p.UnitsInStock == 0).ToHashSet();
            /// // var res = ProductList.Where(p => p.UnitsInStock == 0).ToImmutableList();
            /// // var res = ProductList.Where(p => p.UnitsInStock == 0).ToDictionary(p => p.ProductID); // value Is Product
            /// // var res = ProductList.Where(p => p.UnitsInStock == 0).ToDictionary(p => p.ProductID, p => p.ProductName); // value Is ProductName
            /// 
            /// // foreach (var unit in res)
            /// //     Console.WriteLine(unit);
            /// 
            /// // OfType<T>
            /// // Select The Type Of Type Of T From Collections ArrayList

            /// // ArrayList arrayList = new ArrayList()
            /// // {
            /// //     "Mohamed",
            /// //     "Ali",
            /// //     10,
            /// //     20,
            /// //     "Mahmoud",
            /// //     "Aya",
            /// //     40
            /// // };
            /// // 
            /// // var integers = arrayList.OfType<int>();// Retrun IEnumerable Of Int In The List
            /// // var strings  = arrayList.OfType<string>();// Retrun IEnumerable Of Int In The List
            /// // 
            /// // foreach (var i in integers)
            /// //     Console.WriteLine(i);
            /// // 
            /// // Console.WriteLine();
            /// // 
            /// // foreach (var i in strings)
            /// //     Console.WriteLine(i);

            #endregion


            #region Generation Operators - Deferred Execution

            // Generation operators are static methods in Enumerable.
            // They generate new sequences instead of operating on existing ones.

            /// Range(start, count)
            /// => Generates a sequence of integers starting from 'start',
            ///    with 'count' total numbers.
            /// Example: Enumerable.Range(0, 5) => {0, 1, 2, 3, 4}
            /// var res = Enumerable.Range(0, 100);

            /// Repeat(value, count)
            /// => Generates a sequence where 'value' is repeated 'count' times.
            /// Example: Enumerable.Repeat("Mohamed", 3) => {"Mohamed", "Mohamed", "Mohamed"}
            /// var res = Enumerable.Repeat("Mohamed", 10);

            /// Empty<T>()
            /// => Returns an empty sequence of type T.
            /// Useful to return a safe, empty IEnumerable<T> instead of null.
            /// Example: Enumerable.Empty<Product>()
            /// var res = Enumerable.Empty<Product>();

            /// foreach (var item in res)
            ///     Console.Write($"{item} ");

            #endregion

            #region Set Operators [Union Family] - Deferred Execution

            #region Union & Concat & Intersect & Except

            /// var seq01 = Enumerable.Range(0, 100);
            /// var seq02 = Enumerable.Range(50, 100);
            /// 
            /// // ===== Union =====
            /// Console.WriteLine("===== Union (No Duplicates) =====");
            /// var unionRes = seq01.Union(seq02);
            /// Console.WriteLine(string.Join(", ", unionRes));
            /// 
            /// // ===== Concat =====
            /// Console.WriteLine("\n===== Concat (With Duplicates) =====");
            /// var concatRes = seq01.Concat(seq02);
            /// Console.WriteLine(string.Join(", ", concatRes));
            /// 
            /// Console.WriteLine("\n===== Concat + Distinct (Remove Duplicates) =====");
            /// var concatDistinctRes = seq01.Concat(seq02).Distinct();
            /// Console.WriteLine(string.Join(", ", concatDistinctRes));
            /// 
            /// // ===== Intersect =====
            /// Console.WriteLine("\n===== Intersect (Common Elements) =====");
            /// var intersectRes = seq01.Intersect(seq02);
            /// Console.WriteLine(string.Join(", ", intersectRes));
            /// 
            /// // ===== Except =====
            /// Console.WriteLine("\n===== Except (In seq01 but not in seq02) =====");
            /// var exceptRes = seq01.Except(seq02);
            /// Console.WriteLine(string.Join(", ", exceptRes));

            #endregion

            #region UnionBy & IntersectBy & ExceptBy

            /// List<Product> products01 = new List<Product>()
            /// {
            ///     new Product{ ProductID = 3, ProductName = "Aniseed Syrup", Category = "Condiments",
            ///             UnitPrice = 10.0000M, UnitsInStock = 13 },
            ///     new Product{ ProductID = 4, ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments",
            ///             UnitPrice = 22.0000M, UnitsInStock = 53 },
            ///     new Product{ ProductID = 5, ProductName = "Chef Anton's Gumbo Mix", Category = "Condiments",
            ///             UnitPrice = 21.3500M, UnitsInStock = 0 },
            ///     new Product{ ProductID = 6, ProductName = "Grandma's Boysenberry Spread", Category = "Condiments",
            ///             UnitPrice = 25.0000M, UnitsInStock = 120 },
            ///     new Product{ ProductID = 7, ProductName = "Uncle Bob's Organic Dried Pears", Category = "Produce",
            ///             UnitPrice = 30.0000M, UnitsInStock = 15 },
            ///     new Product{ ProductID = 8, ProductName = "Northwoods Cranberry Sauce", Category = "Condiments",
            ///             UnitPrice = 40.0000M, UnitsInStock = 6 }
            /// };
            /// 
            /// List<Product> products02 = new List<Product>()
            /// {
            ///     new Product{ ProductID = 12, ProductName = "Queso Manchego La Pastora", Category = "Dairy Products",
            ///             UnitPrice = 38.0000M, UnitsInStock = 86 },
            ///     new Product() { ProductID = 13, ProductName = "Konbu", Category = "Seafood",
            ///             UnitPrice = 6.0000M, UnitsInStock = 24 },
            ///     new Product() { ProductID = 14, ProductName = "Tofu", Category = "Produce",
            ///             UnitPrice = 23.2500M, UnitsInStock = 35 },
            ///     new Product() { ProductID = 15, ProductName = "Genen Shouyu", Category = "Condiments",
            ///             UnitPrice = 15.5000M, UnitsInStock = 39 },
            ///     new Product() { ProductID = 16, ProductName = "Pavlova", Category = "Confections",
            ///             UnitPrice = 17.4500M, UnitsInStock = 29 },
            ///     new Product() { ProductID = 17, ProductName = "Alice Mutton", Category = "Meat/Poultry",
            ///             UnitPrice = 39.0000M, UnitsInStock = 0 },
            ///     new Product() { ProductID = 18, ProductName = "Carnarvon Tigers", Category = "Seafood",
            ///             UnitPrice = 62.5000M, UnitsInStock = 13 }
            /// };
            /// 
            /// // ===== UnionBy =====
            /// Console.WriteLine("\n===== UnionBy (Based on UnitsInStock) =====");
            /// var unionByRes = products01.UnionBy(products02, p => p.UnitsInStock);
            /// foreach (var product in unionByRes)
            ///     Console.WriteLine($"{product.ProductName} - Stock: {product.UnitsInStock}");
            /// 
            /// // ===== IntersectBy =====
            /// Console.WriteLine("\n===== IntersectBy (Common UnitsInStock) =====");
            /// var intersectByRes = products01.IntersectBy(products02.Select(p => p.UnitsInStock), p => p.UnitsInStock);
            /// foreach (var product in intersectByRes)
            ///     Console.WriteLine($"{product.ProductName} - Stock: {product.UnitsInStock}");
            /// 
            /// // ===== ExceptBy =====
            /// Console.WriteLine("\n===== ExceptBy (Stock in products01 but not in products02) =====");
            /// var exceptByRes = products01.ExceptBy(products02.Select(p => p.UnitsInStock), p => p.UnitsInStock);
            /// 
            /// foreach (var product in exceptByRes)
            ///     Console.WriteLine($"{product.ProductName} - Stock: {product.UnitsInStock}");

            #endregion

            #endregion

            #region Quantifier Operators - Return Boolean

            List<Product> products = new List<Product>();

            /// ---------------------- Any ----------------------
            /// Any()
            /// -> Any() : Returns true if the sequence contains at least one element
            /// -> Any(predicate) : Returns true if at least one element in the sequence matches the condition
            /// 
            /// Examples:
            /// bool flag = ProductList.Any(); 
            /// bool flag = ProductList.Any(p => p.UnitsInStock == 0);


            /// ---------------------- All ----------------------
            /// All()
            /// -> Returns true if:
            ///    1. All elements in the sequence match the condition
            ///    2. Or if the sequence is empty (vacuously true)
            /// 
            /// Examples:
            /// bool flag = ProductList.All(p => p.UnitsInStock == 0);
            /// bool flag = ProductList.All(p => p.UnitsInStock >= 0);


            /// ---------------------- SequenceEqual ----------------------
            /// SequenceEqual()
            /// -> Returns true if two sequences are equal
            /// -> Equality is based on:
            ///    1. Both sequences having the same length
            ///    2. All corresponding elements being equal (in the same order)
            /// 
            /// Examples:
            /// var seq01 = Enumerable.Range(0, 10);
            /// var seq02 = Enumerable.Range(0, 10);
            /// 
            /// var flag = seq01.SequenceEqual(seq02);

            /// Console.WriteLine(flag);

            #endregion

            #region Zipping Operators - ZIP

            /// // Zip() is used to merge two sequences into a single sequence
            /// // -> It pairs elements from both sequences by their position
            /// // -> If sequences are not the same length, the result length = the length of the shorter one
            /// // -> Overload: Zip(secondSequence, (firstElement, secondElement) => resultSelector)
            /// 
            /// // Example sequences:
            /// string[] names = ["Ahmed", "Ali", "Ebrahim", "Mariam", "Mohamed"];
            /// int[] nums = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
            /// char[] chars = ['A', 'B', 'C', 'D'];
            /// 
            /// // var res = names.Zip(nums, chars);
            /// var res = names.Zip(nums, (name, num) => $"Name = {name}, Index = {num}");
            /// 
            /// // Output
            /// foreach (var element in res)
            ///{
            ///    Console.WriteLine(element);
            ///}
            ///

            #endregion

            #region Grouping Operators

            #region Getting Products Grouped by Category

            /// var res = ProductList.GroupBy(product => product.Category);
            /// 
            /// res = from product in ProductList
            ///       group product by product.Category;
            /// 
            /// foreach (var item in res)
            /// {
            ///     Console.WriteLine(item.Key);
            ///     foreach (var item02 in item)
            ///         Console.WriteLine(item02);
            ///     Console.WriteLine("************************************");
            /// }

            #endregion

            #region Getting Products in Stock Grouped by Category

            /// var res = ProductList.Where(product => product.UnitsInStock > 0).GroupBy(product => product.Category);
            /// 
            /// res = from product in ProductList
            ///       where product.UnitsInStock > 0
            ///       group product by product.Category;
            /// 
            /// foreach (var item in res)
            /// {
            ///     Console.WriteLine(item.Key);
            ///     foreach (var item02 in item)
            ///         Console.WriteLine(item02);
            ///     Console.WriteLine("===============================================");
            /// }

            #endregion

            #region Getting Products Grouped by Category That Contains More Than 10 Products

            /// var res = ProductList.Where(product => product.UnitsInStock > 0)
            ///                      .GroupBy(product => product.Category)
            ///                      .Where(productGroup => productGroup.Count() > 10);
            /// 
            /// res = from product in ProductList
            ///       where product.UnitsInStock > 0
            ///       group product by product.Category
            ///       into productGroup
            ///       where productGroup.Count() > 10
            ///       select productGroup;
            /// 
            /// 
            /// foreach (var item in res)
            /// {
            ///     Console.WriteLine(item.Key);
            ///     foreach (var item02 in item)
            ///         Console.WriteLine(item02);
            ///     Console.WriteLine("===============================================");
            /// }

            #endregion

            #region Getting Products Grouped by Category That Contains More Than 10 Products And Number Of Product In Each Category

            /// var res = ProductList.Where(p => p.UnitsInStock > 0)
            ///                      .GroupBy(p => p.Category)
            ///                      .Where(pGroup => pGroup.Count() > 10)
            ///                      .Select(p => new
            ///                      {
            ///                          CategoryName = p.Key,
            ///                          Count = p.Count(),
            ///                      });
            /// 
            /// res = from product in ProductList
            ///       where product.UnitsInStock > 0
            ///       group product by product.Category
            ///       into productGroup
            ///       where productGroup.Count() > 10
            ///       select new
            ///       {
            ///           CategoryName = productGroup.Key,
            ///           Count = productGroup.Count(),
            ///       };
            /// 
            /// foreach (var item in res)
            ///     Console.WriteLine(item);
            /// 

            #endregion

            #endregion

            #region Partitioning Operators

            // Partitioning operators are commonly used in scenarios like pagination

            /// ---------------------- Take ----------------------
            /// Take()
            /// -> Returns the first N elements of the sequence
            /// Example: var res = ProductList.Take(10);


            /// ---------------------- TakeLast ----------------------
            /// TakeLast()
            /// -> Returns the last N elements of the sequence
            /// Example: var res = ProductList.TakeLast(10);


            /// ---------------------- Skip ----------------------
            /// Skip()
            /// -> Skips the first N elements and returns the remaining
            /// Example: var res = ProductList.Skip(10);


            /// ---------------------- SkipLast ----------------------
            /// SkipLast()
            /// -> Skips the last N elements and returns the remaining
            /// Example: var res = ProductList.SkipLast(10);


            /// ---------------------- Pagination Example ----------------------
            /// int pageIndex = 1;
            /// int pageSize = 10;
            /// var res = ProductList.Skip((pageIndex - 1) * pageSize).Take(pageSize);


            /// ---------------------- TakeWhile ----------------------
            /// TakeWhile()
            /// -> Takes elements from the start of the sequence while the condition is true,
            /// -> Stops when the condition fails
            /// Example:
            /// int[] nums = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
            /// var res = nums.TakeWhile(x => x % 4 != 0); // Result: 1, 2, 3


            /// ---------------------- SkipWhile ----------------------
            /// SkipWhile()
            /// -> Skips elements from the start while the condition is true
            /// -> Returns the remaining sequence once the condition fails
            /// Example:
            /// int[] nums = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
            /// var res = nums.SkipWhile(x => x % 4 != 0); // 4, 5, 6, 7, 8, 9, 10

            #endregion

            #region Let & Into [ Valid With Query Syntax Only ]

            /// List<string> names = ["Ahmed", "Aya", "Ali", "Sally", "Omar", "Mohamed"];
            /// 
            /// /// var result = from name in names
            ///              select Regex.Replace(name, "[aeiouAEIOU]", string.Empty)
            ///              into newName
            ///              where newName.Length > 3
            ///              select newName;
            /// 
            /// var result = from name in names
            ///              let newName = Regex.Replace(name, "[aeiouAEIOU]", string.Empty)
            ///              where newName.Length > 3
            ///              select newName;
            /// 
            /// foreach (string name in result)
            ///     Console.WriteLine(name);

            #endregion

        }
    }
}
