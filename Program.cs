using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace C_Adv02
{

    internal class Program
    {
        #region Q3  Given a Queue, implement a function to reverse the elements of a queue using a stack.

        //public static void ReverseQueueUsingStack()
        //{

        //    Queue<int> queue = new Queue<int>();
        //    Stack<int> stack = new Stack<int>();
        //    int size;
        //    Console.Write("Enter the size of the queue: ");
        //    size = int.Parse(Console.ReadLine());

        //    for (int i = 0; i < size; i++)
        //    {
        //        Console.Write($"Enter element {i + 1}: ");
        //        queue.Enqueue(int.Parse(Console.ReadLine()));
        //    }

        //    while (queue.Count > 0)
        //    {
        //        stack.Push(queue.Dequeue());
        //    }


        //    while (stack.Count > 0)
        //    {
        //        queue.Enqueue(stack.Pop());
        //    }


        //    foreach (int i in queue)
        //    {
        //        Console.Write($"{i} ");
        //    }
        //}
        #endregion Q4

        #region Q5 Given an array, implement a function to remove duplicate elements from an array.
        //public static void RemoveDuplicate()
        //{
        //    ArrayList numbers = new ArrayList();

        //    int.TryParse(Console.ReadLine(), out int size);

        //    Console.WriteLine("Enter the elements of the array:");
        //    for (int i = 0; i < size; i++)
        //    {
        //        Console.Write($"Element {i + 1}: ");
        //        numbers.Add(int.Parse(Console.ReadLine()));
        //    }

        //    for (int i = 0; i < numbers.Count; i++)
        //    {
        //        for (int j = i + 1; j < numbers.Count; j++)
        //        {
        //            if (numbers[i].Equals(numbers[j]))
        //            {
        //                numbers.RemoveAt(j);

        //            }
        //        }
        //    }
        //            foreach (int number in numbers)
        //            {
        //                Console.Write($"{number} ");
        //            }
        //}

        #endregion

        #region Q6 Given an array list , implement a function to remove all odd numbers from it.
        //public static void RemoveOddNumbers()
        //{
        //    List<int> numbers = new List<int>();
        //    Console.WriteLine("enter size of list");
        //    int.TryParse(Console.ReadLine(), out int size);
        //    for (int i = 0; i < size; i++)
        //    {
        //        numbers.Add(int.Parse(Console.ReadLine()));

        //    }

        //    for (int i = 0; i < numbers.Count; i++)
        //    {
        //        if (numbers[i] % 2 != 0)
        //        {
        //            numbers.RemoveAt(i);
        //        }
        //    }
        //    foreach (int i in numbers)
        //    { Console.WriteLine(i); }
        //}




        #endregion

        #region Q8 Create a function that pushes a series of integers onto a stack
        //public static void SearchTargetInStack()
        //{
        //    Stack<int> stack = new Stack<int>();
        //    Console.WriteLine("enter size of stack");
        //    int.TryParse(Console.ReadLine(), out int size);
        //    Console.WriteLine("enter the target ");
        //    int.TryParse(Console.ReadLine(), out int target);
        //    int count = 0;


        //    for (int i = 0; i < size; i++)
        //    {
        //        Console.WriteLine($"element:{i + 1}");
        //        stack.Push(int.Parse(Console.ReadLine()));


        //    }
        //    while(stack.Count>0)
        //    {

        //        if (stack.Pop() == target)
        //        {
        //            Console.WriteLine($"Target was found successfully and the count = {count}");
        //            return;
        //        }
        //            count++;

        //    }
        //            Console.WriteLine("Target Not Found");



        //}
        #endregion

        static void Main(string[] args)
            {
            #region Q1
            //ArrayList numbers = new ArrayList();
            //int queries, size;
            //Console.Write("Enter the size: ");
            //size = int.Parse(Console.ReadLine());

            //Console.Write("Enter the number of queries: ");
            //queries = int.Parse(Console.ReadLine());

            //Console.Clear();

            //Console.WriteLine("Enter the elements of the ArrayList");

            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Element {i + 1}: ");
            //    numbers.Add(int.Parse(Console.ReadLine()));
            //}

            //foreach (int number in numbers)
            //{
            //    Console.Write($"{number} ");
            //}

            //for (int j= 0; j < queries; j++) { 

            //        Console.Write($"Enter query {j + 1}: ");
            //        int query = int.Parse(Console.ReadLine());
            //        int count = 0;
            //    foreach (int i in numbers)
            //    {
            //        if (i>=query)
            //        {
            //            count++;
            //        }

            //    }
            //    Console.WriteLine(count);
            //}
            #endregion

            #region Q2

            //ArrayList Numbers = new ArrayList();
            //int n;
            //Console.Write("Enter the number of elements: ");
            //n =int.Parse(Console.ReadLine());
            //for (int i = 0; i < n; i++)
            //{
            //    Console.Write($"Enter element {i + 1}: ");
            //    Numbers.Add(int.Parse(Console.ReadLine()));

            //    for (int j=i;j<n;j++) 
            //    {

            //        if (Numbers[j] == Numbers[i])
            //        {
            //            Console.WriteLine("yes");
            //        }
            //        else
            //        {
            //            Console.WriteLine("no");
            //        }

            //    }
            //}
            #endregion

            #region q3

            //ReverseQueueUsingStack();


            #endregion

            #region Q5

            //RemoveDuplicate();


            #endregion

            #region Q6
            // RemoveOddNumbers();
            #endregion

            #region Q7
            //Queue<object> queue = new Queue<object>();


            //queue.Enqueue(1);           
            //queue.Enqueue("Apple");     
            //queue.Enqueue(5.28);
            //queue.Enqueue(true);

            //Console.WriteLine("Elements in the queue:");
            //foreach (object item in queue)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q8
            //SearchTargetInStack();

            #endregion

            #region Q9  Given two arrays, find their intersection. Each element in the result should appear as many times as it shows in both arrays.

            //ArrayList array1 = new ArrayList();
            //ArrayList array2 = new ArrayList();
           

            //int size1, size2;
            //Console.Write("Enter the size of the first array: ");
            //size1 = int.Parse(Console.ReadLine());

            //Console.Write("Enter the size of the second array: ");
            //size2 = int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter the elements of the first array:");
            //for (int i = 0; i < size1; i++)
            //{
            //    Console.Write($"Element {i + 1}: ");
            //    array1.Add(int.Parse(Console.ReadLine()));
            //}

            //Console.WriteLine("Enter the elements of the second array:");
             
            //for (int i = 0; i < size2; i++)
            //{
            //    Console.Write($"Element {i + 1}: ");
            //    array2.Add(int.Parse(Console.ReadLine()));
            //}

            //ArrayList intersection = new ArrayList();

            //foreach (int item in array1)
            //{
            //    if (array2.Contains(item) && !intersection.Contains(item))
            //    {
            //        intersection.Add(item);
            //    }
            //}

            
            //Console.WriteLine("Intersection of the two arrays:");
            //foreach (int number in intersection)
            //{
            //    int count = 0;

            //    foreach (int x in array1)
            //        if (x == number)
            //            count++;

            //    foreach (int x in array2)
            //        if (x == number)
            //            count++;

            //    Console.WriteLine($"{number} Count : {count}");
            //}
            #endregion

        }

    }
    }

