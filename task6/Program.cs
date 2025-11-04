List<string> fruits = new List<string> { "Mango", "Orange", "Banana" };

fruits.Add("Kiwi");

fruits.Remove("Banana");

Console.WriteLine("List of favorite fruits:");
foreach (string fruit in fruits)
{
    Console.WriteLine($"- {fruit}");
}

Dictionary<int, string> fruitDictionary = new Dictionary<int, string>
{
    { 1, "Mango" },
    { 2, "Orange" },
    { 3, "Banana" }
};

fruitDictionary.Add(4, "Kiwi");

Console.WriteLine("\nFruit Dictionary (ID -> Name):");
foreach (KeyValuePair<int, string> entry in fruitDictionary)
{
    Console.WriteLine($"ID: {entry.Key}, Name: {entry.Value}");
}