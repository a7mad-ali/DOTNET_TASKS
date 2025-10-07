using LINQ;
using System.Linq;
using System.Xml.Linq;
using static LINQ.ListGenerators;
using LINQ_Lab;


XDocument doc = XDocument.Load("Customers.xml");

var customers = doc.Descendants("customer")
    .Select(c => new LINQ_Lab.Customer
    {
        Id = (string)c.Element("id"),
        Name = (string)c.Element("name"),
        Address = (string)c.Element("address"),
        City = (string)c.Element("city"),
        PostalCode = (string)c.Element("postalcode"),
        Country = (string)c.Element("country"),
        Phone = (string)c.Element("phone"),
        Fax = (string)c.Element("fax"),
        Orders = c.Element("orders")
                  .Elements("order")
                  .Select(o => new LINQ_Lab.Order
                  {
                      Id = (int)o.Element("id"),
                      OrderDate = (DateTime)o.Element("orderdate"),
                      Total = (decimal)o.Element("total")
                  }).ToList()
    })
    .ToList();
foreach (var cust in customers)
{
    Console.WriteLine($"Customer: {cust.Name} ({cust.Id})");
    foreach (var order in cust.Orders)
    {
        Console.WriteLine($"  Order {order.Id} on {order.OrderDate.ToShortDateString()} total = {order.Total}");
    }
}

// =============================
// LINQ - Restriction Operators
// =============================

// Q1: Find all products that are out of stock
var q1 = from p in ProductList
         where p.UnitsInStock == 0
         select p;

Console.WriteLine("Out of stock products:");
foreach (var p in q1)
    Console.WriteLine(p.ProductName);


// Q2: Find all products that are in stock and cost more than 3.00 per unit
var q2 = from p in ProductList
         where p.UnitsInStock > 0 && p.UnitPrice > 3
         select p;

Console.WriteLine("\nIn stock & price > 3:");
foreach (var p in q2)
    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");


// Q3: Returns digits whose name is shorter than their value
string[] Arr1 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
var q3 = from d in Arr1
         where d.Length < Array.IndexOf(Arr1, d)
         select d;

Console.WriteLine("\nDigits shorter than their value:");
foreach (var d in q3)
    Console.WriteLine(d);



// =============================
// LINQ - Element Operators
// =============================

// Q1: Get first product out of stock
var e1 = ProductList.First(p => p.UnitsInStock == 0);
Console.WriteLine($"\nFirst product out of stock: {e1.ProductName}");


// Q2: Return the first product whose price > 1000 or null
var e2 = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
Console.WriteLine($"\nFirst product price > 1000: {(e2 != null ? e2.ProductName : "No match")}");


// Q3: Retrieve the second number greater than 5
int[] arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
var e3 = arr2.Where(n => n > 5).Skip(1).First();
Console.WriteLine($"\nSecond number > 5: {e3}");



// =============================
// LINQ - Set Operators
// =============================

// Q1: Unique category names from Product List
var s1 = ProductList.Select(p => p.Category).Distinct();
Console.WriteLine("\nUnique categories:");
foreach (var c in s1) Console.WriteLine(c);


// Q2: Unique first letter from product and customer names
var s2 = ProductList.Select(p => p.ProductName[0])
         .Union(CustomerList.Select(c => c.CompanyName[0]));
Console.WriteLine("\nUnique first letters (product + customer):");
foreach (var c in s2) Console.WriteLine(c);


// Q3: Common first letters from both
var s3 = ProductList.Select(p => p.ProductName[0])
         .Intersect(CustomerList.Select(c => c.CompanyName[0]));
Console.WriteLine("\nCommon first letters:");
foreach (var c in s3) Console.WriteLine(c);


// Q4: Product letters not in customer letters
var s4 = ProductList.Select(p => p.ProductName[0])
         .Except(CustomerList.Select(c => c.CompanyName[0]));
Console.WriteLine("\nProduct letters not in customer letters:");
foreach (var c in s4) Console.WriteLine(c);


// Q5: Last 3 chars of all names
var s5 = ProductList.Select(p => p.ProductName.Substring(p.ProductName.Length - 3))
         .Concat(CustomerList.Select(c => c.CompanyName.Substring(c.CompanyName.Length - 3)));
