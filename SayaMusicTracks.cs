using System;

public class SayaMusicTrack
{
    public int id { get; private set; }
    public string playCount { get; private set; }
    public string title { get; private set; }

    private Random random = new Random();

    public SayaMusicTrack(string title)
    {
        // Generate random 5 digit ID
        id = random.Next(10000, 99999);
        this.title = title;
        playCount = "0";
    }

    public void IncreasePlayCount(int count)
    {
        int currentCount = int.Parse(playCount);
        currentCount += count;
        playCount = currentCount.ToString();
    }

    public void PrintTrackDetails()
    {
        Console.WriteLine($"=== SAYA MUSIC TRACK ===");
        Console.WriteLine($"ID: {id}");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"PlayCount: {playCount}");
        Console.WriteLine("========================");
    }
}