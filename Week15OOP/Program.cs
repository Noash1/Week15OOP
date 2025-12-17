string[] data = GetDataFromfile();
List<Movie> list = new List<Movie>();



foreach (string line in data)
{
    string[] tempArray = line.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
    Movie newMovie = new Movie(tempArray[0], tempArray[1], tempArray[2]);

    list.Add(newMovie);
}

foreach (Movie movie in list)
{
    Console.WriteLine($"One of my favourite movies {movie.title} was released in {movie.year} and has a rating of {movie.rating} out of 10");
}

static string[] GetDataFromfile()
{
    string filePath = @"C:\Users\andre\Documents\C#kodutööd\movies.txt";
    return File.ReadAllLines(filePath);
}

class Movie
{
    public string title;
    public string rating;
    public string year;

    public Movie(string _title, string _rating, string _year)
    {
        title = _title;
        rating = _rating;
        year = _year;
    }
}