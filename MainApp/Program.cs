using System.Data;
using System.Linq.Expressions;
using Npgsql;
const string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
var connection = new NpgsqlConnection(connectionString);

try
{
    connection.Open();
    var cmd = "create table home(id serial primary key, firstname varchar(30), lastname varchar(30))";
    var create = new NpgsqlCommand(cmd, connection);
    var cmd2 = "insert into home(firstname,lastname) values ('Mehrona','Asoeva'), ('Hadisa','Mashrabova'),('Sabrina', 'Alisherova');";
    var insert = new NpgsqlCommand(cmd2, connection);
    insert.ExecuteNonQuery();
    var cmd3 = "select * from home";
    var select = new NpgsqlCommand(cmd3, connection);
    var reader = select.ExecuteReader();
    while (reader.Read())
    {
        var id = reader.GetValue(0);
        var firstname = reader.GetValue(1);
        var lastname = reader.GetValue(2);
        Console.WriteLine($"{id}/t{firstname}/t{lastname}");
    }
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}
finally
{
    connection.Close();
}
