using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Services;

public class MovieService : IMovieService
{

    private const string connectionString = @"Host = localhost;
                                            Port = 2004;
                                            Database = movie_db;
                                            Username = postgres;
                                            Password = 654321";
    public void Add(Movie movie)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @"insert into movies(title, director, year)
                        values @title, @director, @year";

        connection.Execute(sql, movie);
    }

    public void Delete(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @"delete from movies
                    where id = @id";

        connection.Execute(sql, new { id });
    }

    public List<Movie> GetAll()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @"select * 
                    from movies";

        var movies = connection.Query<Movie>(sql).ToList();

        return movies;
    }

    public Movie? GetById(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @"select * 
                    from movies
                    where id = @id";

        var movie = connection.QuerySingle<Movie>(sql, new { id });

        return movie;
    }

    public void Update(Movie movie)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @"update movies
                    set title = @title
                    director = @director
                    year = @year
                    where id = @id";

        connection.Execute(sql, movie);
    }
}
