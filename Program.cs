
//task1
//int n = int.Parse(Console.ReadLine());
//        string[] arr = Console.ReadLine().Split();
//
//        int cnt = 0;
//
//        for (int i = 0; i < n; i++)
//        {
//            int x = int.Parse(arr[i]);
//            if (x % 2 == 0)
//            {
//                cnt++;
//            }
//        }
//
//        Console.WriteLine(cnt);
    

//task2
    //   int n = int.Parse(Console.ReadLine());
    //     string[] arr = Console.ReadLine().Split();
//
    //    int max = int.MinValue;
    //    int secondMax = int.MinValue;
//
    //    for (int i=0; i<n; i++)
    //    {
    //        int x = int.Parse(arr[i]);
//
    //        if (x>max)
    //        {
    //            secondMax=max;
    //            max=x;
    //        }
    //        else if (x>secondMax && x <max)
    //        {
    //            secondMax = x;
    //        }
    //    }
//
    //    Console.WriteLine(secondMax);
    

//task3
//int a = Convert.ToInt32(Console.ReadLine());
//
//int[] arr = new int[a];
//
//for(int i = 0; i < a; i++)
//{
//    arr[i] = Convert.ToInt32(Console.ReadLine());
//}
//arr.Sort<int>();
//
//for(int i = a-1; i >= 0; i--)
//
//{
//    if(arr[i] < arr[a - 1])
//
//    {
//        System.Console.WriteLine(arr[i]);
//        
//        break;
//    }
//}

//task 5
// bool IsPrime(int number)
// {
//      int cnt = 0;
//     for (int i = number; i >= 1; i--)
//     {
//         if ( number % i == 0 ) cnt++;
//     }
//     if (cnt>2) return true;
//     return false;
// } 
// System.Console.WriteLine(IsPrime(7));


//task6
//int FindMax(int a, int b, int c)
//{
//    if(a>=b && a>b || (a<b && a>b )) return a;

//    if(b>=a && b>c || (b<a && b>c )) return b;

//    return c;
//}
//int a =Convert.ToInt32(Console.ReadLine());

//int b =Convert.ToInt32(Console.ReadLine());

//int c =Convert.ToInt32(Console.ReadLine());

//Console.WriteLine(FindMax(a,b,c));




   //task7
//int CountPositive(int[] n)
//
//
//    int cnt = 0;
//
//    foreach (int x in n)
//    {
//        if (x > 0)
//            cnt++;
//    }
//
//    return cnt;
//}
//
// int[] numbers = { -1, 2, -3, 4, 6 };
//
// int result = CountPositive(numbers);
//
// Console.WriteLine(result);
    

     


   

 //task8
    // bool Contains(int[] arr, int  value)
    //{
    //    foreach (int x in arr)
    //    {
    //        if (x == value)
    //            return true;
    //    }
    //    return false;
    //}
    //    int[] number = { 3, 7, 10, 2 };
    //    bool result = Contains(number, 7);
    //    Console.WriteLine(result);
    


//task9

//
//     int Sum(int n)
//    {
//        if (n == 1)
 // {
//           return 1;
 //   }
//
//     return n + Sum(n - 1);
//   }
//
//  
//    int n = Convert.ToInt32(Console.ReadLine());
//
//   Console.WriteLine(Sum(n));
//    




  //task10
 //    int CountDigits(int number)
 //   {
 //       if (number < 10)
 //       {
 //           return 1;
 //       }
//
 //       return 1 + CountDigits(number / 10);
 //   }
//
 // 
 //       int n = Convert.ToInt32(Console.ReadLine());
//
 //       Console.WriteLine(CountDigits(n));
    


    

  


  
   
