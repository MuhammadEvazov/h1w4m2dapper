
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;

IMovieService movieService = new MovieService();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("===== Movies =====");
    Console.WriteLine("1. Get All");
    Console.WriteLine("2. Get By Id");
    Console.WriteLine("3. Add");
    Console.WriteLine("4. Update");
    Console.WriteLine("5. Delete");
    Console.WriteLine("0. Back");

    Console.Write("Enter number: ");
    var choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
            GetAll();
            break;
        case 2:
            GetById();
            break;
        case 3:
            Add();
            break;
        case 4:
            Update();
            break;
        case 5:
            Delete();
            break;
        case 0:
            return;
    }
}

void GetAll()
{
    var movies = movieService.GetAll();
    foreach (var movie in movies)
    {
        Console.WriteLine($"Id: {movie.Id}, Title: {movie.Title}, Director: {movie.Director},Yyear: {movie.Year}");
    }
}

void GetById()
{
    Console.Write("Enter id: ");
    int id = int.Parse(Console.ReadLine()!);

    var movie = movieService.GetById(id);
    Console.WriteLine($"Id: {movie!.Id}, Title: {movie.Title}, Director: {movie.Director},Yyear: {movie.Year}");
}

void Add()
{
    Console.Write("Enter the title: ");
    string title = Console.ReadLine()!;

    Console.Write("Enter director's fullname: ");
    string director = Console.ReadLine()!;

    Console.Write("Enter year: ");
    int year = int.Parse(Console.ReadLine()!);

    var movie = new Movie
    {
        Title = title,
        Director = director,
        Year = year,
    };

    movieService.Add(movie);
}

void Update()
{
    Console.Write("Id: ");
    int id = int.Parse(Console.ReadLine()!);

    var movie = movieService.GetById(id)!;

    Console.Write("Enter the title: ");
    string title = Console.ReadLine()!;

    Console.Write("Enter director's fullname: ");
    string director = Console.ReadLine()!;

    Console.Write("Enter year: ");
    int year = int.Parse(Console.ReadLine()!);

    movieService.Update(movie);
}

void Delete()
{
    Console.Write("Id: ");
    int id = int.Parse(Console.ReadLine()!);
    movieService.Delete(id);
}