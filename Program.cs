using System;

class Program
{
    static void Main(string[] args)
    {
        // Test semua method
        SayaMusicTrack track1 = new SayaMusicTrack("Lagu Favorit 1");
        track1.PrintTrackDetails();

        track1.IncreasePlayCount(150);
        track1.PrintTrackDetails();

        SayaMusicTrack track2 = new SayaMusicTrack("Lagu Favorit 2");
        track2.IncreasePlayCount(75);
        track2.PrintTrackDetails();
    }
}