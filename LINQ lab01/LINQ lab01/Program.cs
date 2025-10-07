using static LINQ_lab01.ListGenerator;
namespace LINQ_lab01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var allProducts = ProductList;
            //print all products
            //foreach (var product in allProducts)
            //{
            //    Console.WriteLine(product);
            //};

            var allCustomers = CustomerList;
            //print all customers
            //foreach (var customer in allCustomers)
            //{
            //    Console.WriteLine(customer);
            //}

            #region LINQ - Restriction Operators
            //1. Find all products that are out of stock.
            var outOfStockProds = ProductList.Where(P => P.UnitsInStock == 0);
            //foreach (var product in outOfStockProds)
            //{
            //    Console.WriteLine(product);
            //};

            //2. Find all products that are in stock and cost more than 3.00 per unit.
            var inStockProds = ProductList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00m);
            //foreach (var product in inStockProds)
            //{
            //    Console.WriteLine(product);
            //};

            //3. Returns digits whose name is shorter than their value.
            var method = ProductList
              .Where(p => p.ProductName.Length < p.UnitPrice);

            //foreach (var product in method)
            //{
            //    Console.WriteLine(product);
            //}
            #endregion

            #region LINQ - Element Operators
            //1. Get first Product out of Stock 
            var firstProdOutOfStock = ProductList.First(P => P.UnitsInStock == 0);
            //Console.WriteLine(firstProdOutOfStock);

            //2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            var firstProdMoreThan1000 = ProductList.FirstOrDefault(P => P.UnitPrice > 1000);

            //if (firstProdMoreThan1000 != null)
            //    Console.WriteLine(firstProdMoreThan1000);
            //else
            //    Console.WriteLine("No product with price > 1000 was found.");

            //3. Retrieve the second number greater than 5 
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var secondTo5 = Arr.Where(num => num > 5).Skip(1).FirstOrDefault();
            //Console.WriteLine(secondTo5);
            #endregion

            #region LINQ - Set Operators
            //1. Find the unique Category names from Product List
            var uniqueCatProd = ProductList.Select(P => P.Category).Distinct();
            //foreach (var catProd in uniqueCatProd)
            //{
            //    Console.WriteLine(catProd);
            //}

            //2. Produce a Sequence containing the unique first letter from both product and customer names.
            var res = ProductList.Select(p => p.ProductName[0]).Distinct()
                .Union(CustomerList
                .Select(p => p.CompanyName[0])
                .Distinct());
            //foreach (var letter in res)
            //{
            //    Console.WriteLine(letter);
            //}

            //3. Create one sequence that contains the common first letter from both product and customer names.
            var prodFirstLetter = ProductList.Select(P => P.ProductName[0]);
            var companyFirstLetter = CustomerList.Select(C => C.CompanyName[0]);
            var commonFirstLetters = prodFirstLetter.Intersect(companyFirstLetter);

            //foreach (var item in commonFirstLetters)
            //{
            //    Console.WriteLine(item);
            //}

            //4. Create one sequence that contains the first letters of product names that are not also first letters of customer names.
            var prodFirstLetter02 = ProductList.Select(P => P.ProductName[0]);
            var companyFirstLetter02 = CustomerList.Select(C => C.CompanyName[0]);
            var uniqueFirstLetters = prodFirstLetter02.Except(companyFirstLetter02);

            //foreach (var item in commonFirstLetters)
            //{
            //    Console.WriteLine(item);
            //}

            //5. Create one sequence that contains the last Three Characters in each names of all customers and products, including any duplicates
            var prodLast3Chars = ProductList
            .Select(p => p.ProductName.Length >= 3 ? p.ProductName.Substring(p.ProductName.Length - 3) : p.ProductName);

            var custLast3Chars = CustomerList
            .Select(c => c.CompanyName.Length >= 3 ? c.CompanyName.Substring(c.CompanyName.Length - 3) : c.CompanyName);

            var combinedLast3Chars = prodLast3Chars.Concat(custLast3Chars);

            //foreach (var item in combinedLast3Chars)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region LINQ - Aggregate Operators
            //1. Uses Count to get the number of odd numbers in the array
            int[] Arr02 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var getArr02Count = Arr02.Count();
            //Console.WriteLine(getArr02Count);


            //2. Return a list of customers and how many orders each has.
            var customerOrdersCount = CustomerList
            .Select(C => new
            {
                CustomerName = C.CompanyName,
                OrdersCount = C.Orders.Count()
            });

            //foreach (var item in customerOrdersCount)
            //{
            //    Console.WriteLine($"Customer: {item.CustomerName}, Orders Count: {item.OrdersCount}");
            //}

            //3. Return a list of categories and how many products each has
            var categoriesWithProductsCount = ProductList.Select(
                cat => new
                {
                    cat.Category,
                    NumOfProducts = ProductList.Count(P2 => P2.Category == cat.Category)
                }).ToHashSet();

            //foreach (var item in categoriesWithProductsCount)
            //{
            //    Console.WriteLine($"Category: {item.Category}, Products Count: {item.NumOfProducts}");
            //}

            //4. Get the total of the numbers in an array.
            int[] Arr03 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var arr03Sum = Arr03.Sum();
            //Console.WriteLine(arr03Sum);

            //5. Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            var dictionary = File.ReadAllLines("dictionary_english.txt");
            int totalLetters = dictionary.Sum(s => s.Length);
            //Console.WriteLine($"{totalLetters}");

            //6. Get the total units in stock for each product category. 
            var unitsPerCat = ProductList.GroupBy(g => g.Category)
            .Select(p => new { Category = p.Key, totalUnit = p.Sum(u => u.UnitsInStock) });
            //foreach (var unit in unitsPerCat)
            //{
            //    Console.WriteLine(unit);
            //}

            //7. Get the length of the shortest word in dictionary_english.txt
            string[] dictionary02 = File.ReadAllLines("dictionary_english.txt");
            var lengthOfShortestWord = dictionary02.Min(x => x.Length);
            //Console.WriteLine(lengthOfShortestWord);


            //8. Get the cheapest price among each category's products 
            var cheapestProdPrice = ProductList.GroupBy(g => g.Category)
            .Select(p => new
            {
                Category = p.Key,
                CheapestPrice = p.Min(c => c.UnitPrice)
            });
            //foreach (var price in cheapestProdPrice)
            //{
            //    Console.WriteLine(price);
            //}

            //9. Get the products with the cheapest price in each category (Use Let) 
            var cheapestProdPriceWithLet = from p in ProductList
                                           group p by p.Category into g
                                           let CheapestPrice = g.Min(c => c.UnitPrice)
                                           select new { Cateogry = g.Key, CheapestPrice = CheapestPrice };
            //foreach (var price in cheapestProdPriceWithLet)
            //{
            //    Console.WriteLine(price);
            //}

            //10. Get the length of the longest word in dictionary_english.txt
            var dictionary03 = File.ReadAllLines("dictionary_english.txt");
            int lengthoOfLongestWord = dictionary03.Sum(s => s.Length);
            //Console.WriteLine(lengthoOfLongestWord);

            //11. Get the most expensive price among each category's products.
            var highestPriceInProds = ProductList.GroupBy(g => g.Category)
            .Select(p => new { Category = p.Key, ExpensivePrice = p.Max(p => p.UnitPrice) });
            //foreach (var prod in highestPriceInProds)
            //{
            //    Console.WriteLine(prod);
            //};

            //12. Get the products with the most expensive price in each category.
            var mostExpensiveProd = ProductList.GroupBy(g => g.Category)
                .SelectMany(g => g.Where(p => p.UnitPrice == g.Max(p => p.UnitPrice))
                .Select(c => new { catogry = g.Key, product = c }));
            //foreach (var prod in mostExpensiveProd)
            //{
            //    Console.WriteLine(prod);
            //}


            //13. Get the average length of the words in dictionary_english.txt

            string[] dictionary04 = File.ReadAllLines("dictionary_english.txt");
            var averageLenghtOfWords = dictionary04.Average(x => x.Length);
            //Console.WriteLine(averageLenghtOfWords);

            //14. Get the average price of each category's products.
            var averagePriceOfProducts = ProductList.GroupBy(g => g.Category)
                .Select(n => new
                {
                    Catogry = n.Key,
                    AvgPrice = n.Average(p => p.UnitPrice)
                });
            //foreach (var price in averagePriceOfProducts)
            //{
            //    Console.WriteLine(price);
            //}
            #endregion

            #region LINQ - Ordering Operators
            //1. Sort a list of products by name
            var sortedByName = ProductList.OrderBy(s => s.ProductName);
            //foreach (var name in sortedByName)
            //{
            //    Console.WriteLine(name);
            //}

            //2. Uses a custom comparer to do a case -insensitive sort of the words in an array.
            string[] Arr04 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var sortedWords = Arr04
           .OrderBy(word => word, StringComparer.OrdinalIgnoreCase)
           .ToArray();
            //foreach (var word in sortedWords)
            //{
            //    Console.WriteLine(word);
            //}

            //3. Sort a list of products by units in stock from highest to lowest.
            var sortedByUnitsInStock = ProductList.OrderByDescending(p => p.UnitPrice);
            //foreach (var unit in sortedByUnitsInStock)
            //{
            //    Console.WriteLine(unit);
            //}

            //4. Sort a list of digits, first by length of their name
            //and then alphabetically by the name itself
            string[] Arr05 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var sortedByLengthThenAlpha = Arr05.OrderBy(a => a.Length).ThenBy(p => p);
            //foreach (var word in sortedByLengthThenAlpha)
            //{
            //    Console.WriteLine(word);
            //}

            // 5.Sort first by word length and then by a case
            //-insensitive sort of the words in an array.
            string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var q29 = words.OrderBy(a => a.Length).ThenBy(p => p, new CaseSentitveComparer());
            //foreach (var q in q29)
            //{
            //    Console.WriteLine(q);
            //}

            //6. Sort a list of products, first by category,
            //and then by unit price, from highest to lowest.
            var sortedByCatThenPriceDesc = ProductList.OrderBy(a => a.Category).ThenByDescending(p => p.UnitPrice);
            //foreach (var item in sortedByCatThenPriceDesc)
            //{
            //    Console.WriteLine(item);
            //}

            //7. Sort first by word length and then by a case-insensitive descending
            //sort of the words in an array.
            string[] Arr06 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var sortedByLengthThenByCaseDesc = Arr06.OrderBy(a => a.Length).ThenByDescending(p => p, new CaseSentitveComparer());
            //foreach (var word in sortedByLengthThenByCaseDesc)
            //{
            //    Console.WriteLine(word);
            //}

            //8. Create a list of all digits in the array whose second letter is 'i'
            //that is reversed from the order in the original array

            string[] Arr07 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var listCreated = Arr07.Where(p => p.Length > 1 && p[1] == 'i')
                .Reverse();
            //foreach (var item in listCreated)
            //{
            //    Console.WriteLine(item);
            //}



            #endregion

            #region LINQ - Partitioning Operators
            //1. Get the first 3 orders from customers in Washington
            var first3Orders = CustomerList.Where(p => p.City == "Washington").Take(3);
            //foreach (var first3 in first3Orders) 
            //{
            //    Console.WriteLine(first3);
            //}

            //2. Get all but the first 2 orders from customers in Washington.
            var allButFirst2 = CustomerList.Where(p => p.City == "Washington").Skip(2);
            //foreach (var item in allButFirst2)
            //{
            //    Console.WriteLine(item);
            //}

            //3. Return elements starting from the beginning of the array
            //until a number is hit that is less than its position in the array.

            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var fromBeginningToLessThanPos = numbers.TakeWhile((item, index) => item > index);
            //foreach (var item in fromBeginningToLessThanPos)
            //{
            //    Console.WriteLine(item);
            //}

            //4. Get the elements of the array starting
            //from the first element divisible by 3.
            int[] numbers02 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var fromFirstDivBy3 = numbers02.SkipWhile(item => item % 3 != 0);
            //foreach (var item in fromFirstDivBy3)
            //{
            //    Console.WriteLine(item);
            //}

            //5. Get the elements of the array starting from the first element less than its position.
            int[] numbers03 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var fromFirstToLessThanPos = numbers03.SkipWhile((item, index) => item > index);
            //foreach (var item in fromFirstToLessThanPos)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region LINQ - Projection Operators
            //1. Return a sequence of just the names of a list of products.
            var seqOfProdNames = ProductList.Select(p => p.ProductName);

            //foreach (var item in seqOfProdNames)
            //{
            //    Console.WriteLine(item);
            //}

            //2. Produce a sequence of the uppercase and
            //lowercase versions of each word in the original array (Anonymous Types).
            string[] Arr13 = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            var seqOfRevCapitalizing = Arr13.Select(x => new
            {
                Lower = x.ToLower(),
                Upper = x.ToUpper()
            }).ToList();
            //foreach (var item in seqOfRevCapitalizing)
            //{
            //    Console.WriteLine(item);
            //}

            //3. Produce a sequence containing some properties of Products
            //, including UnitPrice which 
            var seqProdInfo = ProductList.Select(c => new { Name = c.ProductName, Price = c.UnitPrice });
            //foreach(var prod in seqProdInfo)
            //{
            //    Console.WriteLine(prod);
            //}

            //4. Determine if the value of ints in an array match their position in the array.
            int[] Arr14 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var checkValueToIndex = Arr14.Select((n, i) => new
            {
                Index = n,
                position = n == i
            });
            //foreach( var checkValue in checkValueToIndex)
            //{
            //    Console.WriteLine(checkValue);
            //}

            //5. Returns all pairs of numbers from both arrays such that the number from
            //numbersA is less than the number from numbersB.
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };
            var comparingTwoArrs = numbersA.SelectMany(a => numbersB.Where(b => a < b)
                      .Select(b => new { A = a, B = b })
            );
            //foreach ( var item in comparingTwoArrs)
            //{
            //    Console.WriteLine(item);
            //}

            //6. Select all orders where the order total is less than 500.00.
            var allOrdersLessThan500 = CustomerList.SelectMany(p => p.Orders).Where(c => c.Total > 500);
            //foreach( var order in allOrdersLessThan500)
            //{
            //    Console.WriteLine(order);
            //}

            //7. Select all orders where the order was made in 1998 or later.
            var ordersMadeIn1998 = CustomerList.SelectMany(p => p.Orders).Where(c => c.OrderDate.Year >= 1998);
            //foreach(var order in ordersMadeIn1998)
            //{
            //    Console.WriteLine(order);
            //}
            #endregion

            #region LINQ - Quantifiers
            //Determine if any of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First) contain the substring 'ei'.
            string[] dictionary05 = File.ReadAllLines("dictionary_english.txt");
            var wordsContainei = dictionary05.Any(x => x.Contains("ei"));
            //foreach (var word in wordsContainei)
            //{
            //    Console.WriteLine(word);
            //}

            //2. Return a grouped a list of products only for categories
            //that have at least one product that is out of stock.
            var listOfCatsWithAtLeastOneProd = ProductList.GroupBy(p => p.Category)
                      .Where(g => g.Any(p => p.UnitsInStock == 0)).ToList();

            //3. Return a grouped a list of products only for categories that have all of their products in stock.
            var listOfCatsWithProdsInStock = ProductList.GroupBy(p => p.Category)
                      .Where(g => g.All(p => p.UnitsInStock > 0));
            #endregion

        }
    }

}
