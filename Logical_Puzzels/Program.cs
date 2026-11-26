

using Logical_Puzzels;

Console.WriteLine("Enter your input string: - ");
string? input = Console.ReadLine();
Console.WriteLine();

if (!string.IsNullOrWhiteSpace(input))
{
    //LogicalMethods.ReverseString(input);
    LogicalMethods.ReverseStringTP(input);
}
Console.ReadLine();
