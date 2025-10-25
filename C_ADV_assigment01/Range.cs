using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace C_ADV_assigment01
{
    internal class Range<T> where T: IComparable<T>
    {
        public T? Min_Value {  get; set; }
        public T? Max_Value { get; set; }
        public T?[] ranges {  get; set; } 

        public Range(T min ,T max )
        {
             Min_Value = min;
            Max_Value = max;
           
        }
        public bool IsRange( T value ) {
            return value.CompareTo( Min_Value ) >= 0&& value.CompareTo(Max_Value)<=0;

        
        
        }
        public int Length() {
            if (Max_Value is IConvertible && Min_Value is IConvertible)
            {
                int d = Convert.ToInt32(Max_Value);
                int c = Convert.ToInt32(Min_Value);
                return d - c;

            }
            else return -1;
        }

        
        
        }



    }

