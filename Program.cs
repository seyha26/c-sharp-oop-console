using MySqlConnector;
using System;
bool isValid = false;

string conntionString = "Server=localhost;Port=3306;Database=StudentPortal;User=seyha;Password=$Eyha@123;";
await using var connection = new MySqlConnection(conntionString);

try
{
    await connection.OpenAsync();
    Console.WriteLine("Connection successful!");
    var command = new MySqlCommand("SELECT * FROM Students;", connection);
    await using var reader = await command.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        Console.WriteLine(reader.GetString(1));
        Console.WriteLine(reader.GetString(2));
        Console.WriteLine(reader.GetString(3));
    }

    Console.WriteLine("Enter username:");
    string username = Console.ReadLine();
    Console.WriteLine("Enter your password:");
    string password = Console.ReadLine();

    var login = new LoginService();
    var user = new User(username, password);

    var insertQuery = new MySqlCommand("INSERT INTO testing_user(name, password) VALUES(@u, @p)", connection);
    insertQuery.Parameters.AddWithValue("@u", user.username);
    insertQuery.Parameters.AddWithValue("@p", user.password);

    await insertQuery.ExecuteNonQueryAsync();

    var getUserCmd = new MySqlCommand("SELECT * FROM testing_user", connection);
    await using var getUser = await getUserCmd.ExecuteReaderAsync();

    while (await getUser.ReadAsync())
    {
        Console.WriteLine(getUser.GetString(0));
        Console.WriteLine(getUser.GetString(1));
        Console.WriteLine(getUser.GetString(2));
    }

    if (login.Login(user))
    {

        isValid = true;
        if (user.username != "Admin")
        {
            Console.WriteLine("User login succesfully...");
        }
        else
        {
            Console.WriteLine("Admin login successfully.");
        }
        Home.Welcome(username);
    }
    else
    {
        Console.WriteLine("You not able to login...");
    }

}
catch (MySqlException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

