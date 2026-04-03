namespace G_NET_33_ADV02;

public class Program
{


    public static void Main(string[] args)
    {
        // ProductsMangement.AddProduct(new Product("laptop", "Electronics", 1200, 10));
        // ProductsMangement.AddProduct(new Product("Phone", "Electronics", 200, 25));
        // ProductsMangement.AddProduct(new Product("T-Shirt", "Clothing", 30, 100));
        // ProductsMangement.AddProduct(new Product("Jeans", "Clothing", 60, 50));
        // ProductsMangement.AddProduct(new Product("Chocolate", "Food", 5, 200));
        // ProductsMangement.AddProduct(new Product("Coffee Beans", "Food", 15, 80));
        // ProductsMangement.AddProduct(new Product("C# Book", "Books", 45, 30));
        // ProductsMangement.AddProduct(new Product("Novel", "Books", 20, 60));
        // ProductsMangement.AddProduct(new Product("HeadPhone", "Electronics", 150, 40));
        // ProductsMangement.AddProduct(new Product("Jacket", "Clothing", 120, 15));



        // #region firstTask
        // var electronicsProducts = ProductsMangement.SearchProducts(p => p.Category == "Electronics");
        // ProductsMangement.PrintProducts("Electronics Products", electronicsProducts);
        // System.Console.WriteLine();
        // var chepProducts = ProductsMangement.SearchProducts(p => p.Price < 50);
        // ProductsMangement.PrintProducts("Cheapest Products", chepProducts);
        // System.Console.WriteLine();
        // var inStockProducts = ProductsMangement.SearchProducts(p => p.Stock > 0);
        // ProductsMangement.PrintProducts("In Stock Products", inStockProducts);
        // System.Console.WriteLine();
        // var clothingProducts = ProductsMangement.SearchProducts(p => p.Category == "Clothing" && p.Price < 100);
        // ProductsMangement.PrintProducts("Clothing Products", clothingProducts);
        // System.Console.WriteLine();
        // #endregion

        // #region Action

        // // ShortDetails
        // ProductsMangement.PrintReport("Short Details", ProductsMangement.Products, p => Console.WriteLine($" {p.Name} ــ Price: {p.Price}"));

        // // All Details
        // ProductsMangement.PrintReport("All Details", ProductsMangement.Products, p => Console.WriteLine($"[ {p.Category}]  {p.Name} |  Price: {p.Price}$ | Stock: {p.Stock}"));

        // #endregion

        // #region Transform

        // // Summary
        // var summary = ProductsMangement.TransformProducts(ProductsMangement.Products, p => $"'{p.Name}' ({p.Price}$)");
        // System.Console.WriteLine("==========Products Summary==========");
        // foreach (var s in summary) Console.WriteLine(s);
        // System.Console.WriteLine("--------------------------------------------------\n");

        // System.Console.WriteLine("==========Products Price Label==========");
        // var transform = ProductsMangement.TransformProducts(ProductsMangement.Products, p =>
        // {
        //     string label = p.Price > 100 ? "Expensive" : "Affordable";
        //     return $"{p.Name}  {label}";
        // });
        // foreach (var t in transform) Console.WriteLine(t);
        // System.Console.WriteLine("--------------------------------------------------\n");


        // #endregion

    
    
        // #region Predicate

        // var lowStock = ProductsMangement.FilterProducts(p=> p.Stock<20);
        // foreach(var p in lowStock)System.Console.WriteLine($"[Low Stock] {p.Name} : Only {p.Stock} Left!");
            
        // #endregion
    }



}