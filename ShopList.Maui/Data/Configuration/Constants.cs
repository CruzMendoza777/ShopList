namespace ShopList.Maui.Data.Configuration
{
    public static class Constants
    {
        public const string DatabaseFileName = "ShopList.db3"; //el nombre del archivo siempre sera este
        public static string DatabasePath 
            => Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName);
        //cada sistema operativo tiene su propia carpeta de datos, por eso usamos FileSystem.AppDataDirectory para obtener la ruta correcta
        /*el metodo "combine" nos permite unir la ruta de la carpeta de datos
        con el nombre del archivo de base de datos, para obtener la ruta completa del archivo de base de datos*/

    }
}
