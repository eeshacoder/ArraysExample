using Microsoft.SqlServer.Server;
using System;

namespace ArraysExample
{
    class Program
    {
        static void Main()
        {
            // Normal string variable declaration:
            //===================================
            //string studentname1="uday";
            //string studentname2="anil";
            //string studentname3="vasu";
            //string studentname4="raghu";
            //string studentname5="sachin";
            //string studentname6="vasu2";
            //string studentname7="uday1";
            //string studentname8="uday2";
            //string studentname9="uday3";
            //string studentname10="uday4";
            //string studentname11="uday5";
            //string studentname12="uday6";
            //string studentname13="uday7";
            //string studentname14="uday8";
            //string studentname15="uday9";
            //=================================


            //DataType[] refvaraibalename=new DataType[size] {'value1','value2',.....}
            //create an array with 5 elements.
            int[] a = new int[5] { 10, 20, 50, 80, 100 };
            //int[] a=new int[size]{0,1,2,3,4}

            string[] ar = new string[15] { "uday", "anil", "vasu", "raghu", "sachin", "vasu2", "uday1", "uday2", "uday3", "uday4", "uday5", "uday6", "uday7", "uday8", "uday9" };



            //get values from array, based on the index
            Console.WriteLine(a[0]);
            Console.WriteLine(a[1]);
            Console.WriteLine(a[2]);
            Console.WriteLine(a[3]);
            Console.WriteLine(a[4]);
           // Console.WriteLine(a[5]);//5th poisition is not there.
            //---PRINT THE VALUES OF STRING[] USING FOREACH.
            Console.WriteLine("string elements print here");
            Console.WriteLine();
            foreach (var item in ar)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine();

            Console.WriteLine();

            Console.ReadKey();
        }
    }
}


