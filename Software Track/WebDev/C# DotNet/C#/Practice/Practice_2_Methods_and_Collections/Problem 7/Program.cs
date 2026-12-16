List<string> movies = new List<string>();

movies.Add("movie 1");
movies.Add("movie 2");
movies.Add("movie 3");
movies.Add("movie 4");

Console.WriteLine(movies.Count);


movies.Remove("movie 3");


foreach(string movie in movies)
{
    Console.WriteLine(movie);
}

Console.WriteLine(movies[2]);