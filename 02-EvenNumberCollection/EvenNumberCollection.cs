using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace _02_EvenNumberCollection
{
    internal class EvenNumberCollection :IEnumerable <int>
    {
        List<int> numbers;
        public EvenNumberCollection(List<int> numbers)
        {
            this.numbers = numbers;
        }

        public IEnumerator<int> GetEnumerator()
        {
            foreach (int num in numbers)
            {
                if (num % 2 == 0)
                {
                    yield return num;
                }
            }
        }
        //for non-genric
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }













    }
}
