using System;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Day06
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Task01 - Try&Catch Example.

            try
            {
                int[] arr = [10, 2, 30, 40];
                Console.WriteLine(arr[5]);

            }
            catch (Exception e)
            {
                throw new Exception("Custom Message=> ", e);
            }

            #endregion

            #region Task02 - MyList With Some Exceptions

            MyList<string> myList = new MyList<string>();
            myList.Add("ahmed");
            myList.Add("ali");
            myList.Add("osama");
            myList.Add("Mohamed");

            Console.WriteLine(myList[3]);//Mohamed
            Console.WriteLine(myList[4]);
            myList[4] = "zizooo";

            #endregion

            #region Task03 - Class Student Implement IDisposable to control the released of an object => no when released and control it.

            using Student s1 = new Student(1, "ahmed", 25);
            Console.WriteLine(s1);
            Console.WriteLine(GC.GetGeneration(s1));
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Console.WriteLine(GC.GetGeneration(s1));

            #endregion

        }
    }
}
