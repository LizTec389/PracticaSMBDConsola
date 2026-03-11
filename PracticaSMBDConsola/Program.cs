using Microsoft.Data.SqlClient;
using MySqlConnector;

// 1. Configuración de conexiones
string connectionStringSQL = "Server=localhost,1433;Database=RedSocial;User Id=sa;Password=ZeusHermoso389;TrustServerCertificate=True;";
string connectionStringMaria = "Server=localhost;Port=3306;Database=RedSocialMaria;User=root;Password=ZeusHermoso389;";

Console.WriteLine("--- CONSULTANDO BASES DE DATOS ---");

// --- CONSULTA A SQL SERVER ---
Console.WriteLine("\n[SQL Server - Tabla Usuarios]:");
using (var connection = new SqlConnection(connectionStringSQL))
{
    connection.Open();
    var command = new SqlCommand("SELECT Nombre, Pais FROM Usuarios", connection);
    using var reader = command.ExecuteReader();
    while (reader.Read())
    {
        Console.WriteLine($"- {reader["Nombre"]} de {reader["Pais"]}");
    }
}

// --- CONSULTA A MARIADB ---
Console.WriteLine("\n[MariaDB - Tabla Usuarios]:");
using (var connection = new MySqlConnection(connectionStringMaria))
{
    connection.Open();
    var command = new MySqlCommand("SELECT Nombre, Pais FROM Usuarios", connection);
    using var reader = command.ExecuteReader();
    while (reader.Read())
    {
        Console.WriteLine($"- {reader["Nombre"]} de {reader["Pais"]}");
    }
}

Console.WriteLine("\n¡Consulta finalizada con éxito!");
