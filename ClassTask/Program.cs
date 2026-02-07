
// 1


// int max = int.MinValue;
// while (true)
// {
//     int a = Convert.ToInt32(Console.ReadLine());
//     if(a==0) break;
//     if(a>max) max=a;
// }
// System.Console.WriteLine(max);




//     2

//     string[] input = Console.ReadLine().Split();
//     int a = int.Parse(input[0]);
//     int n = int.Parse(input[1]);  
//     int sum = 0;
//     int alls = 1;
//     for (int i = 0; i <= n; i++)
// {
//     sum += alls;
//     alls *= a;
// }
// Console.WriteLine(sum);




//     3

//     string[] s = Console.ReadLine().Split();
//     int nek = 0;
//     int peshina = 1;

//     for (int i = 0; i<s.Length; i++)
// {
//     int raqam = Convert.ToInt32(s[i]);

//     if (raqam == 0 && peshina == 0)
//     {
//         break;
//     }

//     nek = nek + raqam;
//     peshina = raqam;
// }
//     Console.WriteLine(nek);




    int n = Convert.ToInt32(Console.ReadLine());
    string[] s = Console.ReadLine().Split();

    bool nek = false;

    for (int i = 0; i < n - 1; i++)
{
    int raq1 = int.Parse(s[i]);
    int raq2 = int.Parse(s[i + 1]);
    if((raq1 > 0 && raq2 > 0) || (raq1 < 0 && raq2 < 0))
    {
        nek =  true;
        break;
    }  


}   

    if (nek){
    Console.WriteLine("YES");
    }

    else{
    Console.WriteLine("NO");
    }