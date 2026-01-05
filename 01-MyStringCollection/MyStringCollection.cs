using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace _01_MyStringCollection
{
    internal class MyStringCollection
    {
        //We use composition instead of inheritance
        //because MyStringCollection does not is-a List<string>;
        //it merely uses one, and inheritance would expose unwanted behavior
        //and break encapsulation.
        //Inheritance is for behavior specialization.
        //Composition is for behavior reuse.
        //Your goal here is reuse, not specialization.

        List<string> MyList;
        public MyStringCollection()
        {
            MyList = new List<string>(); 
        }

        public void Add(string item)
        {
            //Apply Business Logic Rules If Found
            if (string.IsNullOrWhiteSpace(item))
                throw new ArgumentException();

            MyList.Add(item);
        }
        public bool Remove(string item)
        {
            return MyList.Remove(item);
        }

        public bool Contains(string item)
        {
            return MyList.Contains(item);
        }

        public void PrintAll()
        {
            foreach (string item in MyList)
            {
                Console.WriteLine(item);
            }
           // Console.WriteLine(string.Join(" ,",MyList));
        }








    }
}
