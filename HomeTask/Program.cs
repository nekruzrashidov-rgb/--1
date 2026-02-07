
//     1

//     int n = Convert.ToInt32(Console.ReadLine());
//     double foiz = 0; 
//     if(n < 100)
// {
//     foiz = 0.05;
// }
//    else if(n <= 200)
// {
//     foiz = 0.07;
// }
//    else{
//     foiz = 0.10;
// }
//     double natija = n + n * foiz;
//     System.Console.WriteLine((int)natija);




//     2

// //     string[] nek = Console.ReadLine().Split();
// //     int n = int.Parse(Console.ReadLine());    
// //     int sum = 1;
// //     for(int i = 0; i < n; i++)
// // {
// //     int raqam = int.Parse(nek[i]);
// //     sum = sum * raqam;

// //     if(raqam < 0)
// //     {
// //         Console.Write("(" + raqam + ")");
// //     }
// //     else
// //     {
// //         Console.Write(raqam);
// //     }
// //     if (i < n - 1)
// //     {
// //         Console.Write("*");
// //     }
// // }
// //     System.Console.Write("=" + sum);
// //     System.Console.WriteLine();





//   3
    
//       int n = Convert.ToInt32(Console.ReadLine());

//         int max = int.MinValue;
//         int ind1 = -1;

//         for (int i = 0; i < n; i++)
//         {
//             int raqam = Convert.ToInt32(Console.ReadLine());

//             if (raqam > max)
//             {
//                 max = raqam;
//                 ind1 = i;
//             }
//         }

//         Console.WriteLine(ind1);





    // 4

    //     int n = Convert.ToInt32(Console.ReadLine());
    //     
    //      int[] arr = new int[n];
    // 
    //      string[] array = Console.ReadLine().Split();
    //      
    //       for (int i = 0; i < n; i++){
    //      
    //        arr[i] = Convert.ToInt32(array[i]);
    
    // }
    //        bool name = false;
    //       for (int i = 0; i < n - 1; i++)
    
    // {
    //     if ((arr[i] > 0 && arr[i + 1] > 0) || (arr[i] < 0 && arr[i + 1] < 0))
    //          {
    //             name = true;
    //             break;
    //          }
    
    // }
    //      Console.WriteLine(name ? "YES" : "NO");




    // 5

    
    //   int n = Convert.ToInt32(Console.ReadLine());

    //     int min = int.MaxValue;
    //     int ind1 = 0;

    //     for (int i = 0; i < n; i++)
    //     {
    //         int raqam = Convert.ToInt32(Console.ReadLine());

    //         if (raqam < min)
    //         {
    //             min = raqam;
    //             ind1 = i;
    //         }
    //     }

    //     Console.WriteLine(ind1);



        // 6

        // int n = Convert.ToInt32(Console.ReadLine());
        
        // string satr = Console.ReadLine();
        // string[] a = satr.Split();

        // int nek = 0;


        // for (int i = 1; i < n - 1; i++)
        // {
        //     int chap = Convert.ToInt32(a[i - 1]);
        //     int bayn = Convert.ToInt32(a[i]);
        //     int rost = Convert.ToInt32(a[i + 1]);

        //     if (bayn > chap && bayn > rost)
        //     {
        //         nek++;
        //     }
        // }
        // Console.WriteLine(nek);



        

        // 7
  
        // int obshi = 0;
        // int cnt = 0;

        // while (true)
        // {
        //     Console.WriteLine("Give a number:");
        //     Console.Write("> ");

        //     int i = Convert.ToInt32(Console.ReadLine());

        //     if (i == 0)
        //         break; 

        //     obshi += i;
        //     cnt++;
        // }

        // Console.WriteLine("Sum of numbers: " + obshi);
        // Console.WriteLine("Count of numbers: " + cnt);
        

        