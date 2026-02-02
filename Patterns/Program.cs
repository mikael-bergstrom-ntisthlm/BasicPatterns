Console.WriteLine("------- 1 -------");

string a = Patterns.YesOrNo();
Console.WriteLine(a);
Console.ReadLine();

Console.WriteLine("------- 2 -------");

int n = Patterns.Max100();
Console.WriteLine(n);
Console.ReadLine();

Console.WriteLine("------- 3 -------");

List<int> randomNumbers = Patterns.HundredRandomNumbers();
List<int> nums = [10, 55, 987];
Patterns.PrintList(nums);
Console.ReadLine();
Patterns.PrintList(randomNumbers);
Console.ReadLine();

Console.WriteLine("------- 5 -------");

List<int> nums2 = [2, 1, 5, 2, 6, 12];
int f1 = Patterns.FirstOverFive(nums2);
Console.WriteLine(f1);

List<int> empty = [];
int f2 = Patterns.FirstOverFive(empty);
Console.WriteLine(f2);

Console.ReadLine();

Console.WriteLine("------- 6 -------");

List<int> nums3 = [12, 8, 77, 15, 42, 67, 900, 13];
int s = Patterns.AddOverEighteen(nums3);
Console.WriteLine(s);
Console.ReadLine();