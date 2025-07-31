using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    static void String1()
    {
        //String1.Дан символ C.Вывести его код(то есть номер в кодовой таблице).
        Console.Write("Enter symbol C: ");
        char c = char.Parse(Console.ReadLine()!);
        Console.WriteLine((int)c);
    }

    static void String2()
    {
        //String2.Дано целое число N(32 ≤ N ≤ 126). Вывести символ с кодом, равным N
        Console.Write("Enter number N: ");
        int n = int.Parse(Console.ReadLine()!);
        Console.WriteLine("Character is " + (char)n);
    }

    static void String3()
    {
        //String3.Дан символ C. Вывести два символа, первый из которых предшествует
        //символу C в кодовой таблице, а второй следует за символом C.
        Console.Write("Enter symbol C: ");
        char c = char.Parse(Console.ReadLine()!);
        Console.WriteLine((char)(c - 1));
        Console.WriteLine(c);
        Console.WriteLine((char)(c + 1));
    }

    static void String4()
    {
        //String4.Дано целое число N(1 ≤ N ≤ 26). Вывести N первых прописных(то
        //есть заглавных) букв латинского алфавита
        Console.Write("Enter number N: ");
        int n = int.Parse(Console.ReadLine()!);
        for (int i = 0; i < n; i++)
        {
            //Console.WriteLine((char)((int)('A' + i)));
            Console.WriteLine((char)('A' + i));
        }
    }

    static void String5()
    {
        //String5.Дано целое число N(1 ≤ N ≤ 26). Вывести N последних строчных(то
        //есть маленьких) букв латинского алфавита в обратном порядке(начиная с буквы «z»).
        Console.Write("Enter number N: ");
        int n = int.Parse(Console.ReadLine()!);
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine((char)('z' - i));
        }
    }

    static void String6()
    {
        //String6.Дан символ C, изображающий цифру или букву(латинскую или русскую). 
        //Если C изображает цифру, то вывести строку «digit», если латинскую букву — вывести строку «lat», если русскую — вывести строку «rus».
        Console.Write("Enter symbol C: ");
        char c = char.Parse(Console.ReadLine()!);
        if (char.IsDigit(c))
            Console.WriteLine("digit");
        else if (Regex.IsMatch(c.ToString(), @"^[A-Za-z]$"))
            Console.WriteLine("lat");
        else if (Regex.IsMatch(c.ToString(), @"^[А-Яа-яЁё]$"))
            Console.WriteLine("rus");
        else
            Console.WriteLine("error");
    }

    static void String7()
    {
        //String7.Дана непустая строка.Вывести коды ее первого и последнего символа.
        Console.Write("Enter string A: ");
        string a = Console.ReadLine()!;
        Console.WriteLine((int)a.First());
        Console.WriteLine((int)a.Last());
    }

    static void String8()
    {
        //String8.Дано целое число N(> 0) и символ C.Вывести строку длины N, которая состоит из символов C.
        Console.Write("Enter number N: ");
        int n = int.Parse(Console.ReadLine()!);
        Console.Write("Enter symbol C: ");
        char symbol = char.Parse(Console.ReadLine()!);
        Console.WriteLine($"Result: {new string(symbol, n)}");
    }

    static void String9()
    {
        //String9◦. Дано четное число N(> 0) и символы C1 и C2.Вывести строку
        //длины N, которая состоит из чередующихся символов C1 и C2, начиная с C1
        Console.Write("Enter number N: ");
        int n = int.Parse(Console.ReadLine()!);
        Console.Write("Enter symbol C1: ");
        char c1 = char.Parse(Console.ReadLine()!);
        Console.Write("Enter symbol C2: ");
        char c2 = char.Parse(Console.ReadLine()!);
        for (int i = 0; i < n; i++)
            Console.Write((i % 2 == 0) ? c1 : c2);
    }

    static void String10()
    {
        //String10◦. Дана строка. Вывести строку, содержащую те же символы, но расположенные в обратном порядке
        Console.Write("Enter string: ");
        string text = Console.ReadLine()!;
        for (int i = text.Length - 1; i >= 0; i--)
            Console.Write(text[i]);
    }

    static void String11()
    {
        //String11.Дана непустая строка S.
        //Вывести строку, содержащую символы строки S, между которыми вставлено по одному пробелу.
        Console.Write("Enter string: ");
        string text = Console.ReadLine()!;
        for (int i = 0; i < text.Length; i++)
            Console.Write($"{text[i]} ");
    }

    static void String12()
    {
        //String12.Дана непустая строка S и целое число N(> 0).
        //Вывести строку, содержащую символы строки S, между которыми вставлено по N символов «*» (звездочка).
        Console.Write("Enter number N: ");
        int n = int.Parse(Console.ReadLine()!);
        Console.Write("Enter string: ");
        string text = Console.ReadLine()!;
        Console.Write(text[0]);
        for (int i = 1; i < text.Length; i++)
        {
            Console.Write(new string('*', n) + text[i]);
        }

    }

    static void String13()
    {
        //String13.Дана строка. Подсчитать количество содержащихся в ней цифр
        Console.Write("Enter string: ");
        string text = Console.ReadLine()!;
        int numberCount = 0;
        foreach (var symbol in text)
        {
            if (char.IsDigit(symbol))
                numberCount++;
        }
        Console.WriteLine(numberCount);
    }

    static void String14()
    {
        //String14.Дана строка. Подсчитать количество содержащихся в ней прописных латинских букв.
        Console.Write("Enter any text: ");
        string text = Console.ReadLine()!;
        int count = text.Count(c => char.IsUpper(c) && c >= 'a' && c <= 'z');
        Console.WriteLine(count);
    }

    static void String15()
    {
        //String15.Дана строка. Подсчитать общее количество содержащихся в ней строчных латинских и русских букв.
        Console.Write("Enter any text: ");
        string text = Console.ReadLine()!;
        int count = text.Count(c => char.IsLower(c));
        Console.WriteLine(count);
    }

    static void String16()
    {
        //String16.Дана строка. Преобразовать в ней все прописные латинские буквы в строчные
        Console.Write("Enter any text: ");
        string text = Console.ReadLine()!;
        string result = new string(text.Select(c => (c >= 'A' && c <= 'Z') ? char.ToLower(c) : c).ToArray());
        Console.WriteLine(result);
    }

    static void String17()
    {
        //String17.Дана строка. Преобразовать в ней все строчные буквы(как латинские, так и русские) в прописные.
        Console.Write("Enter any text: ");
        string text = Console.ReadLine()!;
        string result = new string(text.Select(c => char.IsLower(c) ? char.ToUpper(c) : c).ToArray());
        Console.WriteLine(result);
    }

    static void String18()
    {
        //String18.Дана строка. Преобразовать в ней все строчные буквы(как латинские, так и русские) в прописные, а прописные — в строчные.
        Console.Write("Enter any text: ");
        string text = Console.ReadLine()!;
        string result = new string(text.Select(c => char.IsLower(c) ? char.ToUpper(c) : char.IsUpper(c) ? char.ToLower(c) : c).ToArray());
        Console.WriteLine(result);
    }

    static void String19()
    {
        //String19.Дана строка. 
        //Если она представляет собой запись целого числа, то вывести 1, если вещественного (с дробной частью) — вывести 2;
        //если строку нельзя преобразовать в число, то вывести 0.
        //Считать, что дробная часть вещественного числа отделяется от его целой части десятичной точкой «.».
        Console.Write("Enter any number: ");
        string number = Console.ReadLine()!;
        int dotCount = 0;
        bool isNumber = true;
        foreach (char c in number)
        {
            if (c == '.')
                dotCount++;
            else if (char.IsDigit(c) == true)
                continue;
            else
            {
                isNumber = false;
                break;
            }
        }
        if (isNumber == false || dotCount > 1)
        {
            Console.WriteLine(0);
        }
        else if (dotCount == 0)
        {
            Console.WriteLine(1);
        }
        else
        {
            Console.WriteLine(2);
        }
    }

    static void String20()
    {
        //String20.Дано целое положительное число. Вывести символы, изображающие цифры этого числа(в порядке слева направо).
        Console.Write("Enter any number: ");
        string number = Console.ReadLine()!;
        for (int i = 0; i < number.Length; i++)
        {
            Console.Write($"{number[i]} ");
        }
    }

    static void String21()
    {
        //String21.Дано целое положительное число. Вывести символы, изображающие цифры этого числа(в порядке справа налево).
        Console.Write("Enter any number: ");
        int number = int.Parse(Console.ReadLine());
        string numberText = number.ToString();
        for (int i = numberText.Length - 1; i >= 0; i--)
        {
            Console.Write($"{numberText[i]} ");
        }
    }

    static void String22()
    {
        //String22.Дана строка, изображающая целое положительное число. Вывести сумму цифр этого числа.
        Console.Write("Enter any number: ");
        string number = Console.ReadLine()!;
        int sum = 0;
        foreach (char c in number)
        {
            sum += (int)char.GetNumericValue(c);
        }
        Console.WriteLine(sum);
    }

    static void String23()
    {
        //tring23.Дана строка, изображающая арифметическое выражение вида «< цифра >±< цифра >±. . .±< цифра >», 
        //где на месте знака операции «±» находится символ «+» или «−» (например, «4 + 7−2−8»).
        //Вывести значение данного выражения(целое число)
        Console.Write("Enter an equasion: ");
        string equasion = Console.ReadLine()!;
        int result = 0;
        int sign = 1;
        foreach (char c in equasion)
        {
            if (c == ' ')
                continue;
            else if (c == '+')
                sign = 1;
            else if (c == '-')
                sign = -1;
            else if (char.IsDigit(c))
                result += sign * (int)char.GetNumericValue(c);
        }
        Console.WriteLine(result);
    }

    static void String24()
    {
        //String24.Дана строка, изображающая двоичную запись целого положительного числа.
        //Вывести строку, изображающую десятичную запись этого же числа.
        Console.Write("Enter a binary number: ");
        string binaryNumber = Console.ReadLine()!;
        double result = 0;
        for (int i = 0; i < binaryNumber.Length; i++)
        {
            result += (double)char.GetNumericValue(binaryNumber[i]) * Math.Pow(2, binaryNumber.Length - i - 1);
        }
        Console.WriteLine(result);
    }

    static void Strin25()
    {
        //String25.Дана строка, изображающая десятичную запись целого положительного числа.
        //Вывести строку, изображающую двоичную запись этого же числа
        Console.Write("Enter a number: ");
        string decimalNumber = Console.ReadLine()!;
        int number = int.Parse(decimalNumber);
        string binaryNumber = Convert.ToString(number, 2);
        Console.WriteLine(binaryNumber);
    }

    static void String26()
    {
        //String26.Дано целое число N(> 0) и строка S.
        //Преобразовать строку S в строку длины N следующим образом: 
        //если длина строки S больше N, то отбросить первые символы, если длина строки S меньше N, то в ее начало добавить символы «.» (точка)
        Console.Write("Enter number N: ");
        int n = int.Parse(Console.ReadLine()!);
        Console.Write("Enter string S: ");
        string s = Console.ReadLine()!;
        string newS;
        if (s.Length > n)
            newS = s.Substring(s.Length - n);
        else if (s.Length < n)
            newS = new string('.', n - s.Length) + s;
        else
            newS = s;
        Console.WriteLine(newS);
    }

    static void String27()
    {
        //String27.Даны целые положительные числа N1 и N2 и строки S1 и S2. Получить из этих строк новую строку, содержащую первые N1 символов
        //строки S1 и последние N2 символов строки S2(в указанном порядке).   
        Console.Write("Enter number N1: ");
        int n1 = int.Parse(Console.ReadLine()!);

        Console.Write("Enter number N2: ");
        int n2 = int.Parse(Console.ReadLine()!);

        Console.Write("Enter string S1: ");
        string s1 = Console.ReadLine()!;

        Console.Write("Enter string S2: ");
        string s2 = Console.ReadLine()!;

        n1 = Math.Min(n1, s1.Length);
        n2 = Math.Min(n2, s2.Length);

        string newString = s1.Substring(0, n1) + s2.Substring(s2.Length - n2);

        Console.WriteLine(newString);
    }

    static void String28()
    {
        //String28.Дан символ C и строка S. Удвоить каждое вхождение символа C в строку S.
        Console.Write("Enter number symbol: ");
        char symbol = char.Parse(Console.ReadLine()!);
        Console.Write("Enter string: ");
        string originalString = Console.ReadLine()!;
        for (int i = 0; i < originalString.Length; i++)
        {
            if (originalString[i] == symbol)
            {

            }
        }
    }

    static void Main()
    {
        String27();
    }
}