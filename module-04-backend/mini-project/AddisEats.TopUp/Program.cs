const int TopUpCount = 5;
const decimal MaxTopUpAmount = 5000m;
const decimal HighValueThreshold = 1000m;
const decimal HighValueFlatBonus = 20m;

var topUps = new List<TopUpRecord>(TopUpCount);

Console.WriteLine("=== Addis Eats — TeleBirr Top-Up Calculator ===");

for (int i = 1; i <= TopUpCount; i++)
{
    Console.WriteLine($"\n--- Top-Up {i} of {TopUpCount} ---");

    string customerName = ReadNonEmptyText("Customer name: ", $"Customer {i}");
    string network = ReadNonEmptyText("Network (Ethio Telecom / Safaricom): ", "Unknown");
    decimal amount = ReadValidAmount();

    decimal bonusRate = network.Trim().ToLowerInvariant() switch
    {
        "ethio telecom" => 0.05m,
        "safaricom" => 0.03m,
        _ => 0m
    };

    decimal percentageBonus = amount * bonusRate;
    decimal flatBonus = amount >= HighValueThreshold ? HighValueFlatBonus : 0m;
    decimal totalBonus = percentageBonus + flatBonus;
    decimal totalCredit = amount + totalBonus;

    topUps.Add(new TopUpRecord(customerName, network, amount, totalBonus, totalCredit));
}

PrintSummary(topUps);

static string ReadNonEmptyText(string prompt, string fallback)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (input is null)
        {
            return fallback;
        }

        string trimmed = input.Trim();
        if (trimmed.Length > 0)
        {
            return trimmed;
        }

        Console.WriteLine("Input cannot be empty. Please try again.");
    }
}

static decimal ReadValidAmount()
{
    while (true)
    {
        Console.Write($"Amount in ETB (1 - {MaxTopUpAmount:N0}): ");
        string? raw = Console.ReadLine();

        if (raw is null)
        {
            Console.WriteLine("No input detected; defaulting to 100.00 ETB.");
            return 100m;
        }

        if (!decimal.TryParse(raw.Trim(), out decimal amount))
        {
            Console.WriteLine("Rejected: please enter a valid numeric ETB amount.");
            continue;
        }

        if (amount <= 0m)
        {
            Console.WriteLine("Rejected: amount must be greater than 0 ETB.");
            continue;
        }

        if (amount > MaxTopUpAmount)
        {
            Console.WriteLine($"Rejected: amount cannot exceed {MaxTopUpAmount:N2} ETB.");
            continue;
        }

        return amount;
    }
}

static void PrintSummary(List<TopUpRecord> entries)
{
    Console.WriteLine("\n===========================================================================");
    Console.WriteLine($"{"Customer",-18} {"Network",-16} {"Amount",12} {"Bonus",12} {"Total Credit",14}");
    Console.WriteLine("---------------------------------------------------------------------------");

    decimal grandAmount = 0m;
    decimal grandBonus = 0m;
    decimal grandTotal = 0m;

    foreach (TopUpRecord entry in entries)
    {
        grandAmount += entry.Amount;
        grandBonus += entry.Bonus;
        grandTotal += entry.TotalCredit;

        Console.WriteLine(
            $"{entry.CustomerName,-18} {entry.Network,-16} {entry.Amount,12:N2} {entry.Bonus,12:N2} {entry.TotalCredit,14:N2}");
    }

    Console.WriteLine("---------------------------------------------------------------------------");
    Console.WriteLine($"{"GRAND TOTAL",-35} {grandAmount,12:N2} {grandBonus,12:N2} {grandTotal,14:N2}");
    Console.WriteLine("===========================================================================");
}

record TopUpRecord(string CustomerName, string Network, decimal Amount, decimal Bonus, decimal TotalCredit);
