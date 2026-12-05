using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Song
{
    public string Name { get; set; }
    public string Duration { get; set; }
    public string Style { get; set; }

    public Song()
    {
    }

    public Song(string name, string duration, string style)
    {
        Name = name;
        Duration = duration;
        Style = style;
    }
}

class Album
{
    public string Name { get; set; }
    public string Artist { get; set; }
    public int Year { get; set; }
    public string Duration { get; set; }
    public string Studio { get; set; }

    public List<Song> Songs { get; set; } = new List<Song>();

    public Album()
    {
    }

    public void Input()
    {
        Console.Write("album name: ");
        Name = Console.ReadLine();

        Console.Write("artist: ");
        Artist = Console.ReadLine();

        Console.Write("year: ");
        Year = int.Parse(Console.ReadLine());

        Console.Write("duration: ");
        Duration = Console.ReadLine();

        Console.Write("studio: ");
        Studio = Console.ReadLine();

        Console.Write("number of songs: ");
        int count = int.Parse(Console.ReadLine());

        Songs.Clear();

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine("song " + (i + 1));

            Console.Write("name: ");
            string name = Console.ReadLine();

            Console.Write("duration: ");
            string duration = Console.ReadLine();

            Console.Write("style: ");
            string style = Console.ReadLine();

            Songs.Add(new Song(name, duration, style));
        }
    }

    public void Show()
    {
        Console.WriteLine("\nalbum information");
        Console.WriteLine("name: " + Name);
        Console.WriteLine("artist: " + Artist);
        Console.WriteLine("year: " + Year);
        Console.WriteLine("duration: " + Duration);
        Console.WriteLine("studio: " + Studio);

        Console.WriteLine("\nsongs:");

        foreach (Song song in Songs)
        {
            Console.WriteLine("name: " + song.Name);
            Console.WriteLine("duration: " + song.Duration);
            Console.WriteLine("style: " + song.Style);
            Console.WriteLine();
        }
    }

    public void Save(string fileName)
    {
        string json = JsonSerializer.Serialize(this,
            new JsonSerializerOptions { WriteIndented = true });

        File.WriteAllText(fileName, json);

        Console.WriteLine("album saved");
    }

    public static Album Load(string fileName)
    {
        string json = File.ReadAllText(fileName);

        Album album = JsonSerializer.Deserialize<Album>(json);

        Console.WriteLine("album loaded");

        return album;
    }
}

class Program
{
    static void Main()
    {
        Album album = new Album();

        album.Input();

        album.Show();

        album.Save("album.json");

        Album loadedAlbum = Album.Load("album.json");

        loadedAlbum.Show();
    }
}