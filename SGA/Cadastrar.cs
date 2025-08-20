public class Cadastrar : ICadastrar
{
    private sgaDAO dao = new sgaDAO();

    public void AdicionarAluno(Aluno aluno)
    {
        dao.Adicionar(aluno);
    }

    public List<Aluno> ListarAlunos()
    {
        return dao.ListarTodos();
    }

    public bool AlterarAluno(string cpf, Aluno alunoAtualizado)
    {
        return dao.Atualizar(cpf, alunoAtualizado);
    }

    public bool RemoverAluno(string cpf)
    {
        return dao.Excluir(cpf);
    }
}
