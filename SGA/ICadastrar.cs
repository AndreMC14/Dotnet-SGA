public interface ICadastrar
{
    void AdicionarAluno(Aluno aluno);
    List<Aluno> ListarAlunos();
    bool AlterarAluno(string cpf, Aluno alunoAtualizado);
    bool RemoverAluno(string cpf);
}