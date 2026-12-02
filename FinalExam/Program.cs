using System.ComponentModel.Design.Serialization;
using System.Globalization;

Question1();
Question2();
Question3();
Question4();
Question5();
Question6();
Question7();
Question8();
Question9();
Question10();
Question11();
Question12();
Question13();
Question14();
Question15();


static void Question1()
{

    System.Console.WriteLine("Welcome to CSCI 1250!");
    System.Console.WriteLine("My motto is \"Practice makes progress.\"");
    System.Console.WriteLine("Time to write some code.");
    System.Console.WriteLine();
}

static void Question2()
{
    string itemName = "Notebook";
    int quantity = 3;
    double price = 2.49;
    bool inStock = true;
  
  System.Console.WriteLine("Item: " + itemName);
  System.Console.WriteLine("Quantity: " + quantity);
  System.Console.WriteLine("Price: " + price);
  System.Console.WriteLine("In stock: " + inStock);
  System.Console.WriteLine();

}

static void Question3()
{
    System.Console.Write("What is your name? ");
    string name = System.Console.ReadLine();

    System.Console.Write("How old are you? ");
    int age = int.Parse(System.Console.ReadLine());

    System.Console.WriteLine("Hello, " + name + "! Next year you will be " + (age + 1) + ".");
    System.Console.WriteLine();
}

static void Question4()
{
    System.Console.Write("First whole number: ");
    int first = int.Parse(System.Console.ReadLine());

    System.Console.Write("Second whole number: ");
    int second = int.Parse(System.Console.ReadLine());

    System.Console.WriteLine(first + " + " + second + " = " + (first + second));
    System.Console.WriteLine(first + " - " + second + " = " + (first - second));
    System.Console.WriteLine(first + " * " + second + " = " + (first * second));
    System.Console.WriteLine(first + " / " + second + " = " + (first / second));
    System.Console.WriteLine(first + " % " + second + " = " + (first % second));
    System.Console.WriteLine();
}

static void Question5()
{
    System.Console.Write("Radius of the circle: ");
    double radius = double.Parse(System.Console.ReadLine());

    double area = Math.PI * Math.Pow(radius, 2);
    area = Math.Round(area, 2);

    System.Console.WriteLine("Area: " + area.ToString("F2"));
    System.Console.WriteLine();
}

static void Question6()
{
    System.Console.Write("Enter your score: ");
    int score = int.Parse(System.Console.ReadLine());

    if (score>=90)
    {
        System.Console.WriteLine("Your grade is A.");
    }
    else if (score>=80)
    {
        System.Console.WriteLine("Your grade is B.");
    }
    else if (score>=70)
    {
        System.Console.WriteLine("Your grade is C.");
    }
    else if (score>=60)
    {
        System.Console.WriteLine("Your grade is D.");
    }
    else
    {
        System.Console.WriteLine("Your grade is F.");
    }

    System.Console.WriteLine();
}

static void Question7()
{
    System.Console.Write("Enter your age: ");
    int age = int.Parse(System.Console.ReadLine());

    if (age>=13&&age<=19)
    {
        System.Console.WriteLine("You are a teenager.");
    }
    else
    {
        System.Console.WriteLine("You are not a teenager.");
    }

    if (age<12||age>=65)
    {
        System.Console.WriteLine("You get the discount ticket price.");
    }
    else
    {
        System.Console.WriteLine("You pay the regular ticket price.");
    }

    System.Console.WriteLine();
}

static void Question8()
{
    System.Console.Write("Enter the magic word: ");
    string word = System.Console.ReadLine();

    int attempts = 1;

    while (word !="please")
    {
        System.Console.Write("Try again: ");
        word = System.Console.ReadLine();
        attempts++;
    }

    System.Console.WriteLine("Correct! it took you " + attempts + " attempts.");

    System.Console.WriteLine();
}

static void Question9()

{
    System.Console.Write("Enter a positive whole number: ");
    int number = int.Parse(System.Console.ReadLine());

    int sum = 0;

    for(int i = 1; i <= number;i++)
    {
        sum = sum + i;
    }

    System.Console.WriteLine("The sum of the numbers from 1 to " +  number  + " is " +  sum  + ".");

    System.Console.WriteLine();
}

static void Question10()
{
    string again;

    do
    {
        System.Console.Write("Enter a number: ");
        double number = double.Parse(System.Console.ReadLine());

        System.Console.WriteLine(number + " doubled is " + (number * 2) + ".");

        System.Console.Write("Go again? (y/n): ");
        again = System.Console.ReadLine();
    }
    while (again == "y");

    System.Console.WriteLine("Goodbye!");

    System.Console.WriteLine();
}

static void Question11()
{
    System.Console.Write("How many rows? ");
    int rows = int.Parse(System.Console.ReadLine());

    for (int i = 1; i <= rows; i++)
    {
        for (int j = 1; j <= i; j++)
        {
        System.Console.Write("*");
        }

    System.Console.WriteLine();
   }

   System.Console.WriteLine();
}

static void Question12()
{
    System.Console.Write("Temperature in Celsius: ");
    double celsius = double.Parse(System.Console.ReadLine());

    double fahrenheit = CelsiusToFahrenheit(celsius);

    System.Console.WriteLine(celsius + " Celsius is " + fahrenheit.ToString("F1") + " Fahrenheit.");
}

static double CelsiusToFahrenheit(double celsius)
{
    return celsius * 9 / 5 + 32;
}

static void Question13()
{
    int[] numbers = new int[5];

    for (int i = 0; i < numbers.Length; i++)
    {
        System.Console.Write("Enter number " + (i + 1) + ": ");
        numbers[i] = int.Parse(System.Console.ReadLine());
    }

    System.Console.WriteLine("In reverse order:");

    for (int i = numbers.Length - 1; i >= 0; i--)
    {
        System.Console.WriteLine(numbers[i]);
    }

    System.Console.WriteLine();
}

static void Question14()
{
    System.Console.Write("Enter a word: ");
    string word = System.Console.ReadLine();

    System.Console.WriteLine("Length: " + word.Length);
    System.Console.WriteLine("Uppercase: " + word.ToUpper());
    System.Console.WriteLine("First letter: " + word[0]);
    System.Console.WriteLine("Last letter: " + word[word.Length - 1]);
    System.Console.WriteLine();
}

static void Question15()
{
    System.Console.Write("Favorite food 1: ");
    string food1 = System.Console.ReadLine();

    System.Console.Write("Favorite food 2: ");
    string food2 = System.Console.ReadLine();

    System.Console.Write("Favorite food 3: ");
    string food3 = System.Console.ReadLine();

    StreamWriter writer = new StreamWriter("foods.txt");

    writer.WriteLine(food1);
    writer.WriteLine(food2);
    writer.WriteLine(food3);

    writer.Close();

    System.Console.WriteLine("Saved to foods.txt. Here is what the file contains:");

    StreamReader reader = new StreamReader("foods.txt");

    System.Console.WriteLine(reader.ReadLine());
    System.Console.WriteLine(reader.ReadLine());
    System.Console.WriteLine(reader.ReadLine());

    reader.Close();
}