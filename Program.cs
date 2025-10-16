#region Task1
//Console.WriteLine("ededi daxil et:");
//int number = int.Parse(Console.ReadLine());
//bool netice = CutEded(number);
//Console.WriteLine(netice);
//static bool CutEded(int number)
//{
//    if (number % 2 == 0)
//        return true;
//    else return false;
//}
#endregion
#region Task2
//Console.WriteLine("fahrenheit dereceni daxil et");
//double derece =double.Parse(Console.ReadLine());
//double celsius = FahrenheitToCelsius(derece);
//Console.WriteLine(celsius);
//static double FahrenheitToCelsius(double f)
//{
//    double c= (f - 32) * 5 / 9;
//    return c;
//}
#endregion
#region Task3
//Console.WriteLine("eded daxil et:");
//int number = int.Parse(Console.ReadLine());
//int[] bolenler = Bolenler(number);
//for (int i = 0; i < bolenler.Length; i++)
//{
//    Console.Write(bolenler[i] + " ");
//}
//static int[] Bolenler(int number)
//{
//    int count = 0;
//    for (int i = 1; i <= number; i++)
//    {
//        if (number % i == 0)
//        {
//            count++;
//        }
//    }
//    int[] bolenler = new int[count];
//    int index = 0;
//    for (int i = 1; i <= number; i++)
//    {
//        if (number % i == 0)
//        {
//            bolenler[index] = i;
//            index++;
//        }
//    }
//    return bolenler;
//}
#endregion
#region Task4
//Console.WriteLine("ededi daxil edin:");
//int n = int.Parse(Console.ReadLine());
//int fact = Factorial(n);
//Console.WriteLine(fact);
//static int Factorial(int n)
//{
//    int fact = 1;
//    for (int i = 1; i <= n; i++)
//    {
//        fact *= i;
//    }
//    return fact;
//}
#endregion
#region Task5
//Console.WriteLine("ededi daxil et:");
//int a = int.Parse(Console.ReadLine());
//bool netice = SadeEded(a);
//Console.WriteLine(netice);
//static bool SadeEded(int a)
//{
//    int count = 0;
//    for (int i = 1; i <= a; i++)
//    {
//        if (a % i == 0)
//            count++;
//    }
//    if (a < 2)
//        return false;
//    else if (count > 2)
//        return false;
//    else return true;
//}
#endregion
#region Task6
//int[] arr = { 12, 23, 21, 4, 67 };
//double edediOrta =EdediOrta(arr);
//Console.WriteLine(edediOrta);
//static double EdediOrta(int[] arr)
//{
//    double cem = 0;
//    foreach (int eded in arr)
//    {
//        cem += eded;
//    }
//    return cem / arr.Length;
//}
#endregion
#region Task7
//int[] arr = { 12, 23, 21, 4, 67 };
//int ededler = SadeEdedler(arr);
//Console.WriteLine(ededler);
//static int SadeEdedler(int[] arr) { 
//int count = 0;
//foreach (int eded in arr)
//{
//    for (int i = 0; i <=eded ; i++)
//    {
//        if (eded % i == 0)
//            count++;
//    }
//}
//    if (count <= 2)
//        return ededler;

//}
#endregion