Console.WriteLine("\nLast 3 chars of all names:");
foreach (var c in s5) Console.WriteLine(c);



// =============================
// LINQ - Aggregate Operators
// =============================

// Q1: Count odd numbers
int[] arr3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
var a1 = arr3.Count(n => n % 2 == 1);
Console.WriteLine($"\nCount of odd numbers: {a1}");


// Q2: Customers and how many orders each has
var a2 = from c in CustomerList
         select new { c.CustomerID, OrdersCount = c.Orders.Count() };

Console.WriteLine("\nCustomer orders count:");
foreach (var c in a2)
    Console.WriteLine($"{c.CustomerID}: {c.OrdersCount}");


// Q3: Categories and how many products each has
var a3 = ProductList.GroupBy(p => p.Category)
         .Select(g => new { Category = g.Key, Count = g.Count() });
Console.WriteLine("\nProducts per category:");
foreach (var g in a3)
    Console.WriteLine($"{g.Category}: {g.Count}");


// Q4: Total of numbers in array
var a4 = arr3.Sum();
Console.WriteLine($"\nSum of numbers: {a4}");


// Q6: Total units in stock for each product category
var a6 = ProductList.GroupBy(p => p.Category)
         .Select(g => new { g.Key, TotalUnits = g.Sum(p => p.UnitsInStock) });
Console.WriteLine("\nUnits in stock per category:");
foreach (var g in a6)
    Console.WriteLine($"{g.Key}: {g.TotalUnits}");


// Q8: Cheapest price in each category
var a8 = ProductList.GroupBy(p => p.Category)
         .Select(g => new { g.Key, Cheapest = g.Min(p => p.UnitPrice) });
Console.WriteLine("\nCheapest price per category:");
foreach (var g in a8)
    Console.WriteLine($"{g.Key}: {g.Cheapest}");


// Q9: Products with cheapest price (use let)
var a9 = from p in ProductList
         group p by p.Category into g
         let minPrice = g.Min(p => p.UnitPrice)
         select new { Category = g.Key, Products = g.Where(p => p.UnitPrice == minPrice) };

Console.WriteLine("\nCheapest products per category:");
foreach (var g in a9)
{
    Console.WriteLine(g.Category);
    foreach (var p in g.Products)
        Console.WriteLine("  " + p.ProductName);
}


// Q11: Most expensive price among each category's products
var a11 = ProductList.GroupBy(p => p.Category)
          .Select(g => new { g.Key, MaxPrice = g.Max(p => p.UnitPrice) });
Console.WriteLine("\nMost expensive price per category:");
foreach (var g in a11)
    Console.WriteLine($"{g.Key}: {g.MaxPrice}");


// Q12: Products with the most expensive price in each category
var a12 = from p in ProductList
          group p by p.Category into g
          let maxPrice = g.Max(p => p.UnitPrice)
          select new { Category = g.Key, Products = g.Where(p => p.UnitPrice == maxPrice) };

Console.WriteLine("\nMost expensive products per category:");
foreach (var g in a12)
{
    Console.WriteLine(g.Category);
    foreach (var p in g.Products)
        Console.WriteLine("  " + p.ProductName);
}


// Q14: Average price per category
var a14 = ProductList.GroupBy(p => p.Category)
          .Select(g => new { g.Key, Avg = g.Average(p => p.UnitPrice) });
Console.WriteLine("\nAverage price per category:");
foreach (var g in a14)
    Console.WriteLine($"{g.Key}: {g.Avg}");



// =============================
// LINQ - Ordering Operators
// =============================

// Q1: Sort products by name
var o1 = from p in ProductList
         orderby p.ProductName
         select p;
Console.WriteLine("\nProducts sorted by name:");
foreach (var p in o1) Console.WriteLine(p.ProductName);


// Q3: Sort by units in stock (descending)
var o3 = ProductList.OrderByDescending(p => p.UnitsInStock);
Console.WriteLine("\nProducts sorted by stock:");
foreach (var p in o3) Console.WriteLine($"{p.ProductName}: {p.UnitsInStock}");


// Q6: Sort by category then by unit price (descending)
var o6 = from p in ProductList
         orderby p.Category, p.UnitPrice descending
         select p;
