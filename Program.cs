List<string> itemName = new List<string>();
List<double> itemPrices = new List<double>();

while (true)
{
    Console.Write("Enter the item name or write done to stop: ");
    string name = Console.ReadLine()!;

    if (name.ToLower() == "done") break;

    Console.Write("Enter price: ");
    double price = int.Parse(Console.ReadLine()!);

    itemName.Add(name);
    itemPrices.Add(price);
}
DisplayCart(itemName, itemPrices);
static void DisplayCart(List<string> names, List<double> prices)
{
    double total = 0;
    double highest = prices[0];
    double lowest = prices[0];

    foreach (double price in prices)
    {
        total += price;

        if (price > highest)
        {
            highest = price;
        }
        if (price < lowest)
        {
            lowest = price;
        }
    }

    Console.WriteLine($"Total items = {names.Count}");
    Console.WriteLine($"Total cost = {total}");
    Console.WriteLine($"Most expensive item = {highest}");
    Console.WriteLine($"Cheapest item = {lowest}");

    if (total > 10000)
    {
        double discount = total * 0.05;
        double newTotal = total - discount;
        Console.WriteLine("New total after 5% discount applied = " + newTotal);
    }
}