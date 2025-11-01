using System;
using Npgsql;

namespace Infastructure;

public class DbContext
{
    readonly string connection = "Host = localhost; Port = 5432; Database = Exammm; Username = postgres; Password = maradona@$$34;";
    public NpgsqlConnection GetConnect() { return new NpgsqlConnection(connection); }
}
