using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Channels;

namespace CSharpAdvanced_Assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1
            //var range = new Range<int>(5, 15);
            //var length = range.length();
            //Console.WriteLine(length);
            //Console.WriteLine(range.isInRange(7));

            //-------------------------------------------------------------------
            // 2
            //ArrayList list1 = new ArrayList(5) { 1, "string", 3.4};
            //ArrayList list2 = new ArrayList() { 1, 2, 3, 4, 5 };

            //try
            //{
            //    Console.WriteLine("list1 before reverse");
            //    foreach(object o in list1)
            //        Console.WriteLine(o);

            //    Helper.reverse(list1);

            //    Console.WriteLine("list1 after reverse");
            //    foreach (object o in list1)
            //        Console.WriteLine(o);

            //    Console.WriteLine("list2 before reverse");

            //    foreach (object o in list2)
            //        Console.WriteLine(o);

            //    Helper.reverse(list2);

            //    Console.WriteLine("list2 after reverse");
            //    foreach (object o in list2)
            //    {
            //        Console.WriteLine(o);
            //    }

            //}catch (Exception e)
            //{
            //    Console.WriteLine(e.Message);
            //}

            //-----------------------------------------------------------------------------
            // 3
            //List<int> numbers = new List<int>() { 1,  2, 3, 4, 5, 6, 7 };

            //List<int> evenNumbers = Helper.getEvenNumbers(numbers);

            //evenNumbers.ForEach(e => Console.WriteLine(e));

            //-----------------------------------------------------------------
            // 4

            //FixedSizeList<int> list = new FixedSizeList<int>(5);

            //list.Add(1);
            //list.Add(2);
            //Console.WriteLine($"Index of elelment 2: {list.IndexOf(2)}");
            //Console.WriteLine($"Size: {list.Size}, Capacity: {list.Capacity}");
            //list.Add(3);
            //Console.WriteLine($"element at position 2: {list.ElementAt(2)}");
            //list.Add(4);
            //Console.WriteLine($"Size: {list.Size}, Capacity: {list.Capacity}");
            //list.Add(5);
            //Console.WriteLine($"Size: {list.Size}, Capacity: {list.Capacity}");
            //Console.WriteLine();
            //foreach ( int i in list ) Console.WriteLine(i);
            //try
            //{
            //    list.Add(6);
            //}catch (Exception ex) { Console.WriteLine(ex.Message);}

            //try
            //{
            //    Console.WriteLine(list.ElementAt(10));
            //}
            //catch (Exception ex) { Console.WriteLine(ex.Message); }

            //----------------------------------------------------------------
            // 5
            //Dictionary<char, int> charsCount = new Dictionary<char, int>();
            //string str = "some string for testing";

            //foreach(char c in str)
            //{
            //    if(charsCount.ContainsKey(c))
            //        charsCount[c]++;
            //    else
            //       charsCount.Add(c, 1);
            //}

            //foreach(KeyValuePair<char, int> pair in charsCount)
            //{
            //    if(pair.Value == 1)
            //    {
            //        Console.WriteLine($"The first non-repeated character: {pair.Key}," +
            //            $" and the position: {getCharPos(str, pair.Key)}");
            //        break;
            //    }
            //}
        }

        static int getCharPos([DisallowNull] string str, char key)
        {
            for(int i =0; i < str.Length; i++)
            {
                if (str[i] == key)
                    return i;
            }
            return -1;
        }
    }
}