Console.WriteLine("\nProducts sorted by category then price:");
foreach (var p in o6) Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");



// =============================
// LINQ - Partitioning Operators
// =============================

// Q1: First 3 orders from customers in Washington
var pr1 = (from c in CustomerList
           where c.Region == "WA"
           from o in c.Orders
           select o).Take(3);

Console.WriteLine("\nFirst 3 orders from WA:");
foreach (var o in pr1) Console.WriteLine(o.OrderID);


// Q2: All but first 2 orders from customers in Washington
var pr2 = (from c in CustomerList
           where c.Region == "WA"
           from o in c.Orders
           select o).Skip(2);

Console.WriteLine("\nAll but first 2 orders from WA:");
foreach (var o in pr2) Console.WriteLine(o.OrderID);



// =============================
// LINQ - Projection Operators
// =============================

// Q1: Return sequence of just product names
var pj1 = ProductList.Select(p => p.ProductName);
Console.WriteLine("\nProduct names:");
foreach (var n in pj1) Console.WriteLine(n);


// Q3: Select some properties, rename UnitPrice to Price
var pj3 = ProductList.Select(p => new { p.ProductName, Price = p.UnitPrice, p.Category });
Console.WriteLine("\nProduct with price:");
foreach (var p in pj3) Console.WriteLine($"{p.ProductName} - {p.Price}");


// Q6: Orders where total < 500
var pj6 = from c in CustomerList
          from o in c.Orders
          where o.Total < 500
          select o;

Console.WriteLine("\nOrders total < 500:");
foreach (var o in pj6) Console.WriteLine(o.OrderID);


// Q7: Orders in 1998 or later
var pj7 = from c in CustomerList
          from o in c.Orders
          where o.OrderDate.Year >= 1998
          select o;

Console.WriteLine("\nOrders in 1998 or later:");
foreach (var o in pj7) Console.WriteLine($"{o.OrderID} - {o.OrderDate.Year}");



// =============================
// LINQ - Quantifiers
// =============================

// Q2: Grouped products only for categories with at least one out of stock
var qf2 = from p in ProductList
          group p by p.Category into g
          where g.Any(p => p.UnitsInStock == 0)
          select g;

Console.WriteLine("\nCategories with at least one out of stock:");
foreach (var g in qf2)
{
    Console.WriteLine(g.Key);
    foreach (var p in g)
        Console.WriteLine("  " + p.ProductName);
}


// Q3: Grouped products only for categories with all in stock
var qf3 = from p in ProductList
          group p by p.Category into g
          where g.All(p => p.UnitsInStock > 0)
          select g;

Console.WriteLine("\nCategories with all in stock:");
foreach (var g in qf3)
{
    Console.WriteLine(g.Key);
    foreach (var p in g)
        Console.WriteLine("  " + p.ProductName);
}



// =============================
// LINQ - Grouping Operators
// =============================

// Q1: Group numbers by remainder when divided by 5
int[] nums = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14 };
var g1 = from n in nums
         group n by n % 5 into g
         select g;

Console.WriteLine("\nGroup by remainder of 5:");
foreach (var g in g1)
{
    Console.WriteLine($"Remainder {g.Key}:");
    foreach (var n in g) Console.WriteLine(n);
}

// Q2: Group words by their first letter
// (Assume we already loaded words from dictionary_english.txt into an array)
string[] words = { "apple", "ant", "banana", "ball", "cat", "car", "dog" }; // sample

var g2 = from w in words
         group w by w[0] into grp
         orderby grp.Key
         select grp;

Console.WriteLine("\nGroup words by first letter:");
foreach (var g in g2)
{
    Console.WriteLine($"Words starting with '{g.Key}':");
    foreach (var w in g)
        Console.WriteLine("  " + w);
}


// Q3: Group words that consist of the same characters (like 'from' and 'form')
string[] Arr3 = { "from", "salt", "earn", "last", "near", "form" };

// Custom grouping by sorted characters
var g3 = from w in Arr3
         let sorted = String.Concat(w.OrderBy(ch => ch))
         group w by sorted into grp
         select grp;

Console.WriteLine("\nGroup words with same characters:");
foreach (var g in g3)
{
    Console.WriteLine("-- Group --");
    foreach (var w in g)
        Console.WriteLine("  " + w);
}

