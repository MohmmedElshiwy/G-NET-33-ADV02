// namespace G_NET_33_ADV02;
// public class ProductsMangement
// {    

// private static readonly List<Product> products = new List<Product>();

//    public static IReadOnlyList<Product> Products => products.AsReadOnly();

//     public static void AddProduct(Product product)
//     {
//         products.Add(product);
//     }

//     // using Func Delegate because we want to return a bool value
//     public static List<Product> SearchProducts( Func<Product, bool> filter)
//     {
     
//         return products.Where(filter).ToList();
//     }
    


//     public static void PrintProducts(string title,IReadOnlyList<Product> products)
//     {   
//         Console.WriteLine($"=========={title}==========");
//         foreach (var product in products)
//         {
//             Console.WriteLine($" Name: {product.Name} ــ Price: {product.Price} ــ Stock: {product.Stock}");
//             System.Console.WriteLine("--------------------------------------------------");
//         }
        
//     }

//         // using Action Delegate because we don't want to return a value
//     public static void PrintReport(string title,IReadOnlyList<Product> products ,Action<Product> printAction)
//     {
//         Console.WriteLine($"=========={title}==========");
//         foreach (var product in products)
//         {
//             printAction(product);
//         }
//     }



//     // using Func Delegate because we want to return a value 
//     public static List<T> TransformProducts<T>(IReadOnlyList<Product> products, Func<Product, T> transformFunc)
//     {
        
//         List<T> result = new ();
//         foreach(var p in products) result.Add(transformFunc(p));
//         return result;
//     }

//     public static IReadOnlyList<Product> FilterProducts(Predicate<Product> filter)
//     {
//         return products.Where(p => filter(p)).ToList();
//     }

// }