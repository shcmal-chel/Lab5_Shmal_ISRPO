//void Game()
//{
//    string myGame = "GTA 5";
//    Console.WriteLine(myGame);
//}
//Game();

//Console.Write("Введите свое имя: ");
//string? name = Console.ReadLine();
//Console.Write("введите ваш язык (русский, немецкий, английский): ");
//string language = Console.ReadLine()!.ToLower();
//void SayHelloRu() => Console.WriteLine($"Привет {name}!");
//void SayHelloEn() => Console.WriteLine($"Hello {name}!");
//void SayHelloDe() => Console.WriteLine($"Guten Tag {name}!");
//switch (language)
//{
//    case "английский": SayHelloEn(); break;
//    case "русский": SayHelloRu(); break;
//    case "немецкий": SayHelloDe(); break;
//    default: Console.WriteLine("Язык не найден!");
//        break;
//}

//void Print(string message)
//{
//    Console.WriteLine(message);
//}
//Print(message: "Привет");
//Console.WriteLine("Как тебя зовут?");
//Console.Write("Введите свое имя: ");
//string? name = Console.ReadLine();
//Print(message: $"Твое имя : {name}");

//void Sum(int x, int y) {
//    int result = x + y;
//    Console.WriteLine($"{x}+{y} = {result}");
//}
//Console.Write("Введите переменную x: ");
//int x = int.Parse(Console.ReadLine());
//Console.Write("Введите переменную y: ");
//int y = int.Parse(Console.ReadLine());
//Sum(x, y);

//void Name(string name, int age)
//{
//    Console.WriteLine($"Name: {name}, Age: {age}");
//}
//Console.Write("Введите свое имя: ");
//string name = Console.ReadLine();
//Console.Write("Введите свой возраст: ");
//int age = int.Parse(Console.ReadLine());
//Name(name,age);

//void Person(string name, int age = 18, string vuz = "ВФ ВолГУ") =>
//    Console.WriteLine($"Имя: {name}\nВозраст: {age}\nВуз: {vuz}");
//Person(name: "Иван");
//Person(name: "Олег", age:30);
//Person(name: "Саня", age: 20, vuz: "МГУ");

//string GetMessage()
//{
//    return "Hello";
//}
//Console.WriteLine(GetMessage());

//int Sum(int a, int b)
//{
//    return a + b;
//}
//Sum(10, 20);
//Console.WriteLine(Sum(10, 20));

//int number = int.Parse(Console.ReadLine());
//void CheckValue(int number)
//{
//    if (number < 0)
//    {
//        Console.WriteLine("Отрицательное число");
//        return;
//    }
//    Console.WriteLine("Положительное число");
//}
//CheckValue(number);

//string GetMessage()
//{
//    return "Hello";
//}
//void PrintMessage(string message)
//{
//    Console.WriteLine(message);
//}
//PrintMessage(GetMessage());

//string GetMessage() => "hello";
//int Sum(int x, int y) => x + y;

//string GetHello()
//{
//    return "Hello";
//    Console.WriteLine("After return");
//}
//void PrintPerson(string name, int age)
//{
//    if (age>120 || age < 1)
//    {
//        Console.WriteLine("Недопустимый возраст");
//        return;
//    }
//    Console.WriteLine($"Имя: {name}  Возраст: {age}");
//}
//PrintPerson(name: "Геральт", age: 64);
//PrintPerson(name: "Кенуэй", age: 1234);

//Random random = new Random();
//int number = random.Next(0, 100);
//Console.WriteLine($"Случайное число: {number}");
//double randomDouble = random.NextDouble();
//Console.WriteLine($"случайное число: {randomDouble}");

//void ShowWelcomeMessage() => Console.WriteLine("Добро пожаловать в консольный прогноз погоды!");
//void ShowGoodbyeMessage() => Console.WriteLine("Спасибо за использование нашего прогноза! Хорошего дня!");
//string GetWeather()
//{
//    string[] weathers = ["Солнечно", "Облачно", "Дождь", "Снег", "Гроза"];
//    Random random = new Random();
//    int index = random.Next(weathers.Length);
//    return weathers[index];
//}
//ShowWelcomeMessage();
//string currentWeather = GetWeather();
//Console.WriteLine($"Погода на сегодня: {currentWeather}");
//ShowGoodbyeMessage();

