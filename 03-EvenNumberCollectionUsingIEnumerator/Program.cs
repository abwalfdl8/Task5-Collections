namespace _03_EvenNumberCollectionUsingIEnumerator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>() {1,2,3,4,5,6,7,8,10};   
            EvenNumberCollection evens = new EvenNumberCollection(numbers);

            foreach(int EvenNumber in evens)
            {
                Console.WriteLine(EvenNumber);
            }



        }
    }
}
