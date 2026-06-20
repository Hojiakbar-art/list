/* // Task 1
var fruits = new List<string>();
// Task 2
fruits.AddRange("apple", "banana", "orange");
// Task 3
System.Console.WriteLine(fruits.Count);
// Task 4
foreach(var fruit in fruits)
{
    System.Console.Write(fruit + " ");
}
// Task 5
fruits.Remove("banana");
// Task 7
fruits.Clear();
// Task 8
// Copies the first list 
var vegetables = new List<string>(fruits);
// Task 9
// Puts at first
fruits.Insert(0,"Grape");
// Task 10
// Removes the index of element 
// Task 11
System.Console.WriteLine(fruits.Count==0);
// Task 12
// Sorts by alphabets
fruits.Sort();
// Task 13
fruits.Reverse();
// Task 14
var food = new List<string> (vegetables);
// Task 15
fruits.IndexOf("apple");
// Task 16
foreach (var index in fruits)
{
    if(index%2 != 0)
    {
        Console
    }
} */

// Hometask
// Task 1
/* var numbers = new List<int>{1, 2, 3, 4, 5};
int sum=0;
foreach(var num in numbers)
{
    sum+=num;
}
System.Console.WriteLine($"The sum of all elements in the list is: {sum}"); */

// Task 2
/* using System.Diagnostics.Contracts;

var words = new List<string> {"Hello ", "World", "!"};
string Contact = "";
foreach (var word in words)
{
    Contact+=word;
}
System.Console.WriteLine($"The concatenated string is: {Contact}");
 */

//  Task 3

/* var dates = new List<DateTime>
{
    new DateTime(2020, 10, 1),
    new DateTime(2022, 8, 15),
    new DateTime(2021, 4, 28)
};
dates.Sort();
System.Console.WriteLine("The sorted dates are: ");
foreach(var data in dates)
{
    System.Console.WriteLine(data);
}
 */
//  Task 4
/* var numbers = new List<double>{3.5, 2.7, 6.9, 1.2};
double avarege=0;
int cnt=numbers.Count;
foreach(var av in numbers)
{
    avarege+=av;
}
System.Console.WriteLine($"The average value of all elements in the list is: {avarege/cnt}"); */

// Task 7
/* var fruits = new List<string>{"Apple", "Banana", "cherry"};
fruits.Remove(fruits[0]);
foreach(var fruit in fruits)
{
    System.Console.WriteLine(fruit);
} */

// Task 9
/* var fruits = new List <string>{"Apple", "Banana", "Grape"};
fruits.AddRange("Tomato");
foreach(var fruit in fruits)
{
    System.Console.WriteLine(fruit);
} */

// Task 10
/* var random = new List <int>();
random.AddRange(1, 2, 3, 4, 5);
foreach(var ran in random)
{
    System.Console.WriteLine(ran);
} */