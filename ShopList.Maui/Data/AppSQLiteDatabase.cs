using Microsoft.Data.Sqlite;
using ShopList.Maui.Data.Configuration;
using ShopList.Maui.Models;

namespace ShopList.Maui.Data
{
    public static class AppSQLiteDatabase
    {
        //private readonly string _databasePath;
        /*public AppSQLiteDatabase(string dbPath)
        {
            _databasePath = dbPath;
            InitializeDatabaseAsync();
        }*/
        public static async Task InitializeDatabaseAsync()
        {
                
            //crear la base de datos si no existe, usando el coando using
            using var connection = new SqliteConnection($"Data Source={Constants.DatabasePath}");//crear conexion
            await connection.OpenAsync(); //segundo, abrir conexion
            //creamos la tabla
            //using var command = new SqliteCommand(sqlText, connection);
            using var command = connection.CreateCommand(); //crear comando
            command.CommandText=
                @"CREATE TABLE IF NOT EXIST ShopListItems(
                        Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                        Nombre NVARCHAR(64) NOT NULL,
                        Cantidad INTEGER NOT NULL DEFAULT 1,
                        Comprado INTEGER NOT NULL DEFAULT 0)";
            //ejecutar el comando
            await command.ExecuteNonQueryAsync();

        }
        public static async Task<IEnumerable <ShopListItem>> GetAllAsync()
        {
            using var connection = new SqliteConnection($"Data Source={Constants.DatabasePath}");
            await connection.OpenAsync();
            using var query = connection.CreateCommand();
            query.CommandText = @"SELECT * FROM ShopListItems";
            //ejecucion de los comandos 
            var reader = await query.ExecuteReaderAsync();

            //recuperacion de datos
            var Items = new List<ShopListItem>();
            while (await reader.ReadAsync())
            {
                var item = new ShopListItem
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Cantidad = reader.GetInt32(2),
                    Comprado = reader.GetInt32(3) == 0 ? false : true, 
                };
                Items.Add(item);
            }
            return Items;
        }
        public static async Task AddAsync(ShopListItem item)
        {
            using var connection = new SqliteConnection($"Data Source={Constants.DatabasePath}");
            await connection.OpenAsync();
            using var query = connection.CreateCommand();
            query.CommandText = @"INSERT INTO ShopListItems 
                                    (Nombre, Cantidad, Comprado) 
                                    VALUES ($Nombre, $Cantidad, $Comprado)";
            query.Parameters.AddWithValue("$Nombre", item.Nombre);// Nos permite agregar parametros a la consulta, para evitar inyecciones de SQL
            query.Parameters.AddWithValue("$Cantidad", item.Cantidad);
            query.Parameters.AddWithValue("$Comprado", item.Comprado);

            await query.ExecuteNonQueryAsync();
        }
    }
}
