using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
namespace ass_8
{
    internal class Range<T> where T : IComparable<T> ,INumber<T>
    {
        public T minValue { get; set; }
        public T maxValue { get; set; }
        public Range(T minValue, T maxValue)
        {
            this.minValue = minValue;
            this.maxValue = maxValue;
        }
        public bool IsInRange(T value)
        {
            if (value is not null)
            {
                if (value.CompareTo(minValue) > 0 && value.CompareTo(maxValue)<0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return false;
        }
        public T Length ()
        {
            return maxValue - minValue;
        }
        public override string ToString() 
        
        {
            return $"({minValue}, {maxValue})";
        } 

        public static void Swap(ref T value1,ref T Value2)
        {
            T temp =value1 ;
            value1 = temp ;
            temp = Value2;
        }
        public static void ArrayReversed(T[] array)
        {
            int left = 0;
            int right = array.Length-1;

            while (left < right)
            {
            
            Swap(ref array[left],ref array[right]);
                left++;
                right--;
            }

        }

        

    }
}
