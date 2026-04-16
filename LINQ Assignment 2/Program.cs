using LINQ.DataSources;
using LINQ.Models;

namespace LINQ_Assignment_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ2

            #region Q1

            // Method syntax 
            //var result = Source.ProductList.OrderByDescending(p => p.UnitPrice).Take(3);

            #endregion

            #region Q2
            //int pageNumber = 2;
            //int pageSize = 5;
            //var result = Source.ProductList.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            #endregion

            #region Q3

            //var result = Source.ProductList.Where(p => p.UnitPrice < 25 ).OrderBy(p => p.UnitPrice);

            #endregion

            #region Q4

            //var result = Source.ProductList.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);
            //Console.WriteLine($"Is all seafood products in stock? {result}");
            #endregion

            #region Q5

            //int[] IDs = { 1, 3, 5, 7, 9 };

            //var result = IDs.Contains(9);
            //Console.WriteLine($"Is 9 in the array? {result}");
            #endregion

            #region Q6

            //var result = Source.ProductList.GroupBy(p => p.Category);

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Category: {item.Key}\nCategory Count: {item.Count()}");
            //}
            #endregion
            #region Q7

            //var result = Source.ProductList.GroupBy(p => p.Category);

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Category: {item.Key}\nCategory Count: {item.Count()}");
            //    foreach (var product in item)
            //    {
            //        Console.WriteLine($"product name :{product.ProductName}");

            //    }
            //}
            #endregion
            #region Q8

            //var result = Source.ProductList.GroupBy(p => p.Category).Where(g => g.Count() > 3);

            #endregion
            #region Q9

            //QUERY SYNTAX
            //var result = from customer in Source.CustomerList
            //             group customer by customer.Country 
            //             into countryGroup
            //             where countryGroup.Count() > 2
            //             select new
            //             {
            //                 Country = countryGroup.Key,
            //                 Count = countryGroup.Count(),
            //                 TotalOrders =  countryGroup.Sum(c => c.Orders.Count())
            //             };
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Country: {item.Country}\nCountry Count: {item.Count}\nTotal Orders Amount: {item.TotalOrders}");
            //}
            #endregion
            #region Q10

            //var result = Source.ProductList.Sum(c => c.UnitsInStock);
            //Console.WriteLine($"Total Units in Stock: {result}");
            #endregion
            #region Q11

            //var MinPrice = Source.ProductList.Min(p => p.UnitPrice);
            //var Maxprice = Source.ProductList.Max(p => p.UnitPrice);
            //var OrderWithMinPrice = Source.ProductList.Where(p => p.UnitPrice == MinPrice);
            //var OrderWithMaxPrice = Source.ProductList.Where(p => p.UnitPrice == Maxprice);
            ////Console.WriteLine($"Minimum Price: {MinPrice}\nMaximum Price: {Maxprice}");
            //foreach (var item in OrderWithMaxPrice)
            //{
            //    Console.WriteLine($"{item}\nWith Amount {Maxprice}");
            //}
            //foreach (var item in OrderWithMinPrice)
            //{
            //    Console.WriteLine($"{item}\nWith Amount {MinPrice}");
            //}
            #endregion
            #region Q12

            //var result = Source.ProductList.Select(p => p.Category).Distinct();
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item}");
            //}
            #endregion
            #region Q13
            //int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            //int[] setB = { 3, 6, 9, 12, 15, 13 };

            //var result = setA.Except(setB);

            #endregion
            #region Q14
            //string[] list1 = { "Germany", "France", "UK", "Spain" };
            //string[] list2 = { "france", "SPAIN", "Italy" };

            //var result = list1.Except(list2, StringComparer.OrdinalIgnoreCase);

            #endregion
            #region Q15

            //var result = Source.ProductList.ToDictionary(p => p.ProductID);

            //var result1 = result[4];
            //Console.WriteLine($"Product with ID 4: {result1}");
            #endregion
            #region Q16

            //var result = Source.ProductList.First(p => p.UnitPrice > 50);

            //Console.WriteLine($"First Product with Unit Price greater than 50: {result}");
            #endregion
            #region Q17


            //var result = Source.ProductList.FirstOrDefault(p => p.UnitPrice > 500);

            //if (result != null)
            //{
            //    Console.WriteLine($"Found: {result.ProductID}, Price: {result.UnitPrice}");
            //}
            //else
            //{
            //    Console.WriteLine("No products found above 500");
            //}
            #endregion
            #region Q18
            //int number = 7;

            //var result = Enumerable.Range(1, 10).Select(i => new
            //{
            //    Expression = $"{number} x {i}",
            //    Result = number * i
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Expression} = {item.Result}");
            //}
            #endregion
            #region Q19

            //var result = Enumerable.Range(1,30).Where(i => i % 2 ==0).ToList();
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"The even numbers is {item}");
            //}
            #endregion
            #region Q20

            //var result = Source.ProductList.Take(3).Select(p => p.ProductName)
            //    .Concat(Source.CustomerList.Take(3).Select(c => c.CompanyName));
            //var result = Source.ProductList.Take(3).Select(p => p.ProductName)
            //    .Zip(Source.CustomerList.Take(3).Select(c => c.CompanyName), (product, customer) => $"{product} - {customer}");

            #endregion

            #region Q21

            var result = Source.ProductList.Take(3).Select(p => p.ProductName)
                .Zip(Source.CustomerList.Take(3).Select(c => c.CompanyName), (product, customer) => $"{product} sold to {customer}");


            #endregion
            foreach (var item in result)
            {
                Console.WriteLine($"{item}");
            }
            #endregion
        }
    }
}
