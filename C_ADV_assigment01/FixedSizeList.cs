using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_ADV_assigment01
{
    internal class FixedSizeList<T>:List<T>
    {
        public int value = 10;
        public List<T> list = new List<T>(10);
        public void Add01(T index) {
            if (list.Count <= 9)
            {

                list.Add(index);
            }
            else {

                Console.WriteLine("you can`t enter any more for number 10");
            }
        
        
        }

        public void Get01() {

            foreach (T item in list) { Console.WriteLine(item); }
        
        }

    }
}
