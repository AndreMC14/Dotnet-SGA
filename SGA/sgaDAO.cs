using MySql.Data.MySqlClient;

public class sgaDAO
{
   public void Adicionar(Aluno aluno)
{
    try
    {
        MySqlConnection connection = new Connection().Open();
        connection.Open();

        string sql = "INSERT INTO Aluno(nome, idade, CPF, endereco) VALUES (@Nome, @Idade, @CPF, @Endereco)";
        MySqlCommand comando = new MySqlCommand(sql, connection);
        comando.Parameters.AddWithValue("@Nome", aluno.Nome);
        comando.Parameters.AddWithValue("@Idade", aluno.Idade);
        comando.Parameters.AddWithValue("@CPF", aluno.CPF);
        comando.Parameters.AddWithValue("@Endereco", aluno.Endereco);

        comando.ExecuteNonQuery();
        connection.Close();
    }
    catch (System.Exception e)
    {
        Console.WriteLine("Erro ao adicionar: " + e.Message);
        throw;
    }
}

    public bool Excluir(string cpf)
{
    try
    {
        MySqlConnection connection = new Connection().Open();
        connection.Open();

        string sql = "DELETE FROM Aluno WHERE CPF = @CPF";
        MySqlCommand comando = new MySqlCommand(sql, connection);
        comando.Parameters.AddWithValue("@CPF", cpf);

        int rows = comando.ExecuteNonQuery();
        connection.Close();
        return rows > 0;
    }
    catch (System.Exception e)
    {
        Console.WriteLine("Erro ao excluir: " + e.Message);
        return false;
    }
}

    public bool Atualizar(string cpf, Aluno alunoAtualizado)
{
    try
    {
        MySqlConnection connection = new Connection().Open();
        connection.Open();

        string sql = "UPDATE Aluno SET nome = @Nome, idade = @Idade, endereco = @Endereco WHERE CPF = @CPF";
        MySqlCommand comando = new MySqlCommand(sql, connection);
        comando.Parameters.AddWithValue("@Nome", alunoAtualizado.Nome);
        comando.Parameters.AddWithValue("@Idade", alunoAtualizado.Idade);
        comando.Parameters.AddWithValue("@Endereco", alunoAtualizado.Endereco);
        comando.Parameters.AddWithValue("@CPF", cpf);

        int rows = comando.ExecuteNonQuery();
        connection.Close();
        return rows > 0;
    }
    catch (System.Exception e)
    {
        Console.WriteLine("Erro ao atualizar: " + e.Message);
        return false;
    }
}

    public List<Aluno> ListarTodos()
    {
        try
        {
            MySqlConnection connection = new Connection().Open();
            connection.Open();

            List<Aluno> Alunos = new List<Aluno>();

            string sql = "SELECT * FROM Aluno";

            MySqlCommand comando = new MySqlCommand(sql, connection);
            MySqlDataReader leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                Aluno Aluno = new Aluno();
                Aluno.Nome = Convert.ToString(leitor["nome"]);
                Aluno.CPF = Convert.ToString(leitor["CPF"]);
                Aluno.Endereco = Convert.ToString(leitor["endereco"]);

                Alunos.Add(Aluno);
            }

            return Alunos;
        }
        catch (System.Exception)
        {
            throw;
        }
}


}