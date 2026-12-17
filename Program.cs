using System.Collections.Generic;

HashSet<string> excludedWords = new HashSet<string> { "и", "в", "на" };

Console.Write("Введите слово для добавления в исключения: ");
string addException = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
Console.WriteLine(excludedWords.Add(addException)
    ? "Исключение добавлено"
    : "Такое исключение уже есть");

Console.Write("Введите слово для удаления из исключений: ");
string removeException = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
Console.WriteLine(excludedWords.Remove(removeException)
    ? "Исключение удалено"
    : "Такого исключения нет");

Console.WriteLine($"Количество исключений: {excludedWords.Count}");

Console.Write("\nВведите текст: ");
string text = Console.ReadLine() ?? "";

string[] words = text.ToLowerInvariant()
    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

Dictionary<string, int> frequencies = new Dictionary<string, int>();

foreach (string word in words)
{
    if (!excludedWords.Contains(word))
    {
        AddWord(frequencies, word);
    }
}

int totalWords = words.Length;
int countedWords = SumFrequencies(frequencies);
int skippedWords = totalWords - countedWords;

Console.WriteLine("\n>>> Анализ слов <<<\n");
Console.WriteLine($"Исходная строка: [{text}]");
Console.WriteLine($"Всего слов: {totalWords}");
Console.WriteLine($"Пропущено слов: {skippedWords}");
Console.WriteLine($"Учтено слов: {countedWords}");
Console.WriteLine($"Разных учтённых слов: {frequencies.Count}");

Console.WriteLine("\nЧастоты слов:");
PrintFrequencies(frequencies);

Console.Write("\nВведите слово для поиска: ");
string searchWord = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

if (frequencies.TryGetValue(searchWord, out int count))
{
    Console.WriteLine($"Количество вхождений: {count}");
}
else
{
    Console.WriteLine("Слово не найдено");
}

Console.Write("\nВведите минимальную частоту (limit): ");
int limit = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"Количество слов с частотой >= {limit}: {CountFrequentWords(frequencies, limit)}");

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

int CountFrequentWords(Dictionary<string, int> frequencies, int limit)
{
    int resultCount = 0;

    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        if (entry.Value >= limit)
        {
            resultCount++;
        }
    }

    return resultCount;
}