//int Factorial(int n)
//{
//    if (n == 1) return 1;
//    return n * Factorial(n - 1);
//}
//int factorial = Factorial(n:4);
//int factorial2 = Factorial(n:5);
//int factorial3 = Factorial(n:6);
//Console.WriteLine($"Факториал числа 4 = {factorial}");
//Console.WriteLine($"Факториал числа 5 = {factorial2}");
//Console.WriteLine($"Факториал числа 6 = {factorial3}");

//void Compare(int[] numbers1, int[] numbers2)
//{
//    int numbers1Sum = Sum(numbers1);
//    int numbers2Sum = Sum(numbers2);
//    if (numbers1Sum > numbers2Sum)
//        Console.WriteLine("Сумма чисел из массива numbers1 больше");
//    else if (numbers1Sum < numbers2Sum)
//        Console.WriteLine("Сумма чисел из массива numbers2 больше");
//    else 
//        Console.WriteLine("Суммы чисел обоих массивов равны");
//    return;

//    int Sum(int[] numbers)
//    {
//        int result = 0;
//        foreach(int number in numbers)
//            result += number;
//        return result;
//    }
//}

//int[] numbers1 = [-3, -2, -1, 0, 1, 2, 3];
//int[] numbers2 = [3, -4, 5 - 6, 7];
//Console.WriteLine(Sum(numbers1));
//Console.WriteLine(Sum(numbers2));
//int Sum(int[] numbers)
//{
//    int limit = 0;
//    int result = 0;
//    foreach (int number in numbers)
//    {
//        if (IsPassed(number,limit)) result += number;
//    }    
//    return result;
//    static bool IsPassed(int number, int lim)
//    {
//        return number > lim;
//    }
//}

//Задание 1

//1 - Ничего
//2 - void ShowWelcomeMessage()
//3 - Метод вызовет ошибку компиляции
//4 - void PrintNumber(int number)
//5 - PrintMessage('Hello, World!')


//Задание 2

//void GreetUser(string message)
//{
//    Console.WriteLine(message);
//}
//Console.WriteLine("Как тебя зовут?");
//string? name = Console.ReadLine();
//GreetUser(message: $"Привет, {name}! Добро пожаловать в программу!");

//Задание 3

//void AddNumbers(int x, int y)
//{
//    int result = x + y;
//    Console.WriteLine($"{x} + {y} = {result}");
//}
//Console.Write("Введите первое число: ");
//int x = int.Parse( Console.ReadLine() );
//Console.Write("Введите второе число: ");
//int y = int.Parse(Console.ReadLine());
//AddNumbers(x, y);

//Задание 4

//void IsEven(int number)
//{
//    if (number % 2 != 0)
//    {
//        Console.WriteLine("false");
//    }
//    else
//    {
//        Console.WriteLine("true");
//    }
//}
//Console.Write("Введите число: ");
//int numbers = int.Parse(Console.ReadLine());
//IsEven(numbers);

//Задание 5

//void FindMax(int[] numbers)
//{
//    int max = 0;
//    for (int i = 1; i < numbers.Length; i++)
//    {
//        if (numbers[i] > max) 
//        {
//            max = numbers[i];
//        }
//    }
//    Console.WriteLine("Максимальное число {0}", max);
//}
//int[] numbers = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
//FindMax(numbers);

//Задание 6

//void ConvertCelsiusToFahrenheit(double temp)
//{
//    Console.WriteLine($"Градусы Цельсия в Фаренгейтах: {temp*(9/5)+32}");
//}
//Console.Write("Введите температуру в градусах Цельсия: ");
//double temp = Double.Parse(Console.ReadLine());
//ConvertCelsiusToFahrenheit(temp);

//Задание 7

