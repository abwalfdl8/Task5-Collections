using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace _03_EvenNumberCollectionUsingIEnumerator
{
    internal class EvenNumberCollection :IEnumerable<int>
    {

        List<int> numbers;
        public EvenNumberCollection(List<int> numbers)
        {
          this.numbers = numbers;
        }

        public IEnumerator<int> GetEnumerator()
        {
            return new EvenNumberEnumerator(this);
        }

        //for Non-generic IEnumerator
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }


        class EvenNumberEnumerator : IEnumerator<int>
        {
            EvenNumberCollection collection;
            int CurrentIndex;
            public EvenNumberEnumerator(EvenNumberCollection collection)
            {
                this.collection = collection;
                CurrentIndex = -1;
            }

            public bool MoveNext()
            {
                while (++CurrentIndex <= collection.numbers.Count())
                {
                    if (collection.numbers[CurrentIndex] % 2 == 0)
                    {
                        return true;
                    }
                }

                return false;

            }
   
            public int Current
            {
                get
                {
                    return collection.numbers[CurrentIndex];
                }
            }

            //Non Genric
            object IEnumerator.Current
            {
                get
                {
                    return Current;
                }
            }

            public void Reset()
            {
                CurrentIndex = -1;
            }
            public void Dispose()
            {

            }



        }









    }
}
