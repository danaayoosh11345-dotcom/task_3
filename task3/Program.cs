using task3.Classes;

Console.WriteLine("Enter your word");
string input=Console.ReadLine();

Task_3 task = new Task_3();
Dictionary<char, int> result = task .CalculateRepeatedChar(input);



foreach (var item in result)
{
    Console.WriteLine($"{item.Key}   :   {item.Value}");
}