//void CountVowels(string word)
//{
//    int k = 0;
//    foreach (char c in word)
//    {
//        switch (char.ToUpper(c))
//        {
//            case 'A':
//            case 'E':
//            case 'I':
//            case 'O':
//            case 'U':
//                k++;
//                break;
//        }
//    }
//    Console.WriteLine("Кол-во заглавных букв: {0}", k);
//}
//Console.Write("Введите текст: ");
//string word = Console.ReadLine();
//CountVowels(word);

//Задание 8

//void GeneratePassword(int length)
//{
//    string chars = "qwertyuiopasdfghjklzxcvbnmQWERTYUIOPASDFGHJKLZXCVBNM0123456789";
//    Random random = new Random();
//    string password = "";
//    for (int i = 0; i < length; i++)
//    {
//        password += chars[random.Next(chars.Length)];
//    }
//    Console.WriteLine("Создан пароль: {0}", password);
//}
//Console.Write("Введите длину пароля: ");
//int length = int.Parse(Console.ReadLine());
//GeneratePassword(length);

//Задание 9

//void IsPalindrome(string palindrome)
//{
//    for (int i = 0; i < palindrome.Length; i++)
//    {
//        if (palindrome[i]!= palindrome[palindrome.Length - 1 - i])
//        {
//            Console.WriteLine("Введенное слово не является палиндромом");
//            return;
//        }
//        else
//        {
//            Console.WriteLine("Введенное слово является палиндромом");
//            return;
//        }
//    }
//}
//Console.Write("Введите слово: ");
//string palindrome = Console.ReadLine();
//IsPalindrome(palindrome);

//Задание 10

//void ReverseArray(int[] numbers)
//{
//    for (int i = 0; i < numbers.Length/2; i++)
//    {
//        int temp = numbers[i];
//        numbers[i]=numbers[numbers.Length - 1 -i];
//        numbers[numbers.Length - 1 -i] = temp;
//    }
//    Console.WriteLine(string.Join(" ", numbers));
//}
//int[] numbers = [1, 2, 3, 4, 5, 6, 7, 8, 9, 0];
//ReverseArray(numbers);

//Задание 11

//void Plus(int x, int y)
//{
//    int result = x + y;
//    Console.WriteLine($"{x} + {y} = {result}");
//}
//void Minus(int x, int y)
//{
//    int result = x - y;
//    Console.WriteLine($"{x} - {y} = {result}");
//}
//void Multiplication(int x, int y)
//{
//    int result = x * y;
//    Console.WriteLine($"{x} * {y} = {result}");
//}
//void Division(int x, int y)
//{
//    int result = x / y;
//    Console.WriteLine($"{x} / {y} = {result}");
//}
//Console.Write("Введите первое число: ");
//int x = int.Parse( Console.ReadLine() );
//Console.Write("Введите второе число: ");
//int y = int.Parse(Console.ReadLine());
//Plus(x, y);
//Minus(x, y);
//Multiplication(x, y);
//Division(x, y);

//Задание 12

//static bool IsPrime(int number)
//{
//    if (number < 2) return false;
//    if (number == 2) return true;
//    if (number % 2 == 0 || number % 3 == 0) return false;

//    for (int i = 5; i * i <= number; i += 6)
//    {
//        if (number % i == 0 || number % (i + 2) == 0)
//        {
//            Console.WriteLine("Число является простым");
//            return false;
//        }
//        else
//        {
//            Console.WriteLine("Число не простое");
//            return true;
//        }
//    }
//    return true;
//}

//    static void PrintPrimesUpTo(int n)
//    {
//        if (n < 2)
//        {
//            Console.WriteLine("Нет простых чисел до " + n);
//            return;
//        }
//        Console.WriteLine($"Простые числа до {n}:");
//        for (int i = 2; i <= n; i++)
//        {
//            if (IsPrime(i))
//            {
//                Console.Write(i + " ");
//            }
//        }
//        Console.WriteLine();
//    }


//Console.Write("Введите число: ");
//int n = int.Parse(Console.ReadLine());
//IsPrime(n);
//PrintPrimesUpTo(n);
