/*int x;
int y;
int n;

Console.WriteLine("Enter x: ");
x = int.Parse(Console.ReadLine());
Console.WriteLine("Enter y: ");
y = int.Parse(Console.ReadLine());
Console.WriteLine("Enter n: ");
n = int.Parse(Console.ReadLine());*/

Console.WriteLine("Enter three numbers: ");
string[] input = Console.ReadLine().Split();

if (input.Length != 3)
{
    Console.WriteLine("Please enter exactly three numbers separated by spaces.");
    return;
}

int x = int.Parse(input[0]);
int y = int.Parse(input[1]);
int n = int.Parse(input[2]);
string message = "";

for (int i = 1; i < n + 1; i++)
{
    if ((i % x == 0) && (i % y == 0))
        message = "FizzBuzz";
    else if (i % x == 0)
        message = "Fizz";
    else if (i % y == 0)
        message = "Buzz";
    else
        message = i.ToString();

    Console.WriteLine(message);
}