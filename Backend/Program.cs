#region 1

//Console.WriteLine("write down your age");
//bool isValid = int.TryParse(Console.ReadLine(), out int age);
//if (isValid)
//{
//    if (age >= 18)
//    {
//        Console.WriteLine("გილოცავ! ხმის მიცემის უფლება გაქვთ");
//    }
//    else
//    {
//        Console.WriteLine("სამწუხაროდ ხმის მიცემის უფლება ჯერ არ გაქვთ");
//    }
//}
#endregion
#region 2
//int num1 = 25;
//int num2 = 63;
//int num3 = 10;
//if (num1> num2 && num1>num3)
//{
//    Console.WriteLine("num1 is the greatest");
//}
//else if (num2>num1&& num2 > num3)
//{
//    Console.WriteLine("num2 is the greatest");
//}
//else
//{
//    Console.WriteLine("num3 is the greatest");
//}
#endregion
#region 3
int[][] numarrays = [[1, 2], [3, 2], [2, 2]];

for (int i = 0; i < numarrays.Length; i++)
{
    
    int sum = 0;
    for (int j = 0; j < numarrays[i].Length; j++)
    {
        sum += numarrays[i][j];
       

    }
    if (numarrays[i][0] == numarrays[i][1])
        {
            sum =sum * 3;
        }
    Console.WriteLine(sum);
}
#endregion