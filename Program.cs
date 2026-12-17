using System.Collections.Generic;

Dictionary<string, int> testFrequencies = new Dictionary<string, int>();

AddWord(testFrequencies, "код");
AddWord(testFrequencies, "тест");
AddWord(testFrequencies, "код");

PrintFrequencies(testFrequencies);
Console.WriteLine($"Уникальных слов: {testFrequencies.Count}");
Console.WriteLine($"Всего вхождений: {SumFrequencies(testFrequencies)}");

void PrintFrequencies(Dictionary<string, int> frequencies)
{
    if (frequencies.Count == 0)
    {
        Console.WriteLine("Нет слов для анализа");
        return;
    }

    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        Console.WriteLine($"{entry.Key}: {entry.Value}");
    }
}

void AddWord(Dictionary<string, int> frequencies, string word)
{
    if (frequencies.TryGetValue(word, out int count))
    {
        frequencies[word] = count + 1;
    }
    else
    {
        frequencies.Add(word, 1);
    }
}

int SumFrequencies(Dictionary<string, int> frequencies)
{
    int sum = 0;

    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        sum += entry.Value;
    }

    return sum;
}

