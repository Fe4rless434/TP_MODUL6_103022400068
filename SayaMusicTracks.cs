using System;
using System.Diagnostics;

public class SayaMusicTrack
{
    public int id { get; private set; }
    public string playCount { get; private set; }
    public string title { get; private set; }

    private Random random = new Random();
    private long playCountValue = 0;

    public SayaMusicTrack(string title)
    {
        Debug.Assert(title != null, "PRECONDITION VIOLATED: Title cannot be null");
        Debug.Assert(title.Length <= 100, "PRECONDITION VIOLATED: Title length cannot exceed 100 characters");

        id = random.Next(10000, 99999);
        this.title = title;
        playCount = "0";
    }

    public void IncreasePlayCount(int count)
    {
        try
        {
            Debug.Assert(count <= 10000000, "PRECONDITION VIOLATED: Count cannot exceed 10,000,000");

            checked
            {
                playCountValue += count;
            }
            playCount = playCountValue.ToString();
        }
        catch (OverflowException)
        {
            Console.WriteLine("EXCEPTION: Play count overflow detected! Maximum limit reached.");
            playCount = "OVERFLOW";
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR: " + ex.Message);
        }
    }

    public void PrintTrackDetails()
    {
        Console.WriteLine("=== SAYA MUSIC TRACK ===");
        Console.WriteLine("ID: " + id);
        Console.WriteLine("Title: " + title);
        Console.WriteLine("PlayCount: " + playCount);
        Console.WriteLine("========================");
    }
}