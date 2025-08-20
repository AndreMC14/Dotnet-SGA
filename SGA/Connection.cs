using MySql.Data.MySqlClient;

public class Connection
{

    private string connectionString = "Server=localhost;Port=3306;DataBase=SGA;Uid=root;Pwd=S&nac2024";
    public MySqlConnection Open()
    {
     try
     {
           return new MySqlConnection(connectionString);
     }
     catch (System.Exception e)
     {
        System.Console.WriteLine("Erro na Conexão"+e.Message);
        throw;
     }
    }

}