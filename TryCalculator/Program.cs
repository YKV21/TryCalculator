using System.Text.RegularExpressions;
try
{
    string one, two;
    float onef = 0, twof = 0, result = 0;
    Console.WriteLine("Введите число 1");
    one = Console.ReadLine();
    Console.WriteLine("Че будем делать");
    string zznnak = Console.ReadLine();
    string[] chars = new string[] { "+", "-", "*", "/" };
    int searchrResult = Array.IndexOf(chars, zznnak);
    if (searchrResult == -1)
    {
        throw new Exception("Кривое действие");
    }

    Console.WriteLine("Второе число");
    two = Console.ReadLine();
    Regex regex = new Regex(@"^\d{0,15}[.,]\d{0,15}");
    var match1 = regex.Match(one);
    var match2 = regex.Match(two);
    if (match1.Success && match2.Success)
    {
        onef = Convert.ToSingle(one.Replace('.', ','));
        twof = Convert.ToSingle(two.Replace('.', ','));
    }
    else
    {
        throw new Exception("Кривые числа");
    }

    switch (Convert.ToChar(zznnak))  //цикл зависит от того чем будет знак
    {
        case '+': // в случае если знак плюс, далее подобно
            result = onef + twof;
            Console.WriteLine(result);
            break;
        case '-':
            result = onef - twof;
            Console.WriteLine(result);
            break;
        case '*':
            result = onef * twof;
            Console.WriteLine(result);
            break;
        case '/':
            result = onef / twof;
            Console.WriteLine(result);
            break;
    }

}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}





