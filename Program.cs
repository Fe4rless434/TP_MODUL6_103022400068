using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("TEST NORMAL");
        Console.WriteLine();

        SayaMusicTrack track1 = new SayaMusicTrack("Normal Track Test");
        track1.IncreasePlayCount(100);
        track1.PrintTrackDetails();

        Console.WriteLine();
        Console.WriteLine("TEST OVERFLOW EXCEPTION");
        Console.WriteLine();

        SayaMusicTrack trackOverflow = new SayaMusicTrack("Overflow Test");
        for (int i = 0; i < 10000; i++)
        {
            trackOverflow.IncreasePlayCount(100000);
        }
        trackOverflow.PrintTrackDetails();


        Console.ReadKey();
    }
}