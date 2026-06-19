// Task 1
using System.Runtime.CompilerServices;

Console.WriteLine();
Console.WriteLine("Task 1");
var numbers = new List<int> {1,2,3,4,5};
int sum = 0;
foreach(var s in numbers)
{
    sum += s;
}
Console.WriteLine("The sum of all the elements in the list is: "+ sum);




Console.WriteLine();




// Task 2
Console.WriteLine("Task 2");
var words = new List<string> {"Hello", "World", "!"};
string concat = "";
foreach(var word in words)
{
    concat += word+" ";
}
Console.WriteLine("The concatenated string is: "+ concat);




Console.WriteLine();




// Task 3
Console.WriteLine("Task 3");
List<DateTime> dates = new List<DateTime>
{
    new DateTime(2020, 10, 1),
    new DateTime(2022, 8, 15),
    new DateTime(2021, 4, 28)
};
dates.Sort ();
Console.WriteLine("The sorted dates are: ");
foreach(var date in dates)
{
    Console.WriteLine(date.ToShortDateString());
}




Console.WriteLine();




// Task 4
Console.WriteLine("Task 4");
List<double> nums = new List<double>{3.5, 2.7, 6.9, 1.2};
double summa = 0;
foreach(var item in nums)
{
    summa += item;
}
double average = summa / nums.Count;
Console.WriteLine("The average value of all the elements in the list is: "+ average);




Console.WriteLine();




// Task 5
Console.WriteLine("Task 5");
List<int> numberss = new List<int> {1, 2, 3, 4, 5, 6, 7, 8, 9};
List<int> evenNumbers = numberss.FindAll(x=>x%2==0);
Console.WriteLine("The filtered numbers are: ");
foreach(var num in evenNumbers)
{
    Console.Write(num+" ");
}




Console.WriteLine();
Console.WriteLine();






// Task 6
Console.WriteLine("Task 6");
List<bool> values = new List<bool>
{
    true,
    true,
    true
};
bool allTrue = values.All(x=>x==true);
Console.WriteLine(allTrue);




Console.WriteLine();




// Task 7
Console.WriteLine("Task 7");
List<string> items = new List<string>
{
    "apple", "banana", "cherry"
};
items.Clear();
Console.WriteLine("List after removal:");
foreach(var i in items)
{
    Console.Write(i);
}




Console.WriteLine();
Console.WriteLine();




// Task 8
Console.WriteLine("Task 8");
List<string> itemss = new List<string>
{
    "apple", "banana", "cherry"
};
bool found = itemss.Contains("banana");
Console.WriteLine("Is the element found? "+found);




Console.WriteLine();




// Task 9
Console.WriteLine("Task 9");
List<int> numss = new List<int>();
numss.Add(1);
numss.Add(2);
numss.Add(3);
numss.Add(4);
numss.Add(5);
Console.WriteLine("All numbers in the list:");
foreach(var n in numss)
{
    Console.Write(n+" ");
}




Console.WriteLine();
Console.WriteLine();




// Task 10
Console.WriteLine("Task 10");
List<int> numbersss = new List<int>();
Random rnd = new Random();
for(int i = 1; i <=5; i++)
{
    numbersss.Add(rnd.Next(1, 100));
}
foreach(var random in numbersss)
{
    Console.Write(random+" ");
}
