using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

class TextProcessor
{
    private string text = "";

    // Nhập văn bản
    public void Input()
    {
        Console.WriteLine("Nhap van ban:");
        text = Console.ReadLine() ?? "";
    }

    // Chuẩn hóa văn bản
    public void Normalize()
    {
        // Xóa khoảng trắng thừa
        text = Regex.Replace(text, @"\s+", " ").Trim();

        // Chuyển chữ đầu mỗi câu thành hoa
        string[] sentences = Regex.Split(text, @"(?<=[.!?])\s+");
        for (int i = 0; i < sentences.Length; i++)
        {
            if (!string.IsNullOrWhiteSpace(sentences[i]))
            {
                sentences[i] = sentences[i].Trim();
                sentences[i] = char.ToUpper(sentences[i][0]) + sentences[i].Substring(1);
            }
        }
        text = string.Join(" ", sentences);
    }

    // Đếm số từ
    public int WordCount()
    {
        if (string.IsNullOrWhiteSpace(text)) return 0;
        return text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
    }

    // Đếm số từ khác nhau
    public int DistinctWordCount()
    {
        if (string.IsNullOrWhiteSpace(text)) return 0;
        return text.ToLower()
                   .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                   .Distinct()
                   .Count();
    }

    // Thống kê tần suất từ
    public Dictionary<string, int> WordFrequency()
    {
        Dictionary<string, int> freq = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        string[] words = text.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (var word in words)
        {
            string cleanWord = Regex.Replace(word, @"[^\w]", ""); // bỏ dấu chấm, phẩy...
            if (string.IsNullOrWhiteSpace(cleanWord)) continue;

            if (freq.ContainsKey(cleanWord)) freq[cleanWord]++;
            else freq[cleanWord] = 1;
        }
        return freq;
    }

    // Hiển thị kết quả
    public void Display()
    {
        Console.WriteLine("\n--- Van ban sau chuan hoa ---");
        Console.WriteLine(text);

        Console.WriteLine($"\nTong so tu: {WordCount()}");
        Console.WriteLine($"So tu khác nhau: {DistinctWordCount()}");

        Console.WriteLine("\n--- Thong ke tan suat tu ---");
        var freq = WordFrequency();
        foreach (var kv in freq.OrderByDescending(x => x.Value))
        {
            Console.WriteLine($"{kv.Key,-15} : {kv.Value}");
        }
    }
}

class Program
{
    static void Main()
    {
        TextProcessor tp = new TextProcessor();

        tp.Input();
        tp.Normalize();
        tp.Display();

        Console.WriteLine("\nHoan thanh!");
    }
}
