namespace _01_MyStringCollection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyStringCollection collection = new MyStringCollection();
            collection.Add("Apple");
            collection.Add("Banana");
            // collection.Add("   ");//Throw Exception
            collection.PrintAll();

            Console.WriteLine(collection.Contains("Apple"));
            collection.Remove("Apple");

            collection.PrintAll();
         
        }
    }
}
